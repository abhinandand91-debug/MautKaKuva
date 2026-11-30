using MautKaKuva.Controls;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.UI
{
    public sealed class SettingsPanelView : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Button steeringButton;
        [SerializeField] private Button assistButton;
        [SerializeField] private Button aimButton;
        [SerializeField] private Button leftHandedButton;
        [SerializeField] private Button hapticsButton;
        [SerializeField] private Button graphicsButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private Text steeringLabel;
        [SerializeField] private Text assistLabel;
        [SerializeField] private Text aimLabel;
        [SerializeField] private Text leftHandedLabel;
        [SerializeField] private Text hapticsLabel;
        [SerializeField] private Text graphicsLabel;

        private ControlPreferences preferences;

        public void Bind(ControlPreferences value)
        {
            preferences = value;
            steeringButton.onClick.AddListener(preferences.CycleMode);
            assistButton.onClick.AddListener(preferences.CycleAssist);
            aimButton.onClick.AddListener(preferences.ToggleAimAssist);
            leftHandedButton.onClick.AddListener(preferences.ToggleLeftHanded);
            hapticsButton.onClick.AddListener(preferences.ToggleHaptics);
            graphicsButton.onClick.AddListener(OnGraphics);
            closeButton.onClick.AddListener(Hide);
            preferences.Changed += Refresh;
            Refresh();
            Hide();
        }

        private void OnGraphics()
        {
            MautKaKuva.Quality.GraphicsQuality.Cycle();
            Refresh();
        }

        public bool IsOpen => root.activeSelf;

        public void Show()
        {
            root.SetActive(true);
        }

        public void Hide()
        {
            root.SetActive(false);
        }

        private void Refresh()
        {
            steeringLabel.text = "STEERING: " + (preferences.Mode == SteeringMode.Tank ? "TANK" : "DIRECTION");
            assistLabel.text = "HANDLING: " + AssistName(preferences.AssistLevel);
            aimLabel.text = "AIM ASSIST: " + OnOff(preferences.AimAssist);
            leftHandedLabel.text = "LEFT HANDED: " + OnOff(preferences.LeftHanded);
            hapticsLabel.text = "VIBRATION: " + OnOff(preferences.HapticsEnabled);
            graphicsLabel.text = "GRAPHICS: " + MautKaKuva.Quality.GraphicsQuality.Label();
        }

        private static string OnOff(bool value)
        {
            return value ? "ON" : "OFF";
        }

        private static string AssistName(int level)
        {
            switch (level)
            {
                case 0:
                    return "SIMULATION";
                case 1:
                    return "BALANCED";
                default:
                    return "ARCADE";
            }
        }
    }
}
