using MautKaKuva.Data;

namespace MautKaKuva.Vehicles
{
    public interface IVehicleInventory
    {
        int Coins { get; }

        string SelectedId { get; }

        void AddCoins(int amount);

        bool Owns(string vehicleId);

        bool TryBuy(VehicleData data);

        void Select(string vehicleId);

        int LevelOf(string vehicleId, UpgradeKind kind);

        bool TryUpgrade(VehicleData data, UpgradeKind kind);

        int[] Levels(string vehicleId);
    }
}
