namespace MautKaKuva.Simulation
{
    public sealed class CarTimerSystem : ISimulationSystem
    {
        public void Tick(MatchContext context, float deltaTime)
        {
            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState car = context.Cars[i];
                car.ContactCooldown.Tick(deltaTime);
                car.Invulnerable.Tick(deltaTime);
            }
        }
    }
}
