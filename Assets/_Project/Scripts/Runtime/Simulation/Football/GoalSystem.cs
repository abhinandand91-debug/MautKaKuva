namespace MautKaKuva.Simulation
{
    public sealed class GoalSystem : ISimulationSystem
    {
        public void Tick(MatchContext context, float deltaTime)
        {
            FootballState state = context.Football;

            if (!state.IsPlayable)
            {
                return;
            }

            int goal = BallPhysics.ScoredGoal(state.Ball, state.Data, context.Config.ArenaRadius);

            if (goal >= 0)
            {
                Score(context, state, goal);
            }
        }

        private void Score(MatchContext context, FootballState state, int goal)
        {
            CarTeam scoring = goal == BallPhysics.NorthGoal ? CarTeam.Player : CarTeam.Enemy;

            if (scoring == CarTeam.Player)
            {
                state.BlueScore++;
            }
            else
            {
                state.OrangeScore++;
            }

            state.LastScorerTeam = scoring;
            state.Phase = FootballPhase.GoalPause;
            state.PhaseTimer.Start(state.Data.GoalPauseSeconds);
            state.EndAfterPause = state.Overtime;
            context.Events.RaiseGoalScored(scoring, state.Ball.LastTouchCarId);
        }
    }
}
