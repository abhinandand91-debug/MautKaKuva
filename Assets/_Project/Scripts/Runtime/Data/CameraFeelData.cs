using UnityEngine;

namespace MautKaKuva.Data
{
    [CreateAssetMenu(menuName = "MautKaKuva/Camera Feel", fileName = "CameraFeel")]
    public sealed class CameraFeelData : ScriptableObject
    {
        [Header("Speed feel")]
        [SerializeField] private float speedForMaxEffect = 14f;
        [SerializeField] private float speedSharpness = 3f;
        [SerializeField] private float fovKick = 9f;
        [SerializeField, Range(0f, 0.6f)] private float pullBack = 0.18f;

        [Header("Look ahead")]
        [SerializeField] private float lookAheadDistance = 4f;
        [SerializeField] private float lookAheadSharpness = 2.5f;

        [Header("Shake")]
        [SerializeField] private float shakeOffset = 0.55f;
        [SerializeField] private float shakeRollDegrees = 2.5f;
        [SerializeField] private float shakeFrequency = 22f;
        [SerializeField] private float traumaDecayPerSecond = 1.6f;

        [Header("Impacts")]
        [SerializeField] private float traumaPerDamage = 0.012f;
        [SerializeField, Range(0f, 1f)] private float maxHitTrauma = 0.6f;
        [SerializeField, Range(0f, 1f)] private float dealHitTrauma = 0.12f;
        [SerializeField, Range(0f, 1f)] private float killTrauma = 0.4f;
        [SerializeField, Range(0f, 1f)] private float deathTrauma = 0.95f;
        [SerializeField, Range(0f, 1f)] private float towAttachTrauma = 0.3f;
        [SerializeField] private float impactFovPunch = 5f;
        [SerializeField] private float punchSharpness = 9f;

        [Header("Follow")]
        [SerializeField] private float followPositionSharpness = 20f;
        [SerializeField] private float followYawSharpness = 7f;
        [SerializeField] private float bankDegrees = 2.2f;
        [SerializeField] private float teleportDistance = 8f;

        [Header("Collision")]
        [SerializeField] private float minCollisionImpulse = 2.5f;
        [SerializeField] private float collisionTraumaScale = 0.06f;
        [SerializeField, Range(0f, 1f)] private float maxCollisionTrauma = 0.35f;
        [SerializeField] private float collisionCooldownSeconds = 0.25f;
        [SerializeField] private float minHitDamage = 2f;
        [SerializeField] private float hitCooldownSeconds = 0.09f;
        [SerializeField, Range(0.3f, 1f)] private float maxTrauma = 0.8f;
        [SerializeField, Range(0f, 0.6f)] private float boostPullBack = 0.3f;
        [SerializeField] private float boostFovKick = 9f;
        [SerializeField] private float boostSharpness = 5f;
        [SerializeField, Range(0f, 0.2f)] private float fireTrauma = 0.015f;
        [SerializeField] private float fireCooldownSeconds = 0.07f;
        [SerializeField, Range(0f, 1f)] private float freezeDealTrauma = 0.1f;
        [SerializeField, Range(0f, 1f)] private float frozenSelfTrauma = 0.25f;
        [SerializeField] private float frozenSelfHitStopSeconds = 0.05f;

        [Header("Hit stop")]
        [SerializeField] private float killHitStopSeconds = 0.07f;
        [SerializeField] private float deathHitStopSeconds = 0.14f;
        [SerializeField, Range(0f, 1f)] private float hitStopTimeScale = 0.05f;

        public float BoostPullBack => boostPullBack;
        public float BoostFovKick => boostFovKick;
        public float BoostSharpness => boostSharpness;
        public float FireTrauma => fireTrauma;
        public float FireCooldownSeconds => fireCooldownSeconds;
        public float FreezeDealTrauma => freezeDealTrauma;
        public float FrozenSelfTrauma => frozenSelfTrauma;
        public float FrozenSelfHitStopSeconds => frozenSelfHitStopSeconds;
        public float FollowPositionSharpness => followPositionSharpness;
        public float FollowYawSharpness => followYawSharpness;
        public float BankDegrees => bankDegrees;
        public float TeleportDistance => teleportDistance;
        public float MinCollisionImpulse => minCollisionImpulse;
        public float CollisionTraumaScale => collisionTraumaScale;
        public float MaxCollisionTrauma => maxCollisionTrauma;
        public float CollisionCooldownSeconds => collisionCooldownSeconds;
        public float MinHitDamage => minHitDamage;
        public float HitCooldownSeconds => hitCooldownSeconds;
        public float MaxTrauma => maxTrauma;
        public float SpeedForMaxEffect => speedForMaxEffect;
        public float SpeedSharpness => speedSharpness;
        public float FovKick => fovKick;
        public float PullBack => pullBack;
        public float LookAheadDistance => lookAheadDistance;
        public float LookAheadSharpness => lookAheadSharpness;
        public float ShakeOffset => shakeOffset;
        public float ShakeRollDegrees => shakeRollDegrees;
        public float ShakeFrequency => shakeFrequency;
        public float TraumaDecayPerSecond => traumaDecayPerSecond;
        public float TraumaPerDamage => traumaPerDamage;
        public float MaxHitTrauma => maxHitTrauma;
        public float DealHitTrauma => dealHitTrauma;
        public float KillTrauma => killTrauma;
        public float DeathTrauma => deathTrauma;
        public float TowAttachTrauma => towAttachTrauma;
        public float ImpactFovPunch => impactFovPunch;
        public float PunchSharpness => punchSharpness;
        public float KillHitStopSeconds => killHitStopSeconds;
        public float DeathHitStopSeconds => deathHitStopSeconds;
        public float HitStopTimeScale => hitStopTimeScale;
    }
}
