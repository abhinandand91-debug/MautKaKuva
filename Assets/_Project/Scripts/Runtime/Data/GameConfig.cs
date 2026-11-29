using UnityEngine;

namespace MautKaKuva.Data
{
    [CreateAssetMenu(menuName = "MautKaKuva/Game Config", fileName = "GameConfig")]
    public sealed class GameConfig : ScriptableObject
    {
        [Header("Health")]
        [SerializeField] private float playerMaxHealth = 200f;
        [SerializeField] private float killHeal = 30f;
        [SerializeField] private float escapeHeal = 25f;
        [SerializeField] private int livesPerLevel = 3;
        [SerializeField] private float respawnInvulnerability = 2f;

        [Header("Freeze And Pads")]
        [SerializeField] private float freezeThresholdFraction = 0.2f;
        [SerializeField] private float freezeDuration = 6f;
        [SerializeField] private float padKillDelay = 1f;
        [SerializeField] private int killScore = 1;

        [Header("Towing")]
        [SerializeField] private float ropeLength = 3.4f;
        [SerializeField] private float towAttachRange = 0.5f;
        [SerializeField, Range(0.3f, 1f)] private float towSpeedFactor = 0.8f;
        [SerializeField, Range(0f, 1f)] private float towDropDamageFraction = 0.15f;
        [SerializeField] private float towCooldown = 1.5f;

        [Header("Loadout")]
        [SerializeField] private int loadoutSlots = 2;

        [Header("Arena")]
        [SerializeField] private float arenaRadius = 30f;
        [SerializeField] private float carRadius = 1.3f;
        [SerializeField] private float padRadius = 2.5f;
        [SerializeField] private float padRingFraction = 0.6f;

        [Header("Combat")]
        [SerializeField] private float contactCooldown = 0.5f;
        [SerializeField] private float minHitSpeed = 3f;

        [Header("Prototype")]
        [SerializeField] private bool unlockEverything = true;

        public float PlayerMaxHealth => playerMaxHealth;
        public float KillHeal => killHeal;
        public float EscapeHeal => escapeHeal;
        public int LivesPerLevel => livesPerLevel;
        public float RespawnInvulnerability => respawnInvulnerability;
        public float FreezeThresholdFraction => freezeThresholdFraction;
        public float FreezeDuration => freezeDuration;
        public float PadKillDelay => padKillDelay;
        public int KillScore => killScore;
        public float RopeLength => ropeLength;
        public float TowAttachRange => towAttachRange;
        public float TowSpeedFactor => towSpeedFactor;
        public float TowDropDamageFraction => towDropDamageFraction;
        public float TowCooldown => towCooldown;
        public int LoadoutSlots => loadoutSlots;
        public float ArenaRadius => arenaRadius;

        public GameConfig CloneWithArena(float radius)
        {
            GameConfig copy = Instantiate(this);
            copy.arenaRadius = radius;
            return copy;
        }
        public float CarRadius => carRadius;
        public float PadRadius => padRadius;
        public float PadRingFraction => padRingFraction;
        public float ContactCooldown => contactCooldown;
        public float MinHitSpeed => minHitSpeed;
        public bool UnlockEverything => unlockEverything;
    }
}
