using MautKaKuva.Data;
using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.UI
{
    public static class SlotCooldown
    {
        public static bool IsActive(EquippedWeapon weapon)
        {
            return weapon.Active.IsRunning;
        }

        public static float ActiveFraction(EquippedWeapon weapon)
        {
            if (weapon.Data.Duration <= 0f)
            {
                return 0f;
            }

            return Mathf.Clamp01(weapon.Active.Remaining / weapon.Data.Duration);
        }

        public static float Unavailable(EquippedWeapon weapon)
        {
            switch (weapon.Data.Kind)
            {
                case WeaponKind.Boost:
                case WeaponKind.Shield:
                    return TimedFraction(weapon);
                case WeaponKind.Projectile:
                case WeaponKind.Freeze:
                case WeaponKind.Bomb:
                    return weapon.AmmoLeft <= 0 ? 1f : 0f;
                case WeaponKind.Fire:
                    return weapon.FuelLeft <= 0f ? 1f : 0f;
                default:
                    return 0f;
            }
        }

        private static float TimedFraction(EquippedWeapon weapon)
        {
            float total = weapon.Data.Duration + weapon.Data.Cooldown;

            if (total <= 0f)
            {
                return 0f;
            }

            return Mathf.Clamp01(weapon.Cooldown.Remaining / total);
        }
    }
}
