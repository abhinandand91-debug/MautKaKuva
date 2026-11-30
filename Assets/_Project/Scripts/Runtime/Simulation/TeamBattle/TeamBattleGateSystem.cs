namespace MautKaKuva.Simulation
{
    public sealed class TeamBattleGateSystem : ISimulationSystem
    {
        public void Tick(MatchContext context, float deltaTime)
        {
            context.InputGated = !context.TeamBattle.IsPlayable;

            if (!context.InputGated)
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
