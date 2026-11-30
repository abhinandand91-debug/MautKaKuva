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
        [SerializeField] private ModeCardView teamCard;
        [SerializeField] private Button settingsButton;
        [SerializeField] private SettingsPanelView settingsPanel;
        [SerializeField] private Button vehiclesButton;
        [SerializeField] private VehiclePanelView vehiclePanel;
        [SerializeField] private Text coinsLabel;
        [SerializeField] private Button quitButton;
        [SerializeField] private QuitPanelView quitPanel;
        [SerializeField] private MautKaKuva.Data.GameDatabase database;

        private void Start()
        {
            Time.timeScale = 1f;
            MautKaKuva.Quality.GraphicsQuality.Apply();
            settingsPanel.Bind(ControlPreferences.Load());
            settingsButton.onClick.AddListener(settingsPanel.Show);
            MautKaKuva.Vehicles.PlayerPrefsVehicleInventory inventory = new MautKaKuva.Vehicles.PlayerPrefsVehicleInventory();
            vehiclePanel.Bind(database.Vehicles, inventory);
            vehiclePanel.Changed += () => coinsLabel.text = "COINS  " + inventory.Coins;
            coinsLabel.text = "COINS  " + inventory.Coins;
            vehiclesButton.onClick.AddListener(vehiclePanel.Show);
            deathCard.Clicked += OpenWellOfDeath;
            footballCard.SetLocked(!SceneLoader.Exists(SceneNames.Football));
            footballCard.Clicked += OpenFootball;
            teamCard.SetLocked(!SceneLoader.Exists(SceneNames.TeamBattle));
            teamCard.Clicked += OpenTeamBattle;
            quitButton.onClick.AddListener(quitPanel.Show);
            quitPanel.Confirmed += QuitGame;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                HandleBack();
            }
        }

        private void HandleBack()
        {
            if (quitPanel.IsOpen)
            {
                quitPanel.Hide();
            }
            else if (vehiclePanel.IsOpen)
            {
                vehiclePanel.Hide();
            }
            else if (settingsPanel.IsOpen)
            {
                settingsPanel.Hide();
            }
            else
            {
                quitPanel.Show();
            }
        }

        private void QuitGame()
        {
            Application.Quit();
        }

        private void OpenWellOfDeath()
        {
            SceneLoader.Load(SceneNames.Gameplay);
        }

        private void OpenTeamBattle()
        {
            SceneLoader.Load(SceneNames.TeamBattle);
        }

        private void OpenFootball()
        {
            SceneLoader.Load(SceneNames.Football);
        }
    }
}
