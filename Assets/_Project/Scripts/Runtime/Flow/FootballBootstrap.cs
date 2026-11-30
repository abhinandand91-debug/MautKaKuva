using MautKaKuva.Controls;
using MautKaKuva.Data;
using MautKaKuva.Persistence;
using MautKaKuva.Presentation;
using MautKaKuva.UI;
using UnityEngine;

namespace MautKaKuva.Flow
{
    public sealed class FootballBootstrap : MonoBehaviour
    {
        [SerializeField] private GameDatabase database;
        [SerializeField] private MatchPresenter presenter;
        [SerializeField] private FootballPresenter ballPresenter;
        [SerializeField] private CameraRig cameraRig;
        [SerializeField] private ControlsHub controls;
        [SerializeField] private HapticsPlayer haptics;
        [SerializeField] private FootballHudView hud;
        [SerializeField] private FootballSetupPanelView setupPanel;
        [SerializeField] private FootballResultPanelView resultPanel;
        [SerializeField] private SettingsPanelView settingsPanel;
        [SerializeField] private HudLayoutMirror layoutMirror;
        [SerializeField] private UnityEngine.UI.Button cameraButton;
        [SerializeField] private MinimapView minimap;

        private readonly GameStateMachine machine = new GameStateMachine();
        private FootballStates states;

        private void Start()
        {
            Time.timeScale = 1f;
            MautKaKuva.Quality.GraphicsQuality.Apply();
            ControlPreferences controlPreferences = ControlPreferences.Load();
            FootballPreferences preferences = FootballPreferences.Load();
            haptics.SetPreferences(controlPreferences);
            settingsPanel.Bind(controlPreferences);
            layoutMirror.Bind(controlPreferences);
            setupPanel.Bind(preferences);
            FootballSession session = new FootballSession(database, presenter, ballPresenter, cameraRig, controls, controlPreferences, preferences, haptics, hud, setupPanel, resultPanel, settingsPanel);
            session.Minimap = minimap;
            presenter.LookStore = new PlayerPrefsCarLookStore();
            states = new FootballStates(session, machine);
            cameraButton.onClick.AddListener(cameraRig.CycleProfile);
            cameraButton.gameObject.SetActive(!cameraRig.IsLocked);
            machine.Change(states.Setup);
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
