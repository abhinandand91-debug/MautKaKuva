namespace MautKaKuva.Simulation
{
    public sealed class CleanupSystem : ISimulationSystem
    {
        public void Tick(MatchContext context, float deltaTime)
        {
            context.Cars.RemoveAll(IsCarDead);
            context.Projectiles.RemoveAll(IsProjectileDead);
            context.Bombs.RemoveAll(IsBombDead);
        }

        private bool IsCarDead(CarState car)
        {
            return !car.IsAlive;
        }

        private bool IsBombDead(BombState bomb)
        {
            return !bomb.IsAlive;
        }

        private bool IsProjectileDead(ProjectileState projectile)
        {
            return !projectile.IsAlive;
        }
    }
}
