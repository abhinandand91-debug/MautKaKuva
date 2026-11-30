using System;
using UnityEngine;

namespace MautKaKuva.Controls
{
    public sealed class ControlPreferences : IControlPreferences
    {
        private const string ModeKey = "mkk.steeringMode3";
        private const string AssistKey = "mkk.assistLevel";
        private const string AimKey = "mkk.aimAssist";
        private const string LeftKey = "mkk.leftHanded";
        private const string HapticsKey = "mkk.haptics";
        private const int AssistLevels = 3;

        public event Action Changed;

        public SteeringMode Mode { get; private set; } = SteeringMode.Tank;
        public int AssistLevel { get; private set; } = 1;
        public bool AimAssist { get; private set; } = true;
        public bool LeftHanded { get; private set; }
        public bool HapticsEnabled { get; private set; } = true;

        public float AssistStrength => AssistLevel * 0.5f;

        public static ControlPreferences Load()
        {
            ControlPreferences preferences = new ControlPreferences();
            preferences.Mode = (SteeringMode)PlayerPrefs.GetInt(ModeKey, (int)SteeringMode.Tank);
            preferences.AssistLevel = Mathf.Clamp(PlayerPrefs.GetInt(AssistKey, 1), 0, AssistLevels - 1);
            preferences.AimAssist = PlayerPrefs.GetInt(AimKey, 1) == 1;
            preferences.LeftHanded = PlayerPrefs.GetInt(LeftKey, 0) == 1;
            preferences.HapticsEnabled = PlayerPrefs.GetInt(HapticsKey, 1) == 1;
            return preferences;
        }

        public void CycleMode()
        {
            Mode = Mode == SteeringMode.Tank ? SteeringMode.Direction : SteeringMode.Tank;
            Commit();
        }

        public void CycleAssist()
        {
            AssistLevel = (AssistLevel + 1) % AssistLevels;
            Commit();
        }

        public void ToggleAimAssist()
        {
            AimAssist = !AimAssist;
            Commit();
        }

        public void ToggleLeftHanded()
        {
            LeftHanded = !LeftHanded;
            Commit();
        }

        public void ToggleHaptics()
        {
            HapticsEnabled = !HapticsEnabled;
            Commit();
        }

        private void Commit()
        {
            PlayerPrefs.SetInt(ModeKey, (int)Mode);
            PlayerPrefs.SetInt(AssistKey, AssistLevel);
            PlayerPrefs.SetInt(AimKey, AimAssist ? 1 : 0);
            PlayerPrefs.SetInt(LeftKey, LeftHanded ? 1 : 0);
            PlayerPrefs.SetInt(HapticsKey, HapticsEnabled ? 1 : 0);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }
    }
}
