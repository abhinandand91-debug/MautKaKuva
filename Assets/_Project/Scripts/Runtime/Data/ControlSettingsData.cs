using UnityEngine;

namespace MautKaKuva.Data
{
    [CreateAssetMenu(menuName = "MautKaKuva/Control Settings", fileName = "ControlSettings")]
    public sealed class ControlSettingsData : ScriptableObject
    {
        [Header("Stick shape")]
        [SerializeField, Range(0f, 0.5f)] private float deadZone = 0.06f;
        [SerializeField, Range(0.5f, 1f)] private float saturation = 0.85f;
        [SerializeField, Range(0.5f, 3f)] private float responseExponent = 1f;

        [Header("Smoothing (seconds)")]
        [SerializeField, Range(0f, 0.3f)] private float attackTime = 0.02f;
        [SerializeField, Range(0f, 0.3f)] private float releaseTime = 0.07f;

        [Header("Touch joystick")]
        [SerializeField] private float stickRadius = 150f;
        [SerializeField] private bool ringFollowsFinger = false;
        [SerializeField] private bool fixedBase = true;
        [SerializeField, Range(0f, 1f)] private float idleAlpha = 0.25f;
        [SerializeField, Range(0f, 1f)] private float activeAlpha = 0.9f;
        [SerializeField] private float fadeSharpness = 14f;
        [SerializeField] private float returnSharpness = 22f;

        [Header("Haptics")]
        [SerializeField] private bool hapticsEnabled = true;
        [SerializeField, Range(0f, 1f)] private float hapticStrength = 1f;

        public float DeadZone => deadZone;
        public float Saturation => saturation;
        public float ResponseExponent => responseExponent;
        public float AttackTime => attackTime;
        public float ReleaseTime => releaseTime;
        public float StickRadius => stickRadius;
        public bool RingFollowsFinger => ringFollowsFinger;
        public bool FixedBase => fixedBase;
        public float IdleAlpha => idleAlpha;
        public float ActiveAlpha => activeAlpha;
        public float FadeSharpness => fadeSharpness;
        public float ReturnSharpness => returnSharpness;
        public bool HapticsEnabled => hapticsEnabled;
        public float HapticStrength => hapticStrength;
    }
}
