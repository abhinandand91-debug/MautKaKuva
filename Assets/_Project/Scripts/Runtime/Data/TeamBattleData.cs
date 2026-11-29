using UnityEngine;

namespace MautKaKuva.Data
{
    [CreateAssetMenu(menuName = "MautKaKuva/Team Battle", fileName = "TeamBattle")]
    public sealed class TeamBattleData : ScriptableObject
    {
        [Header("Match")]
        [SerializeField, Range(1, 4)] private int squadSize = 4;
        [SerializeField] private float prepSeconds = 10f;
        [SerializeField] private float countdownSeconds = 3f;
        [SerializeField] private float matchSeconds = 420f;
        [SerializeField] private float overtimeSeconds = 60f;
        [SerializeField] private float arenaRadius = 80f;

        [Header("Vehicle")]
        [SerializeField] private float maxHealth = 100f;
        [SerializeField, Range(0.05f, 0.5f)] private float freezeThresholdFraction = 0.2f;
        [SerializeField] private float freezeSeconds = 15f;
        [SerializeField] private float recoveryHealth = 30f;
        [SerializeField] private float recoveryProtectionSeconds = 2f;

        [Header("Capture and tether")]
        [SerializeField] private float captureRadius = 6.5f;
        [SerializeField] private float tetherLength = 3.4f;
        [SerializeField, Range(0.3f, 1f)] private float towSpeedFactor = 0.7f;
        [SerializeField, Range(0.3f, 1f)] private float towAccelFactor = 0.65f;
        [SerializeField] private float attachCooldown = 1.5f;
        [SerializeField] private float tetherMaxStress = 100f;
        [SerializeField] private float stressPerDamage = 3f;
        [SerializeField] private float stressDecayPerSecond = 10f;
        [SerializeField] private float ramStressPerImpulse = 6f;

        [Header("Destruction zones")]
        [SerializeField] private int zoneCount = 2;
        [SerializeField] private float zoneRadius = 5f;
        [SerializeField] private float zoneKillSeconds = 1f;
        [SerializeField, Range(0.2f, 0.9f)] private float zoneRingFraction = 0.55f;

        [Header("Score")]
        [SerializeField] private int freezeScore = 100;
        [SerializeField] private int destroyScore = 300;
        [SerializeField] private int breakTetherScore = 100;
        [SerializeField] private int saveTeammateScore = 150;
        [SerializeField] private int survivorScore = 50;
        [SerializeField] private int winScore = 250;

        [Header("Weapon")]
        [SerializeField] private WeaponData weapon;

        public int SquadSize => squadSize;
        public float PrepSeconds => prepSeconds;
        public float CountdownSeconds => countdownSeconds;
        public float MatchSeconds => matchSeconds;
        public float OvertimeSeconds => overtimeSeconds;
        public float ArenaRadius => arenaRadius;
        public float MaxHealth => maxHealth;
        public float FreezeThresholdFraction => freezeThresholdFraction;
        public float FreezeSeconds => freezeSeconds;
        public float RecoveryHealth => recoveryHealth;
        public float RecoveryProtectionSeconds => recoveryProtectionSeconds;
        public float CaptureRadius => captureRadius;
        public float TetherLength => tetherLength;
        public float TowSpeedFactor => towSpeedFactor;
        public float TowAccelFactor => towAccelFactor;
        public float AttachCooldown => attachCooldown;
        public float TetherMaxStress => tetherMaxStress;
        public float StressPerDamage => stressPerDamage;
        public float StressDecayPerSecond => stressDecayPerSecond;
        public float RamStressPerImpulse => ramStressPerImpulse;
        public int ZoneCount => zoneCount;
        public float ZoneRadius => zoneRadius;
        public float ZoneKillSeconds => zoneKillSeconds;
        public float ZoneRingFraction => zoneRingFraction;
        public int FreezeScore => freezeScore;
        public int DestroyScore => destroyScore;
        public int BreakTetherScore => breakTetherScore;
        public int SaveTeammateScore => saveTeammateScore;
        public int SurvivorScore => survivorScore;
        public int WinScore => winScore;
        public WeaponData Weapon => weapon;
    }
}
