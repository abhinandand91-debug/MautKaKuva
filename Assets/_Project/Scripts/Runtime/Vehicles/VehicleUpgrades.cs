using MautKaKuva.Data;
using UnityEngine;

namespace MautKaKuva.Vehicles
{
    public static class VehicleUpgrades
    {
        public const int MaxLevel = 5;
        public const int KindCount = 4;

        private const float SpeedPerLevel = 0.035f;
        private const float AccelerationPerLevel = 0.07f;
        private const float HealthPerLevel = 0.08f;
        private const float DamageTakenPerLevel = 0.04f;
        private const float GripPerLevel = 0.04f;
        private const float SteerPerLevel = 0.025f;
        private const float FirepowerPerLevel = 0.08f;
        private const float CostGrowth = 1.5f;

        public static ResolvedVehicle Resolve(VehicleData data, int[] levels)
        {
            int engine = LevelOf(levels, UpgradeKind.Engine);
            int armor = LevelOf(levels, UpgradeKind.Armor);
            int handling = LevelOf(levels, UpgradeKind.Handling);
            int firepower = LevelOf(levels, UpgradeKind.Firepower);
            CarTuningData tuning = data.Tuning.Scaled(
                1f + SpeedPerLevel * engine,
                1f + AccelerationPerLevel * engine,
                1f + GripPerLevel * handling,
                1f + SteerPerLevel * handling,
                1f - DamageTakenPerLevel * armor);
            float health = data.MaxHealth * (1f + HealthPerLevel * armor);
            return new ResolvedVehicle(data, tuning, health, 1f + FirepowerPerLevel * firepower);
        }

        public static int Cost(VehicleData data, int currentLevel)
        {
            if (currentLevel >= MaxLevel)
            {
                return int.MaxValue;
            }

            float raw = data.UpgradeCostScale * Mathf.Pow(currentLevel + 1, CostGrowth);
            return Mathf.RoundToInt(raw / 10f) * 10;
        }

        public static int LevelOf(int[] levels, UpgradeKind kind)
        {
            int index = (int)kind;
            return levels != null && index < levels.Length ? Mathf.Clamp(levels[index], 0, MaxLevel) : 0;
        }

        public static string Label(UpgradeKind kind)
        {
            switch (kind)
            {
                case UpgradeKind.Engine:
                    return "ENGINE";
                case UpgradeKind.Armor:
                    return "ARMOR";
                case UpgradeKind.Handling:
                    return "HANDLING";
                default:
                    return "FIREPOWER";
            }
        }
    }
}
