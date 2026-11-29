using MautKaKuva.Data;

namespace MautKaKuva.Vehicles
{
    public sealed class ResolvedVehicle
    {
        public VehicleData Data { get; }
        public CarTuningData Tuning { get; }
        public float MaxHealth { get; }
        public float DamageScale { get; }

        public ResolvedVehicle(VehicleData data, CarTuningData tuning, float maxHealth, float damageScale)
        {
            Data = data;
            Tuning = tuning;
            MaxHealth = maxHealth;
            DamageScale = damageScale;
        }
    }
}
