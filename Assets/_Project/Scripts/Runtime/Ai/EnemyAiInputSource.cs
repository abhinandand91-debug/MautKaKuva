using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.Ai
{
    public sealed class EnemyAiInputSource : ICarInputSource
    {
        private const float ThrottleRate = 5f;
        private const float WobbleSpeed = 0.7f;
        private const float StuckThrottle = 0.3f;

        private readonly AiBrainContext context = new AiBrainContext();
        private readonly IAiState[] states;
        private AiStateId current = AiStateId.Wander;
        private StuckDetector stuck;
        private float reactTimer;
        private float steer;
        private float throttle;
        private float wobblePhase;
        private float elapsed;
        private bool started;

        public EnemyAiInputSource(System.Random random, float difficulty)
            : this(random, AiTuning.FromDifficulty(difficulty), new AiCoordinator(2))
        {
        }

        public EnemyAiInputSource(System.Random random, AiTuning tuning, AiCoordinator coordinator)
        {
            context.Random = random;
            context.Tuning = tuning;
            context.Coordinator = coordinator;
            states = CreateStates();
            wobblePhase = (float)random.NextDouble() * 6.28f;
        }

        public AiStateId CurrentState => current;

        public int TargetId => context.TargetId;

        public CarInput Read(CarState car, MatchContext match, float deltaTime)
        {
            if (!car.CanMove)
            {
                ReleaseWhileDisabled();
                return new CarInput();
            }

            Prepare(car, match, deltaTime);
            AiDrive drive = RunState(deltaTime);
            return ToInput(drive, deltaTime);
        }

        private IAiState[] CreateStates()
        {
            return new IAiState[]
            {
                new WanderState(),
                new ApproachState(),
                new AttackState(),
                new DisengageState(),
                new RetreatState(),
                new RecoverState(),
                new TowState()
            };
        }

        private void ReleaseWhileDisabled()
        {
            if (context.Car != null)
            {
                context.Coordinator.Release(context.Car.Id);
            }

            steer = 0f;
            throttle = 0f;
        }

        private void Prepare(CarState car, MatchContext match, float deltaTime)
        {
            context.Car = car;
            context.Match = match;

            if (!started)
            {
                started = true;
                states[(int)current].Enter(context);
            }

            elapsed += deltaTime;
            context.StateTime += deltaTime;
            context.RetreatImmunity -= deltaTime;
            RefreshPerception(deltaTime);
            context.Target = ValidTarget();
        }

        private void RefreshPerception(float deltaTime)
        {
            reactTimer -= deltaTime;

            if (reactTimer > 0f)
            {
                return;
            }

            reactTimer = context.Tuning.ReactionSeconds * context.Range(0.7f, 1.3f);
            CarState target = AiPerception.PickTarget(context.Car, context.Match, context.TargetId);
            context.TargetId = target != null ? target.Id : -1;
            SamplePerceivedTarget(target);
            EvaluateTow();
        }

        private void SamplePerceivedTarget(CarState target)
        {
            if (target == null)
            {
                return;
            }

            context.PerceivedTargetPosition = target.Position;
            context.PerceivedTargetVelocity = target.Velocity;
            context.AimOffsetDegrees = context.Range(-1f, 1f) * context.Tuning.AimErrorDegrees;
        }

        private void EvaluateTow()
        {
            CarState frozen = AiPerception.FindTowable(context.Car, context.Match);

            if (frozen == null)
            {
                context.TowCandidateId = -1;
                return;
            }

            if (context.TowDecisionFor != frozen.Id)
            {
                context.TowDecisionFor = frozen.Id;
                context.TowAccepted = context.Random.NextDouble() < context.Tuning.TowWillingness;
            }

            context.TowCandidateId = context.TowAccepted ? frozen.Id : -1;
        }

        private CarState ValidTarget()
        {
            CarState target = context.Match.FindCar(context.TargetId);

            if (target == null || !target.IsAlive || target.Phase != CarPhase.Normal)
            {
                return null;
            }

            return target;
        }

        private AiDrive RunState(float deltaTime)
        {
            AiStateId forced = ForcedState(deltaTime);

            if (forced != current)
            {
                Change(forced);
            }

            AiDrive drive = new AiDrive();
            AiStateId next = states[(int)current].Tick(context, deltaTime, ref drive);

            if (next != current)
            {
                Change(next);
            }

            AiWeaponUse.Fill(context, ref drive);
            return drive;
        }

        private AiStateId ForcedState(float deltaTime)
        {
            bool trying = current != AiStateId.Recover && Mathf.Abs(throttle) > StuckThrottle;

            if (stuck.Step(context.Car.Position, deltaTime, trying) && current != AiStateId.Tow)
            {
                return AiStateId.Recover;
            }

            bool canTow = context.TowCandidateId >= 0 && current != AiStateId.Retreat && current != AiStateId.Recover;
            return canTow ? AiStateId.Tow : current;
        }

        private void Change(AiStateId next)
        {
            states[(int)current].Exit(context);
            current = next;
            context.StateTime = 0f;
            states[(int)current].Enter(context);
            stuck.Reset(context.Car.Position);
        }

        private CarInput ToInput(AiDrive drive, float deltaTime)
        {
            float wobble = Mathf.Sin(elapsed * WobbleSpeed + wobblePhase) * context.Tuning.Wobble * 0.25f;
            steer = Mathf.MoveTowards(steer, Mathf.Clamp(drive.Steer + wobble, -1f, 1f), context.Tuning.SteerRate * deltaTime);
            throttle = Mathf.MoveTowards(throttle, drive.Throttle, ThrottleRate * deltaTime);
            CarInput input = new CarInput();
            input.Steer = steer;
            input.Throttle = throttle;
            input.Slot0 = drive.Slot0;
            input.Slot1 = drive.Slot1;
            return input;
        }
    }
}
