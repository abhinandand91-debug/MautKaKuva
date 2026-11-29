using UnityEngine;

namespace MautKaKuva.Data
{
    [CreateAssetMenu(menuName = "MautKaKuva/Vehicle Catalog", fileName = "VehicleCatalog")]
    public sealed class VehicleCatalog : ScriptableObject
    {
        [SerializeField] private VehicleData[] vehicles;

        public VehicleData[] Vehicles => vehicles;

        public VehicleData Default => vehicles != null && vehicles.Length > 0 ? vehicles[0] : null;

        public VehicleData Find(string vehicleId)
        {
            if (vehicles == null)
            {
                return null;
            }

            for (int i = 0; i < vehicles.Length; i++)
            {
                if (vehicles[i].VehicleId == vehicleId)
                {
                    return vehicles[i];
                }
            }

            return null;
        }
    }
}
