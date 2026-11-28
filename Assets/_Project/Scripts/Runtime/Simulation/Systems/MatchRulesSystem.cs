namespace MautKaKuva.Simulation
{
    public sealed class MatchRulesSystem : ISimulationSystem
    {
        public void Tick(MatchContext context, float deltaTime)
        {
            if (context.Result != MatchResult.Running)
            {
                return;
            }

            if (context.PlayerLives <= 0)
            {
                End(context, MatchResult.Lost);
            }
            else if (HasPlayerWon(context))
            {
                End(context, MatchResult.Won);
            }
        }

        private bool HasPlayerWon(MatchContext context)
        {
            if (context.Score.Kills >= context.Level.KillsRequired)
            {
                return true;
            }

            return context.CountAliveEnemies() == 0;
        }

        private void End(MatchContext context, MatchResult result)
        {
            context.Result = result;
            context.Events.RaiseMatchEnded(result);
        }
    }
}
