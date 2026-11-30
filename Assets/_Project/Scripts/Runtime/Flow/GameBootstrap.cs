using MautKaKuva.Controls;
using MautKaKuva.Data;
using MautKaKuva.Persistence;
using MautKaKuva.Presentation;
using MautKaKuva.UI;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.Flow
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private GameDatabase database;
        [SerializeField] private MatchPresenter presenter;
        [SerializeField] private CameraRig cameraRig;
        [SerializeField] private ControlsHub controls;
        [SerializeField] private HapticsPlayer haptics;
        [SerializeField] private HudView hud;
        [SerializeField] private HintView hintView;
        [SerializeField] private HudStaticView hudStatic;
        [SerializeField] private LoadoutPanelView loadoutPanel;
        [SerializeField] private ResultPanelView resultPanel;
        [SerializeField] private Button cameraButton;
        [SerializeField] private SettingsPanelView settingsPanel;
        [SerializeField] private HudLayoutMirror layoutMirror;
        [SerializeField] private LockButtonView lockButton;
        [SerializeField] private MinimapView minimap;
        [SerializeField] private GaragePanelView garagePanel;

        private readonly GameStateMachine machine = new GameStateMachine();
        private GameStates states;

        private void Start()
        {
            MautKaKuva.Quality.GraphicsQuality.Apply();
            IProgressStore progress = new PlayerPrefsProgressStore();
            ControlPreferences preferences = ControlPreferences.Load();
            haptics.SetPreferences(preferences);
            settingsPanel.Bind(preferences);
            layoutMirror.Bind(preferences);
            loadoutPanel.SettingsClicked += settingsPanel.Show;
            loadoutPanel.MenuClicked += OpenMenu;
            PlayerPrefsCarLookStore lookStore = new PlayerPrefsCarLookStore();
            garagePanel.Bind(lookStore);
            presenter.LookStore = lookStore;
            loadoutPanel.GarageClicked += garagePanel.Show;
            GameSession session = new GameSession(database, progress, presenter, cameraRig, controls, preferences, haptics, hud, hintView, hudStatic, loadoutPanel, resultPanel);
            MautKaKuva.Vehicles.PlayerPrefsVehicleInventory inventory = new MautKaKuva.Vehicles.PlayerPrefsVehicleInventory();
            session.Inventory = inventory;
            presenter.VehicleCatalog = database.Vehicles;
            session.LockButton = lockButton;
            session.Minimap = minimap;
            session.SelectedLevel = progress.HighestUnlockedLevel;
            states = new GameStates(session, machine);
            cameraButton.onClick.AddListener(cameraRig.CycleProfile);
            cameraButton.gameObject.SetActive(!cameraRig.IsLocked);
            machine.Change(states.Loadout);
        }

        private void OpenMenu()
        {
            SceneLoader.Load(SceneNames.Menu);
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
