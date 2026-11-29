using System;
using MautKaKuva.Flow;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.UI
{
    public sealed class FootballSetupPanelView : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Button teamButton;
        [SerializeField] private Button timeButton;
        [SerializeField] private Button difficultyButton;
        [SerializeField] private Button startButton;
        [SerializeField] private Button menuButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Text teamLabel;
        [SerializeField] private Text timeLabel;
        [SerializeField] private Text difficultyLabel;

        private FootballPreferences preferences;

        public event Action StartClicked;
        public event Action MenuClicked;
        public event Action SettingsClicked;

        public void Bind(FootballPreferences value)
        {
            preferences = value;
            teamButton.onClick.AddListener(OnTeam);
            timeButton.onClick.AddListener(OnTime);
            difficultyButton.onClick.AddListener(OnDifficulty);
            startButton.onClick.AddListener(() => StartClicked?.Invoke());
            menuButton.onClick.AddListener(() => MenuClicked?.Invoke());
            settingsButton.onClick.AddListener(() => SettingsClicked?.Invoke());
            Refresh();
        }

        public void SetVisible(bool visible)
        {
            root.SetActive(visible);
        }

        private void OnTeam()
        {
            preferences.CycleTeam();
            Refresh();
        }

        private void OnTime()
        {
            preferences.CycleTime();
            Refresh();
        }

        private void OnDifficulty()
        {
            preferences.CycleDifficulty();
            Refresh();
        }

        private void Refresh()
        {
            teamLabel.text = "TEAMS: " + preferences.TeamLabel;
            timeLabel.text = "MATCH: " + preferences.TimeLabel;
            difficultyLabel.text = "AI: " + preferences.DifficultyLabel;
        }
    }
}
