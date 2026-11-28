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

        [Header("Handling")]
        [SerializeField] private float mass = 1f;
        [SerializeField, Range(1f, 20f)] private float grip = 9f;
        [SerializeField] private float coastDeceleration = 6f;
        [SerializeField] private float brakeFactor = 1.8f;

        [Header("Impacts")]
        [SerializeField, Range(0f, 1f)] private float wallBounce = 0.35f;
        [SerializeField, Range(0f, 1f)] private float carRestitution = 0.4f;

        public float MaxSpeed => maxSpeed;
        public float ReverseFactor => reverseFactor;
        public float Acceleration => acceleration;
        public float TurnRate => turnRate;
        public float Mass => mass;
        public float Grip => grip;
        public float CoastDeceleration => coastDeceleration;
        public float BrakeFactor => brakeFactor;
        public float WallBounce => wallBounce;
        public float CarRestitution => carRestitution;
    }
}
