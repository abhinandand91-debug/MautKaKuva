namespace MautKaKuva.Simulation
{
    public sealed class BallSystem : ISimulationSystem
    {
        public void Tick(MatchContext context, float deltaTime)
        {
            FootballState state = context.Football;
            BallPhysics.Step(state.Ball, state.Data, context.Config.ArenaRadius, deltaTime);
        }
    }
}
