namespace MautKaKuva.Simulation
{
    public sealed class KickoffSystem : ISimulationSystem
    {
        public void Tick(MatchContext context, float deltaTime)
        {
            FootballState state = context.Football;

            if (state.Phase == FootballPhase.Countdown)
            {
                TickCountdown(context, state, deltaTime);
            }
            else if (state.Phase == FootballPhase.GoalPause)
            {
                TickGoalPause(context, state, deltaTime);
            }
        }

        private void TickCountdown(MatchContext context, FootballState state, float deltaTime)
        {
            if (!state.CountdownAnnounced)
            {
                state.CountdownAnnounced = true;
                FootballLayout.ResetCars(context);
                context.Events.RaiseKickoffCountdownStarted();
            }

            if (!state.PhaseTimer.Tick(deltaTime))
            {
                return;
            }

            state.Phase = FootballPhase.Playing;
            context.Events.RaiseKickoffStarted();
        }

        private void TickGoalPause(MatchContext context, FootballState state, float deltaTime)
        {
            if (!state.PhaseTimer.Tick(deltaTime))
            {
                return;
            }

            if (state.EndAfterPause)
            {
                FootballRulesSystem.End(context, state);
                return;
            }

            state.Phase = FootballPhase.Countdown;
            state.CountdownAnnounced = false;
            state.PhaseTimer.Start(state.Data.CountdownSeconds);
        }
    }
}
