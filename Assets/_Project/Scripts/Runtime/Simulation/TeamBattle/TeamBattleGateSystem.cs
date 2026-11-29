namespace MautKaKuva.Simulation
{
    public sealed class TeamBattleGateSystem : ISimulationSystem
    {
        public void Tick(MatchContext context, float deltaTime)
        {
            if (context.TeamBattle.IsPlayable)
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
