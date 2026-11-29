using MautKaKuva.Simulation;

namespace MautKaKuva.Flow
{
    public sealed class ResultState : IGameState
    {
        private readonly GameSession session;
        private readonly GameStateMachine machine;
        private readonly GameStates states;
        private bool won;

        public ResultState(GameSession session, GameStateMachine machine, GameStates states)
        {
            this.session = session;
            this.machine = machine;
            this.states = states;
        }

        public void Enter()
        {
            session.Hud.SetVisible(false);
            won = session.Match.Context.Result == MatchResult.Won;
            MatchContext context = session.Match.Context;
            ResultStats stats = new ResultStats(won, context.Score.Kills, session.MatchSeconds, context.PlayerLives, context.Config.LivesPerLevel);
            int coins = MautKaKuva.Vehicles.CoinRewards.Campaign(stats);
            session.Inventory.AddCoins(coins);
            session.ResultPanel.Show(stats, coins);
            session.ResultPanel.ContinueClicked += OnContinue;
        }

        public void Exit()
        {
            session.ResultPanel.ContinueClicked -= OnContinue;
            session.ResultPanel.Hide();
        }

        public void Tick()
        {
        }

        public void FixedTick()
        {
        }

        private void OnContinue()
        {
            if (won)
            {
                AdvanceLevel();
            }

            machine.Change(states.Loadout);
        }

        private void AdvanceLevel()
        {
            int next = session.SelectedLevel + 1;
            session.Progress.UnlockLevel(next);
            session.SelectedLevel = next;
        }
    }
}
