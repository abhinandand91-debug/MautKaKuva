using UnityEngine;

namespace MautKaKuva.Data
{
    [CreateAssetMenu(menuName = "MautKaKuva/Car Tuning", fileName = "CarTuning")]
    public sealed class CarTuningData : ScriptableObject
    {
        [SerializeField] private float maxSpeed = 12f;
        [SerializeField] private float reverseFactor = 0.4f;
        [SerializeField] private float acceleration = 20f;
        [SerializeField] private float turnRate = 150f;

        public float MaxSpeed => maxSpeed;
        public float ReverseFactor => reverseFactor;
        public float Acceleration => acceleration;
        public float TurnRate => turnRate;
    }
}
