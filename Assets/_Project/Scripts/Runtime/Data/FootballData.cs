using UnityEngine;

namespace MautKaKuva.Data
{
    [CreateAssetMenu(menuName = "MautKaKuva/Football", fileName = "Football")]
    public sealed class FootballData : ScriptableObject
    {
        [Header("Match")]
        [SerializeField, Range(1, 3)] private int teamSize = 2;
        [SerializeField] private float matchSeconds = 180f;
        [SerializeField] private float countdownSeconds = 3f;
        [SerializeField] private float goalPauseSeconds = 3f;

        [Header("Ball")]
        [SerializeField] private float ballRadius = 1.6f;
        [SerializeField] private float ballMass = 0.8f;
        [SerializeField] private float ballDrag = 0.35f;
        [SerializeField, Range(0f, 1f)] private float wallRestitution = 0.78f;
        [SerializeField, Range(0f, 1.5f)] private float carRestitution = 0.85f;
        [SerializeField, Range(0f, 1f)] private float carRecoil = 0.2f;
        [SerializeField] private float boostKickBonus = 1.25f;

        [Header("Goal")]
        [SerializeField] private float goalHalfWidth = 6.5f;
        [SerializeField] private float goalDepth = 7f;

        [Header("Boost")]
        [SerializeField] private float boostMax = 100f;
        [SerializeField] private float startBoost = 35f;
        [SerializeField] private float boostUsePerSecond = 34f;
        [SerializeField] private float boostSpeedFactor = 1.45f;
        [SerializeField] private float boostAccelFactor = 1.6f;
        [SerializeField] private float dashCost = 25f;
        [SerializeField] private float dashSpeed = 9f;
        [SerializeField] private float dashCooldown = 1.2f;
        [SerializeField] private float smallPadAmount = 30f;
        [SerializeField] private float bigPadAmount = 100f;
        [SerializeField] private float smallPadRespawn = 4f;
        [SerializeField] private float bigPadRespawn = 8f;
        [SerializeField] private float padRadius = 1.9f;

        [Header("Cars")]
        [SerializeField] private CarTuningData carTuning;

        public int TeamSize => teamSize;
        public float MatchSeconds => matchSeconds;
        public float CountdownSeconds => countdownSeconds;
        public float GoalPauseSeconds => goalPauseSeconds;
        public float BallRadius => ballRadius;
        public float BallMass => ballMass;
        public float BallDrag => ballDrag;
        public float WallRestitution => wallRestitution;
        public float CarRestitution => carRestitution;
        public float CarRecoil => carRecoil;
        public float BoostKickBonus => boostKickBonus;
        public float GoalHalfWidth => goalHalfWidth;
        public float GoalDepth => goalDepth;
        public float BoostMax => boostMax;
        public float StartBoost => startBoost;
        public float BoostUsePerSecond => boostUsePerSecond;
        public float BoostSpeedFactor => boostSpeedFactor;
        public float BoostAccelFactor => boostAccelFactor;
        public float DashCost => dashCost;
        public float DashSpeed => dashSpeed;
        public float DashCooldown => dashCooldown;
        public float SmallPadAmount => smallPadAmount;
        public float BigPadAmount => bigPadAmount;
        public float SmallPadRespawn => smallPadRespawn;
        public float BigPadRespawn => bigPadRespawn;
        public float PadRadius => padRadius;
        public CarTuningData CarTuning => carTuning;
    }
}
