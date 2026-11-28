using MautKaKuva.Data;
using UnityEngine;

namespace MautKaKuva.Controls
{
    public sealed class HapticsPlayer : MonoBehaviour, IHaptics
    {
        [SerializeField] private ControlSettingsData settings;

        private IHapticDevice device;

        private void Awake()
        {
            device = CreateDevice();
        }

        public void Pulse(HapticKind kind)
        {
            if (!settings.HapticsEnabled)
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
