using MautKaKuva.Simulation;

namespace MautKaKuva.Flow
{
    public sealed class FootballResultState : IGameState
    {
        private readonly FootballSession session;
        private readonly GameStateMachine machine;
        private readonly FootballStates states;

        public FootballResultState(FootballSession session, GameStateMachine machine, FootballStates states)
        {
            this.session = session;
            this.machine = machine;
            this.states = states;
        }

        public void Enter()
        {
            session.Hud.SetVisible(false);
            FootballState state = session.Match.Context.Football;
            session.ResultPanel.Show(session.Match.Context.Result, state.BlueScore, state.OrangeScore);
            session.ResultPanel.RematchClicked += OnRematch;
            session.ResultPanel.MenuClicked += OnMenu;
        }

        public void Exit()
        {
            session.ResultPanel.RematchClicked -= OnRematch;
            session.ResultPanel.MenuClicked -= OnMenu;
            session.ResultPanel.Hide();
        }

        public void Tick()
        {
        }

        public void FixedTick()
        {
        }

        private void OnRematch()
        {
            machine.Change(states.Playing);
        }

        private void OnMenu()
        {
            SceneLoader.Load(SceneNames.Menu);
        }
    }
}
