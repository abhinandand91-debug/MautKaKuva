namespace MautKaKuva.Simulation
{
    public sealed class TeamBattleRulesSystem : ISimulationSystem
    {
        public void Tick(MatchContext context, float deltaTime)
        {
            if (context.Result != MatchResult.Running)
            {
                return;
            }

            TeamBattleState state = context.TeamBattle;

            switch (state.Phase)
            {
                case TeamBattlePhase.Prep:
                    AdvanceWhenDone(context, state, deltaTime, TeamBattlePhase.Countdown, state.Data.CountdownSeconds);
                    break;
                case TeamBattlePhase.Countdown:
                    AdvanceWhenDone(context, state, deltaTime, TeamBattlePhase.Playing, 0f);
                    break;
                case TeamBattlePhase.Playing:
                    TickPlaying(context, state, deltaTime);
                    break;
                case TeamBattlePhase.Overtime:
                    TickOvertime(context, state, deltaTime);
                    break;
            }
        }

        private void AdvanceWhenDone(MatchContext context, TeamBattleState state, float deltaTime, TeamBattlePhase next, float nextSeconds)
        {
            if (!state.PhaseTimer.Tick(deltaTime))
            {
                return;
            }

            SetPhase(context, state, next);
            state.PhaseTimer.Start(nextSeconds);
        }

        private void TickPlaying(MatchContext context, TeamBattleState state, float deltaTime)
        {
            if (CheckElimination(context, state))
            {
                return;
            }

            state.ClockRemaining -= deltaTime;

            if (state.ClockRemaining > 0f)
            {
                return;
            }

            state.ClockRemaining = 0f;
            SetPhase(context, state, TeamBattlePhase.Overtime);
            state.PhaseTimer.Start(state.Data.OvertimeSeconds);
        }

        private void TickOvertime(MatchContext context, TeamBattleState state, float deltaTime)
        {
            if (CheckElimination(context, state))
            {
                return;
            }

            if (state.PhaseTimer.Tick(deltaTime))
            {
                ResolveByScore(context, state);
            }
        }

        private bool CheckElimination(MatchContext context, TeamBattleState state)
        {
            int blue = Alive(context, CarTeam.Player);
            int red = Alive(context, CarTeam.Enemy);

            if (blue > 0 && red > 0)
            {
                return false;
            }

            if (blue == 0 && red == 0)
            {
                End(context, state, MatchResult.Draw);
            }
            else
            {
                Finish(context, state, blue > 0 ? CarTeam.Player : CarTeam.Enemy);
            }

            return true;
        }

        private void ResolveByScore(MatchContext context, TeamBattleState state)
        {
            int blue = TiebreakKey(context, state, CarTeam.Player);
            int red = TiebreakKey(context, state, CarTeam.Enemy);

            if (state.BlueScore != state.RedScore)
            {
                Finish(context, state, state.BlueScore > state.RedScore ? CarTeam.Player : CarTeam.Enemy);
            }
            else if (blue != red)
            {
                Finish(context, state, blue > red ? CarTeam.Player : CarTeam.Enemy);
            }
            else
            {
                End(context, state, MatchResult.Draw);
            }
        }

        private int TiebreakKey(MatchContext context, TeamBattleState state, CarTeam team)
        {
            int survivors = Alive(context, team);
            int eliminations = state.EliminationsOf(team);
            int health = (int)TotalHealth(context, team);
            return survivors * 1000000 + eliminations * 10000 + health;
        }

        private void Finish(MatchContext context, TeamBattleState state, CarTeam winner)
        {
            state.HasWinner = true;
            state.Winner = winner;
            AwardEndScores(context, state, winner);
            End(context, state, winner == CarTeam.Player ? MatchResult.Won : MatchResult.Lost);
        }

        private void AwardEndScores(MatchContext context, TeamBattleState state, CarTeam winner)
        {
            for (int i = 0; i < context.Cars.Count; i++)
            {
                if (context.Cars[i].IsAlive)
                {
                    state.AddScore(context.Cars[i].Team, state.Data.SurvivorScore);
                }
            }

            state.AddScore(winner, state.Data.WinScore);
        }

        private void End(MatchContext context, TeamBattleState state, MatchResult result)
        {
            SetPhase(context, state, TeamBattlePhase.Ended);
            context.Result = result;
            context.Events.RaiseMatchEnded(result);
        }

        private void SetPhase(MatchContext context, TeamBattleState state, TeamBattlePhase phase)
        {
            state.Phase = phase;
            context.Events.RaiseTeamBattlePhaseChanged(phase);
        }

        private static int Alive(MatchContext context, CarTeam team)
        {
            int count = 0;

            for (int i = 0; i < context.Cars.Count; i++)
            {
                if (context.Cars[i].IsAlive && context.Cars[i].Team == team)
                {
                    count++;
                }
            }

            return count;
        }

        private static float TotalHealth(MatchContext context, CarTeam team)
        {
            float total = 0f;

            for (int i = 0; i < context.Cars.Count; i++)
            {
                if (context.Cars[i].IsAlive && context.Cars[i].Team == team)
                {
                    total += context.Cars[i].Health;
                }
            }

            return total;
        }
    }
}
