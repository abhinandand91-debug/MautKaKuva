using MautKaKuva.Data;
using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.UI
{
    public static class SlotFormatter
    {
        public static int Value(EquippedWeapon weapon)
        {
            switch (weapon.Data.Kind)
            {
                case WeaponKind.Projectile:
                case WeaponKind.Freeze:
                case WeaponKind.Bomb:
                    return weapon.AmmoLeft;
                case WeaponKind.Fire:
                    return Mathf.CeilToInt(weapon.FuelLeft);
                case WeaponKind.Boost:
                case WeaponKind.Shield:
                    return Mathf.CeilToInt(weapon.Cooldown.Remaining);
                default:
                    return 0;
            }
        }

        public static string Text(EquippedWeapon weapon, int value)
        {
            switch (weapon.Data.Kind)
            {
                case WeaponKind.Projectile:
                case WeaponKind.Freeze:
                case WeaponKind.Bomb:
                    return value.ToString();
                case WeaponKind.Fire:
                    return value + "s FUEL";
                case WeaponKind.Boost:
                case WeaponKind.Shield:
                    return CooldownText(value);
                case WeaponKind.HealthLock:
                    return "ACTIVE";
                default:
                    return "ALWAYS ON";
            }
        }

        private static string CooldownText(int seconds)
        {
            if (seconds > 0)
            {
                return seconds + "s";
            }

            return "READY";
        }
    }
}
