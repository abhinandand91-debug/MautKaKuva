using MautKaKuva.Controls;
using MautKaKuva.UI;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.Flow
{
    public sealed class MenuBootstrap : MonoBehaviour
    {
        [SerializeField] private ModeCardView deathCard;
        [SerializeField] private ModeCardView footballCard;
        [SerializeField] private Button settingsButton;
        [SerializeField] private SettingsPanelView settingsPanel;

        private void Start()
        {
            Time.timeScale = 1f;
            settingsPanel.Bind(ControlPreferences.Load());
            settingsButton.onClick.AddListener(settingsPanel.Show);
            deathCard.Clicked += OpenWellOfDeath;
            footballCard.SetLocked(!SceneLoader.Exists(SceneNames.Football));
            footballCard.Clicked += OpenFootball;
        }

        private void OpenWellOfDeath()
        {
            SceneLoader.Load(SceneNames.Gameplay);
        }

        private void OpenFootball()
        {
            SceneLoader.Load(SceneNames.Football);
        }
    }
}
