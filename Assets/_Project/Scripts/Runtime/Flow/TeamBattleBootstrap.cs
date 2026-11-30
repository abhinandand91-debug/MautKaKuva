using MautKaKuva.Controls;
using MautKaKuva.Data;
using MautKaKuva.Presentation;
using MautKaKuva.UI;
using UnityEngine;

namespace MautKaKuva.Flow
{
    public sealed class TeamBattleBootstrap : MonoBehaviour
    {
        [SerializeField] private GameDatabase database;
        [SerializeField] private MatchPresenter presenter;
        [SerializeField] private CameraRig cameraRig;
        [SerializeField] private ControlsHub controls;
        [SerializeField] private HapticsPlayer haptics;
        [SerializeField] private TeamBattleHudView hud;
        [SerializeField] private TeamBattleResultPanelView resultPanel;
        [SerializeField] private SettingsPanelView settingsPanel;
        [SerializeField] private HudLayoutMirror layoutMirror;
        [SerializeField] private UnityEngine.UI.Button cameraButton;
        [SerializeField] private LockButtonView lockButton;
        [SerializeField] private MinimapView minimap;

        private readonly GameStateMachine machine = new GameStateMachine();
        private TeamBattleStates states;

        private void Start()
        {
            Time.timeScale = 1f;
            MautKaKuva.Quality.GraphicsQuality.Apply();
            ControlPreferences preferences = ControlPreferences.Load();
            haptics.SetPreferences(preferences);
            resultPanel.Hide();
            settingsPanel.Bind(preferences);
            layoutMirror.Bind(preferences);
            TeamBattleSession session = new TeamBattleSession(database, presenter, cameraRig, controls, preferences, haptics, hud, resultPanel);
            MautKaKuva.Vehicles.PlayerPrefsVehicleInventory inventory = new MautKaKuva.Vehicles.PlayerPrefsVehicleInventory();
            session.Inventory = inventory;
            presenter.VehicleCatalog = database.Vehicles;
            presenter.LookStore = new MautKaKuva.Persistence.PlayerPrefsCarLookStore();
            session.LockButton = lockButton;
            session.Minimap = minimap;
            states = new TeamBattleStates(session, machine);
            cameraButton.onClick.AddListener(cameraRig.CycleProfile);
            cameraButton.gameObject.SetActive(!cameraRig.IsLocked);
            machine.Change(states.Playing);
        }

        private void Update()
        {
            machine.Tick();
        }

        private void FixedUpdate()
        {
            machine.FixedTick();
        }
    }
}
