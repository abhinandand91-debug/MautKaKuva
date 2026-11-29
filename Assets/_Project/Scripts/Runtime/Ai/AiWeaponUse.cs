using MautKaKuva.Data;
using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Ai
{
    public static class AiWeaponUse
    {
        private const float AimAngle = 8f;
        private const float FireAimAngle = 20f;
        private const float BoostAimAngle = 25f;
        private const float BoostMinDistance = 10f;
        private const float BoostMaxDistance = 22f;
        private const float ShieldDistance = 12f;
        private const float ShieldHealthFraction = 0.45f;
        private const float BombDistance = 7f;
        private const float BombBehindAngle = 100f;

        public static void Fill(AiBrainContext context, ref AiDrive drive)
        {
            CarState car = context.Car;
            CarState target = context.Target;

            if (target == null)
            {
                return;
            }

            Vector2 toTarget = target.Position - car.Position;
            float angle = AngleUtil.AngleTo(car.Heading, toTarget);
            float distance = toTarget.magnitude;

            for (int slot = 0; slot < car.Weapons.Count; slot++)
            {
                bool use = WantsToUse(context, car.Weapons[slot].Data, target, distance, angle);
                SetSlot(ref drive, slot, use);
            }
        }

        private static bool WantsToUse(AiBrainContext context, WeaponData data, CarState target, float distance, float angle)
        {
            float tolerance = Mathf.Abs(angle);
            float aim = AimAngle + context.Tuning.AimErrorDegrees * 0.5f;

            switch (data.Kind)
            {
                case WeaponKind.Projectile:
                    return tolerance < aim && distance < data.Range * 0.9f;
                case WeaponKind.Freeze:
                    return tolerance < aim && distance < data.Range * 0.9f && target.Phase == CarPhase.Normal;
                case WeaponKind.Fire:
                    return tolerance < FireAimAngle && distance < data.Range;
                case WeaponKind.Boost:
                    return tolerance < BoostAimAngle && distance > BoostMinDistance && distance < BoostMaxDistance;
                case WeaponKind.Shield:
                    return context.Car.Health < context.Car.MaxHealth * ShieldHealthFraction && distance < ShieldDistance;
                case WeaponKind.Bomb:
                    return distance < BombDistance && tolerance > BombBehindAngle;
                default:
                    return false;
            }
        }

        private static void SetSlot(ref AiDrive drive, int slot, bool held)
        {
            if (slot == 0)
            {
                drive.Slot0 = held;
            }
            else if (slot == 1)
            {
                drive.Slot1 = held;
            }
        }
    }
}
