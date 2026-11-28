using MautKaKuva.Data;
using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Ai
{
    public sealed class EnemyAiInputSource : ICarInputSource
    {
        private const float SteerFullAngle = 40f;
        private const float AimAngle = 8f;
        private const float BoostAimAngle = 25f;
        private const float FireAimAngle = 20f;
        private const float BoostMinDistance = 10f;
        private const float BoostMaxDistance = 22f;
        private const float BehindAngle = 110f;
        private const float BehindThrottle = 0.15f;

        private readonly System.Random random;
        private readonly float difficulty;
        private CountdownTimer retarget;
        private int targetId = -1;

        public EnemyAiInputSource(System.Random random, float difficulty)
        {
            this.random = random;
            this.difficulty = difficulty;
        }

        public CarInput Read(CarState car, MatchContext context, float deltaTime)
        {
            CarInput input = new CarInput();

            if (!car.CanMove)
            {
                return input;
            }

            UpdateTarget(car, context, deltaTime);
            CarState target = context.FindCar(targetId);

            if (target == null || !target.IsAlive)
            {
                return input;
            }

            Vector2 toTarget = target.Position - car.Position;
            float angle = AngleUtil.AngleTo(car.Heading, toTarget);
            input.Steer = SteerFor(angle);
            input.Throttle = ThrottleFor(angle);
            FillSlots(ref input, car, toTarget, angle);
            return input;
        }

        private void UpdateTarget(CarState car, MatchContext context, float deltaTime)
        {
            retarget.Tick(deltaTime);

            if (retarget.IsRunning && targetId >= 0)
            {
                return;
            }

            targetId = PickTarget(car, context);
            retarget.Start(Mathf.Lerp(1.2f, 0.4f, difficulty));
        }

        private int PickTarget(CarState car, MatchContext context)
        {
            int bestId = -1;
            float bestDistance = float.MaxValue;

            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState other = context.Cars[i];

                if (!IsValidTarget(car, other, context))
                {
                    continue;
                }

                float distance = (other.Position - car.Position).sqrMagnitude;

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    bestId = other.Id;
                }
            }

            return bestId;
        }

        private bool IsValidTarget(CarState car, CarState other, MatchContext context)
        {
            if (other.Id == car.Id || !other.IsAlive || other.Phase != CarPhase.Normal)
            {
                return false;
            }

            return context.AreHostile(car.Team, other.Team);
        }

        private float SteerFor(float angle)
        {
            float steer = Mathf.Clamp(angle / SteerFullAngle, -1f, 1f);
            float noise = ((float)random.NextDouble() - 0.5f) * (1f - difficulty) * 0.6f;
            return Mathf.Clamp(steer + noise, -1f, 1f);
        }

        private float ThrottleFor(float angle)
        {
            if (Mathf.Abs(angle) > BehindAngle)
            {
                return BehindThrottle;
            }

            return Mathf.Lerp(0.55f, 1f, difficulty);
        }

        private void FillSlots(ref CarInput input, CarState car, Vector2 toTarget, float angle)
        {
            float distance = toTarget.magnitude;

            for (int slot = 0; slot < car.Weapons.Count; slot++)
            {
                WeaponData data = car.Weapons[slot].Data;
                input.SetSlot(slot, WantsToUse(data, distance, angle));
            }
        }

        private bool WantsToUse(WeaponData data, float distance, float angle)
        {
            if (data.Kind == WeaponKind.Projectile)
            {
                return Mathf.Abs(angle) < AimAngle && distance < data.Range * 0.9f;
            }

            if (data.Kind == WeaponKind.Fire)
            {
                return Mathf.Abs(angle) < FireAimAngle && distance < data.Range;
            }

            if (data.Kind == WeaponKind.Boost)
            {
                return Mathf.Abs(angle) < BoostAimAngle && distance > BoostMinDistance && distance < BoostMaxDistance;
            }

            return false;
        }
    }
}
