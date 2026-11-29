using MautKaKuva.Data;
using UnityEngine;

namespace MautKaKuva.Controls
{
    public sealed class HapticsPlayer : MonoBehaviour, IHaptics
    {
        [SerializeField] private ControlSettingsData settings;

        private IHapticDevice device;
        private IControlPreferences preferences;

        private void Awake()
        {
            device = CreateDevice();
        }

        public void SetPreferences(IControlPreferences value)
        {
            preferences = value;
        }

        public void Pulse(HapticKind kind)
        {
            if (!settings.HapticsEnabled || (preferences != null && !preferences.HapticsEnabled))
            {
                return;
            }

            if (settings.HapticStrength <= 0f)
            {
                return;
            }

            device.Vibrate(kind, settings.HapticStrength);
        }

        private IHapticDevice CreateDevice()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            return new AndroidHaptics();
#else
            return new NullHaptics();
#endif
        }
    }
}
