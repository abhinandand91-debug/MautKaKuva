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
        [SerializeField] private HudStaticView hudStatic;
        [SerializeField] private LoadoutPanelView loadoutPanel;
        [SerializeField] private ResultPanelView resultPanel;
        [SerializeField] private Button cameraButton;

        private readonly GameStateMachine machine = new GameStateMachine();
        private GameStates states;

        private void Start()
        {
            IProgressStore progress = new PlayerPrefsProgressStore();
            GameSession session = new GameSession(database, progress, presenter, cameraRig, controls, haptics, hud, hudStatic, loadoutPanel, resultPanel);
            session.SelectedLevel = progress.HighestUnlockedLevel;
            states = new GameStates(session, machine);
            cameraButton.onClick.AddListener(cameraRig.CycleProfile);
            machine.Change(states.Loadout);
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
