using MautKaKuva.Data;
using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Ai
{
    public sealed class FootballAiInputSource : ICarInputSource
    {
        private const float ThrottleRate = 5f;
        private const float RecoverSeconds = 0.9f;
        private const float AlignedDegrees = 25f;
        private const float BoostAlignedDegrees = 20f;
        private const float FarDistance = 12f;
        private const float LowBoost = 30f;
        private const float ThroughBallDistance = 3f;

        private readonly System.Random random;
        private readonly AiTuning tuning;
        private StuckDetector stuck;
        private FootballRole role;
        private float reactTimer;
        private float aimOffset;
        private float recoverTimer;
        private float recoverSteer;
        private float steer;
        private float throttle;
        private float elapsed;

        public FootballAiInputSource(System.Random random, AiTuning tuning)
        {
            this.random = random;
            this.tuning = tuning;
        }

        public FootballRole Role => role;

        public CarInput Read(CarState car, MatchContext context, float deltaTime)
        {
            if (!car.CanMove || context.Football == null || !context.Football.IsPlayable)
            {
                steer = 0f;
                throttle = 0f;
                return new CarInput();
            }

            elapsed += deltaTime;
            Perceive(car, context, deltaTime);
            AiDrive drive = recoverTimer > 0f ? Recover(deltaTime) : Decide(car, context);
            CheckStuck(car, deltaTime);
            return ToInput(drive, deltaTime);
        }

        private void Perceive(CarState car, MatchContext context, float deltaTime)
        {
            reactTimer -= deltaTime;

            if (reactTimer > 0f)
            {
                return;
            }

            reactTimer = tuning.ReactionSeconds * Range(0.7f, 1.3f);
            aimOffset = Range(-1f, 1f) * tuning.AimErrorDegrees;
            role = FootballRoles.Assign(car, context);
        }

        private AiDrive Decide(CarState car, MatchContext context)
        {
            FootballData data = context.Football.Data;

            if (NeedsBoostRun(car, context, data))
            {
                return BoostRun(car, context, data);
            }

            switch (role)
            {
                case FootballRole.Striker:
                    return Strike(car, context, data);
                case FootballRole.Defender:
                    return Defend(car, context, data);
                default:
                    return Support(car, context, data);
            }
        }

        private bool NeedsBoostRun(CarState car, MatchContext context, FootballData data)
        {
            if (car.Boost >= LowBoost)
            {
                return false;
            }

            BallState ball = context.Football.Ball;
            bool ballNear = (ball.Position - car.Position).magnitude < 14f;
            return role != FootballRole.Striker || !ballNear;
        }

        private AiDrive BoostRun(CarState car, MatchContext context, FootballData data)
        {
            BoostPadState pad = NearestPad(car, context);

            if (pad == null)
            {
                return Strike(car, context, data);
            }

            AiDrive drive = AiSteering.DriveCar(context, car, pad.Position, 1f, 0f);
            drive.Slot0 = false;
            return drive;
        }

        private AiDrive Strike(CarState car, MatchContext context, FootballData data)
        {
            BallState ball = context.Football.Ball;
            Vector2 goal = context.Football.GoalCenter(Opponent(car.Team), context.Config.ArenaRadius);
            Vector2 shotDirection = (goal - ball.Position).normalized;
            Vector2 toBall = ball.Position - car.Position;
            float distance = toBall.magnitude;
            bool lined = Vector2.Dot(toBall.normalized, shotDirection) > 0.55f;
            Vector2 target = ShotTarget(ball, shotDirection, data, lined, distance, context);
            AiDrive drive = AiSteering.DriveCar(context, car, target, 1f, aimOffset);
            ApplyBoostAndDash(car, ref drive, target, distance, lined, data);
            return drive;
        }

        private Vector2 ShotTarget(BallState ball, Vector2 shotDirection, FootballData data, bool lined, float distance, MatchContext context)
        {
            float gap = ball.Radius + context.Config.CarRadius + 1.4f;

            if (lined && distance < 14f)
            {
                return ball.Position + shotDirection * ThroughBallDistance;
            }

            return ball.Position - shotDirection * gap + ball.Velocity * 0.3f;
        }

        private AiDrive Defend(CarState car, MatchContext context, FootballData data)
        {
            BallState ball = context.Football.Ball;
            float radius = context.Config.ArenaRadius;
            Vector2 ownGoal = context.Football.GoalCenter(car.Team, radius);
            Vector2 toBall = ball.Position - ownGoal;
            float guardDistance = Mathf.Min(radius * 0.45f, toBall.magnitude * 0.5f);
            Vector2 guard = ownGoal + toBall.normalized * Mathf.Max(guardDistance, 6f);
            float ballDistance = (ball.Position - car.Position).magnitude;

            if (ballDistance < 9f && (ball.Position - ownGoal).magnitude < radius * 0.8f)
            {
                return Strike(car, context, data);
            }

            return AiSteering.DriveCar(context, car, guard, 0.85f, aimOffset);
        }

        private AiDrive Support(CarState car, MatchContext context, FootballData data)
        {
            BallState ball = context.Football.Ball;
            Vector2 ownGoal = context.Football.GoalCenter(car.Team, context.Config.ArenaRadius);
            Vector2 behindBall = ball.Position + (ownGoal - ball.Position).normalized * 14f;
            return AiSteering.DriveCar(context, car, behindBall, 0.8f, aimOffset);
        }

        private void ApplyBoostAndDash(CarState car, ref AiDrive drive, Vector2 target, float ballDistance, bool lined, FootballData data)
        {
            float angle = Mathf.Abs(AngleUtil.AngleTo(car.Heading, target - car.Position));
            float targetDistance = (target - car.Position).magnitude;
            drive.Slot0 = car.Boost > 8f && targetDistance > FarDistance && angle < BoostAlignedDegrees;
            bool dashRange = ballDistance > 4f && ballDistance < 7.5f && angle < 12f && lined;
            bool canDash = car.Boost >= data.DashCost + 10f && !car.DashCooldown.IsRunning;
            drive.Slot1 = dashRange && canDash && random.NextDouble() < tuning.Aggression * 0.1;
        }

        private AiDrive Recover(float deltaTime)
        {
            recoverTimer -= deltaTime;
            AiDrive drive = new AiDrive();
            drive.Throttle = -0.8f;
            drive.Steer = recoverSteer;
            return drive;
        }

        private void CheckStuck(CarState car, float deltaTime)
        {
            bool trying = recoverTimer <= 0f && Mathf.Abs(throttle) > 0.3f;

            if (!stuck.Step(car.Position, deltaTime, trying))
            {
                return;
            }

            recoverTimer = RecoverSeconds;
            recoverSteer = random.NextDouble() < 0.5 ? -0.8f : 0.8f;
        }

        private CarInput ToInput(AiDrive drive, float deltaTime)
        {
            float wobble = Mathf.Sin(elapsed * 0.7f) * tuning.Wobble * 0.15f;
            steer = Mathf.MoveTowards(steer, Mathf.Clamp(drive.Steer + wobble, -1f, 1f), tuning.SteerRate * deltaTime);
            throttle = Mathf.MoveTowards(throttle, drive.Throttle, ThrottleRate * deltaTime);
            CarInput input = new CarInput();
            input.Steer = steer;
            input.Throttle = throttle;
            input.Slot0 = drive.Slot0;
            input.Slot1 = drive.Slot1;
            return input;
        }

        private BoostPadState NearestPad(CarState car, MatchContext context)
        {
            BoostPadState best = null;
            float bestDistance = float.MaxValue;

            for (int i = 0; i < context.Football.Pads.Count; i++)
            {
                BoostPadState pad = context.Football.Pads[i];

                if (!pad.IsAvailable)
                {
                    continue;
                }

                float distance = (pad.Position - car.Position).sqrMagnitude;

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = pad;
                }
            }

            return best;
        }

        private static CarTeam Opponent(CarTeam team)
        {
            return team == CarTeam.Player ? CarTeam.Enemy : CarTeam.Player;
        }

        private float Range(float min, float max)
        {
            return min + (float)random.NextDouble() * (max - min);
        }
    }
}
