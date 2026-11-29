namespace MautKaKuva.Flow
{
    public sealed class FootballSetupState : IGameState
    {
        private readonly FootballSession session;
        private readonly GameStateMachine machine;
        private readonly FootballStates states;

        public FootballSetupState(FootballSession session, GameStateMachine machine, FootballStates states)
        {
            this.session = session;
            this.machine = machine;
            this.states = states;
        }

        public void Enter()
        {
            session.Hud.SetVisible(false);
            session.ResultPanel.Hide();
            session.SetupPanel.SetVisible(true);
            session.SetupPanel.StartClicked += OnStart;
            session.SetupPanel.MenuClicked += OnMenu;
            session.SetupPanel.SettingsClicked += OnSettings;
        }

        public void Exit()
        {
            session.SetupPanel.StartClicked -= OnStart;
            session.SetupPanel.MenuClicked -= OnMenu;
            session.SetupPanel.SettingsClicked -= OnSettings;
            session.SetupPanel.SetVisible(false);
        }

        public void Tick()
        {
        }

        public void FixedTick()
        {
        }

        private void OnStart()
        {
            machine.Change(states.Playing);
        }

        private void OnMenu()
        {
            SceneLoader.Load(SceneNames.Menu);
        }

        private void OnSettings()
        {
            session.SettingsPanel.Show();
        }
    }
}
