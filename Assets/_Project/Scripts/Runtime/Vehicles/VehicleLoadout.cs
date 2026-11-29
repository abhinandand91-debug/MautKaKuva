using MautKaKuva.Data;

namespace MautKaKuva.Vehicles
{
    public static class VehicleLoadout
    {
        public static ResolvedVehicle ResolveSelected(VehicleCatalog catalog, IVehicleInventory inventory)
        {
            if (catalog == null || catalog.Default == null)
            {
                return null;
            }

            VehicleData data = catalog.Find(inventory.SelectedId);

            if (data == null || !inventory.Owns(data.VehicleId))
            {
                data = catalog.Default;
            }

            return VehicleUpgrades.Resolve(data, inventory.Levels(data.VehicleId));
        }
    }
}
