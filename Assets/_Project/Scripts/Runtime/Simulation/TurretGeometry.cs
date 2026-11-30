using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public static class TurretGeometry
    {
        public const float MuzzleClearance = 0.4f;

        public static float MuzzleReach(CarState car)
        {
            float custom = car.Tuning.TurretMuzzleDistance;
            return custom > 0f ? custom : car.Radius + car.HalfSegment + MuzzleClearance;
        }

        public static Vector2 MountPoint(CarState car)
        {
            Vector2 offset = car.Tuning.TurretMountOffset;

            if (offset.sqrMagnitude < 0.0001f)
            {
                return car.Position;
            }

            Vector2 forward = AngleUtil.Forward(car.Heading);
            Vector2 right = new Vector2(forward.y, -forward.x);
            return car.Position + right * offset.x + forward * offset.y;
        }

        public static Vector2 Direction(CarState car)
        {
            return AngleUtil.Forward(car.Heading + car.TurretYaw);
        }

        public static Vector2 Muzzle(CarState car)
        {
            return Muzzle(car, car.TurretYaw);
        }

        public static Vector2 Muzzle(CarState car, float turretYaw)
        {
            return MountPoint(car) + AngleUtil.Forward(car.Heading + turretYaw) * MuzzleReach(car);
        }
    }
}
