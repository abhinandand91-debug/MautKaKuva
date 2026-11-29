namespace MautKaKuva.Simulation
{
    public sealed class FootballRulesSystem : ISimulationSystem
    {
        public void Tick(MatchContext context, float deltaTime)
        {
            FootballState state = context.Football;

            if (!state.IsPlayable)
            {
                return;
            }

            if (state.Overtime)
            {
                state.OvertimeElapsed += deltaTime;
                return;
            }

            state.ClockRemaining -= deltaTime;

            if (state.ClockRemaining <= 0f)
            {
                state.ClockRemaining = 0f;
                FinishRegulation(context, state);
            }
        }

        public static void End(MatchContext context, FootballState state)
        {
            state.Phase = FootballPhase.Ended;
            context.Result = ResultFor(state);
            context.Events.RaiseMatchEnded(context.Result);
        }

        private static void FinishRegulation(MatchContext context, FootballState state)
        {
            if (state.BlueScore == state.OrangeScore)
            {
                state.Overtime = true;
                return;
            }

            End(context, state);
        }

        private static MatchResult ResultFor(FootballState state)
        {
            if (state.BlueScore == state.OrangeScore)
            {
                return MatchResult.Draw;
            }

            return state.BlueScore > state.OrangeScore ? MatchResult.Won : MatchResult.Lost;
        }
    }
}
