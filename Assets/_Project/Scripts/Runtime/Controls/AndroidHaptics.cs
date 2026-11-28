#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine;

namespace MautKaKuva.Controls
{
    public sealed class AndroidHaptics : IHapticDevice
    {
        private const int FirstSdkWithEffects = 26;

        private readonly AndroidJavaObject vibrator;
        private readonly AndroidJavaClass effectClass;

        public AndroidHaptics()
        {
            vibrator = FindVibrator();

            if (ReadSdkVersion() >= FirstSdkWithEffects)
            {
                effectClass = new AndroidJavaClass("android.os.VibrationEffect");
            }
        }

        public void Vibrate(HapticKind kind, float strength)
        {
            if (vibrator == null)
            {
                Handheld.Vibrate();
                return;
            }

            long milliseconds = Milliseconds(kind);

            if (effectClass == null)
            {
                vibrator.Call("vibrate", milliseconds);
                return;
            }

            VibrateWithEffect(milliseconds, Amplitude(kind, strength));
        }

        private void VibrateWithEffect(long milliseconds, int amplitude)
        {
            using (AndroidJavaObject effect = effectClass.CallStatic<AndroidJavaObject>("createOneShot", milliseconds, amplitude))
            {
                vibrator.Call("vibrate", effect);
            }
        }

        private static AndroidJavaObject FindVibrator()
        {
            using (AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                return activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
            }
        }

        private static int ReadSdkVersion()
        {
            using (AndroidJavaClass version = new AndroidJavaClass("android.os.Build$VERSION"))
            {
                return version.GetStatic<int>("SDK_INT");
            }
        }

        private static long Milliseconds(HapticKind kind)
        {
            switch (kind)
            {
                case HapticKind.Tick:
                    return 8;
                case HapticKind.Light:
                    return 16;
                case HapticKind.Medium:
                    return 28;
                default:
                    return 50;
            }
        }

        private static int Amplitude(HapticKind kind, float strength)
        {
            return Mathf.Clamp(Mathf.RoundToInt(BaseAmplitude(kind) * strength), 1, 255);
        }

        private static int BaseAmplitude(HapticKind kind)
        {
            switch (kind)
            {
                case HapticKind.Tick:
                    return 40;
                case HapticKind.Light:
                    return 90;
                case HapticKind.Medium:
                    return 160;
                default:
                    return 255;
            }
        }
    }
}
#endif
