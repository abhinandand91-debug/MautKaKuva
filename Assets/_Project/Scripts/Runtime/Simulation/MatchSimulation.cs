namespace MautKaKuva.Simulation
{
    public sealed class MatchSimulation
    {
        private readonly ISimulationSystem[] systems;

        public MatchContext Context { get; }

        public MatchSimulation(MatchContext context, ISimulationSystem[] systems)
        {
            Context = context;
            this.systems = systems;
        }

        public void Tick(float deltaTime)
        {
            if (Context.Result != MatchResult.Running)
            {
                return;
            }

            for (int i = 0; i < systems.Length; i++)
            {
                systems[i].Tick(Context, deltaTime);
            }
        }
    }
}
