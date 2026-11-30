using MautKaKuva.Data;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class TurretSystem : ISimulationSystem
    {
        private const float LeadFraction = 0.8f;
        private const int RefineSteps = 3;
        private const float MinAimDistanceSqr = 0.01f;

        public void Tick(MatchContext context, float deltaTime)
        {
            for (int i = 0; i < context.Cars.Count; i++)
            {
                TickCar(context, context.Cars[i], deltaTime);
            }
        }

        private void TickCar(MatchContext context, CarState car, float deltaTime)
        {
            car.PreviousTurretYaw = car.TurretYaw;

            if (!car.IsAlive)
            {
                return;
            }

            float goal = GoalYaw(context, car);
            CarTuningData tuning = car.Tuning;
            car.TurretYaw = TurretMath.StepYaw(car.TurretYaw, goal, tuning.TurretRotationSpeed, tuning.TurretSmoothingTime, deltaTime);
        }

        public static float GoalYaw(MatchContext context, CarState car)
        {
            if (car.Phase != CarPhase.Normal || !car.Input.HasAim)
            {
                return 0f;
            }

            CarState target = context.FindCar(car.Input.AimTargetId);

            if (!IsValidTarget(context, car, target))
            {
                return 0f;
            }

            return SolveYaw(car, target, LeadSpeed(car));
        }

        public static bool IsValidTarget(MatchContext context, CarState car, CarState target)
        {
            if (target == null || target.Id == car.Id || !target.IsAlive || target.Phase != CarPhase.Normal)
            {
                return false;
            }

            if ((target.Position - car.Position).sqrMagnitude > AimRules.DropRange * AimRules.DropRange)
            {
                return false;
            }

            return context.AreHostile(car.Team, target.Team);
        }

        private static float SolveYaw(CarState car, CarState target, float projectileSpeed)
        {
            float limit = car.Tuning.TurretMaxAngle;
            Vector2 mount = TurretGeometry.MountPoint(car);
            Vector2 straightMuzzle = TurretGeometry.Muzzle(car, 0f);
            Vector2 firstAim = LeadPoint(target, straightMuzzle, projectileSpeed);

            if (!TryBearing(car.Heading, firstAim - straightMuzzle, out float yaw) || Mathf.Abs(yaw) > limit)
            {
                return 0f;
            }

            float reach = TurretGeometry.MuzzleReach(car);

            for (int i = 0; i < RefineSteps; i++)
            {
                Vector2 muzzle = mount + AngleUtil.Forward(car.Heading + yaw) * reach;
                Vector2 aim = LeadPoint(target, muzzle, projectileSpeed);

                if (!TryBearing(car.Heading, aim - muzzle, out float refined))
                {
                    break;
                }

                yaw = refined;
            }

            return TurretMath.ClampYaw(yaw, limit);
        }

        private static bool TryBearing(float heading, Vector2 direction, out float yaw)
        {
            yaw = 0f;

            if (direction.sqrMagnitude < MinAimDistanceSqr)
            {
                return false;
            }

            yaw = Mathf.DeltaAngle(heading, AngleUtil.HeadingOf(direction));
            return true;
        }

        private static Vector2 LeadPoint(CarState target, Vector2 from, float projectileSpeed)
        {
            float distance = (target.Position - from).magnitude;
            float flightTime = projectileSpeed > 0.01f ? distance / projectileSpeed : 0f;
            return target.Position + target.Velocity * flightTime * LeadFraction;
        }

        private static float LeadSpeed(CarState car)
        {
            for (int i = 0; i < car.Weapons.Count; i++)
            {
                WeaponData data = car.Weapons[i].Data;

                if (data.Kind == WeaponKind.Projectile || data.Kind == WeaponKind.Freeze)
                {
                    return data.ProjectileSpeed;
                }
            }

            return 0f;
        }
    }
}
