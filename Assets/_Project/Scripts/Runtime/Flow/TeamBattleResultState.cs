using MautKaKuva.Simulation;
using MautKaKuva.Vehicles;

namespace MautKaKuva.Flow
{
    public sealed class TeamBattleResultState : IGameState
    {
        private readonly TeamBattleSession session;
        private readonly GameStateMachine machine;
        private readonly TeamBattleStates states;

        public TeamBattleResultState(TeamBattleSession session, GameStateMachine machine, TeamBattleStates states)
        {
            this.session = session;
            this.machine = machine;
            this.states = states;
        }

        public void Enter()
        {
            session.Hud.SetVisible(false);
            session.LockButton.gameObject.SetActive(false);
            MatchResult result = session.Match.Context.Result;
            TeamBattleState state = session.Match.Context.TeamBattle;
            int coins = CoinRewards.TeamBattle(result, state.BlueScore);
            session.Inventory.AddCoins(coins);
            session.ResultPanel.Show(result, state, coins);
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
