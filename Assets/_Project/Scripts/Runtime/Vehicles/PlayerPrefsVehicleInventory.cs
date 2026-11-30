using MautKaKuva.Data;
using UnityEngine;

namespace MautKaKuva.Vehicles
{
    public sealed class PlayerPrefsVehicleInventory : IVehicleInventory
    {
        private const string CoinsKey = "mkk.coins";
        private const string OwnedKey = "mkk.vehicles.owned";
        private const string SelectedKey = "mkk.vehicles.selected";
        private const string DefaultVehicle = "buggy";
        private const int StartingCoins = 100000;

        public int Coins => PlayerPrefs.GetInt(CoinsKey, StartingCoins);

        public string SelectedId => PlayerPrefs.GetString(SelectedKey, DefaultVehicle);

        public void AddCoins(int amount)
        {
            PlayerPrefs.SetInt(CoinsKey, Mathf.Max(0, Coins + amount));
            PlayerPrefs.Save();
        }

        public bool Owns(string vehicleId)
        {
            if (vehicleId == DefaultVehicle)
            {
                return true;
            }

            string owned = "," + PlayerPrefs.GetString(OwnedKey, string.Empty) + ",";
            return owned.Contains("," + vehicleId + ",");
        }

        public bool TryBuy(VehicleData data)
        {
            if (Owns(data.VehicleId) || Coins < data.Price)
            {
                return false;
            }

            PlayerPrefs.SetInt(CoinsKey, Coins - data.Price);
            string owned = PlayerPrefs.GetString(OwnedKey, string.Empty);
            PlayerPrefs.SetString(OwnedKey, owned.Length == 0 ? data.VehicleId : owned + "," + data.VehicleId);
            PlayerPrefs.Save();
            return true;
        }

        public void Select(string vehicleId)
        {
            if (!Owns(vehicleId))
            {
                return;
            }

            PlayerPrefs.SetString(SelectedKey, vehicleId);
            PlayerPrefs.Save();
        }

        public int LevelOf(string vehicleId, UpgradeKind kind)
        {
            return PlayerPrefs.GetInt(LevelKey(vehicleId, kind), 0);
        }

        public bool TryUpgrade(VehicleData data, UpgradeKind kind)
        {
            int level = LevelOf(data.VehicleId, kind);

            if (!Owns(data.VehicleId) || level >= VehicleUpgrades.MaxLevel)
            {
                return false;
            }

            int cost = VehicleUpgrades.Cost(data, level);

            if (Coins < cost)
            {
                return false;
            }

            PlayerPrefs.SetInt(CoinsKey, Coins - cost);
            PlayerPrefs.SetInt(LevelKey(data.VehicleId, kind), level + 1);
            PlayerPrefs.Save();
            return true;
        }

        public int[] Levels(string vehicleId)
        {
            int[] levels = new int[VehicleUpgrades.KindCount];

            for (int i = 0; i < levels.Length; i++)
            {
                levels[i] = LevelOf(vehicleId, (UpgradeKind)i);
            }

            return levels;
        }

        private static string LevelKey(string vehicleId, UpgradeKind kind)
        {
            return "mkk.vehicle." + vehicleId + "." + kind;
        }
    }
}
