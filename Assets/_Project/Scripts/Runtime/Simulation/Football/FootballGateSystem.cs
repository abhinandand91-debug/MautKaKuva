namespace MautKaKuva.Simulation
{
    public sealed class FootballGateSystem : ISimulationSystem
    {
        public void Tick(MatchContext context, float deltaTime)
        {
            if (context.Football.IsPlayable)
            {
                return;
            }

            for (int i = 0; i < context.Cars.Count; i++)
            {
                context.Cars[i].Input = new CarInput();
            }
        }
    }
}
