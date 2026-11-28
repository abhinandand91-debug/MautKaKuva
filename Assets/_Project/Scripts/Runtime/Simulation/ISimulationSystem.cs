namespace MautKaKuva.Simulation
{
    public interface ISimulationSystem
    {
        void Tick(MatchContext context, float deltaTime);
    }
}
