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
        [SerializeField, Tooltip("0 = use acceleration x brake factor")] private float brakeDeceleration;

        [Header("Turret")]
        [SerializeField] private float turretRotationSpeed = 420f;
        [SerializeField] private float turretSmoothingTime = 0.08f;
        [SerializeField] private float turretMaxAngle = 55f;
        [SerializeField] private Vector2 turretMountOffset;
        [SerializeField] private float turretMuzzleDistance;

        [Header("Hull")]
        [SerializeField] private float radius = 1.3f;
        [SerializeField] private float segmentHalfLength;
        [SerializeField] private float yawInertia = 1.7f;

        [Header("Engine")]
        [SerializeField, Range(0f, 0.9f)] private float powerFalloff = 0.3f;

        [Header("Steering")]
        [SerializeField, Range(0.5f, 1.5f)] private float stickSensitivity = 1f;
        [SerializeField] private float maxSteerAngle = 32f;
        [SerializeField, Range(0.2f, 1f)] private float highSpeedSteerFraction = 0.45f;
        [SerializeField] private float wheelBase = 2.6f;
        [SerializeField, Range(0.3f, 0.7f)] private float frontWeightBias = 0.5f;

        [Header("Tyres")]
        [SerializeField, Range(0.4f, 1.6f)] private float frontGripFactor = 1f;
        [SerializeField, Range(0.4f, 1.6f)] private float rearGripFactor = 0.95f;
        [SerializeField, Range(0.1f, 1f)] private float handbrakeRearGrip = 0.4f;
        [SerializeField, Range(0f, 0.5f)] private float weightTransfer = 0.22f;

        [Header("Stability")]
        [SerializeField] private float tipLateralAccel;
        [SerializeField] private float tipRecoverSeconds = 1.3f;

        [Header("Combat")]
        [SerializeField] private float ramDamageScale = 1f;
        [SerializeField] private float damageTakenScale = 1f;
        [SerializeField] private float towCapacity = 1f;

        [Header("Impacts")]
        [SerializeField, Range(0f, 1f)] private float wallBounce = 0.35f;
        [SerializeField, Range(0f, 1f)] private float carRestitution = 0.4f;

        public float Radius => radius;
        public float SegmentHalfLength => segmentHalfLength;
        public float YawInertia => yawInertia;
        public float PowerFalloff => powerFalloff;
        public float StickSensitivity => stickSensitivity;
        public float MaxSteerAngle => maxSteerAngle;
        public float HighSpeedSteerFraction => highSpeedSteerFraction;
        public float WheelBase => wheelBase;
        public float FrontWeightBias => frontWeightBias;
        public float FrontGripFactor => frontGripFactor;
        public float RearGripFactor => rearGripFactor;
        public float HandbrakeRearGrip => handbrakeRearGrip;
        public float WeightTransfer => weightTransfer;
        public float TipLateralAccel => tipLateralAccel;
        public float TipRecoverSeconds => tipRecoverSeconds;
        public float RamDamageScale => ramDamageScale;
        public float DamageTakenScale => damageTakenScale;
        public float TowCapacity => towCapacity;
        public float MaxSpeed => maxSpeed;
        public float ReverseFactor => reverseFactor;
        public float Acceleration => acceleration;
        public float TurnRate => turnRate;
        public float Mass => mass;
        public float Grip => grip;
        public float CoastDeceleration => coastDeceleration;
        public float BrakeFactor => brakeFactor;
        public float BrakeDeceleration => brakeDeceleration;
        public float WallBounce => wallBounce;
        public float CarRestitution => carRestitution;
        public float TurretRotationSpeed => turretRotationSpeed;
        public float TurretSmoothingTime => turretSmoothingTime;
        public float TurretMaxAngle => turretMaxAngle;
        public Vector2 TurretMountOffset => turretMountOffset;
        public float TurretMuzzleDistance => turretMuzzleDistance;

        public CarTuningData Scaled(float speed, float acceleration, float gripScale, float steer, float damageTaken)
        {
            CarTuningData copy = Instantiate(this);
            copy.maxSpeed *= speed;
            copy.acceleration *= acceleration;
            copy.grip *= gripScale;
            copy.maxSteerAngle *= steer;
            copy.damageTakenScale *= damageTaken;
            return copy;
        }
    }
}
