using MautKaKuva.Data;
using UnityEngine;

namespace MautKaKuva.Vehicles
{
    public readonly struct VehicleStats
    {
        private const float SpeedReference = 18f;
        private const float AccelerationReference = 30f;
        private const float HealthReference = 180f;
        private const float MassReference = 3f;
        private const float GripReference = 14f;

        public float Speed { get; }
        public float Acceleration { get; }
        public float Handling { get; }
        public float Armor { get; }
        public float Weight { get; }

        public VehicleStats(CarTuningData tuning, float maxHealth)
        {
            Speed = Mathf.Clamp01(tuning.MaxSpeed / SpeedReference);
            Acceleration = Mathf.Clamp01(tuning.Acceleration / AccelerationReference);
            float agility = tuning.MaxSteerAngle / 45f * 0.5f + tuning.Grip / GripReference * 0.5f;
            Handling = Mathf.Clamp01(agility / tuning.Mass * Mathf.Sqrt(tuning.Mass));
            float toughness = maxHealth / HealthReference / Mathf.Max(0.5f, tuning.DamageTakenScale);
            Armor = Mathf.Clamp01(toughness);
            Weight = Mathf.Clamp01(tuning.Mass / MassReference);
        }
    }
}
