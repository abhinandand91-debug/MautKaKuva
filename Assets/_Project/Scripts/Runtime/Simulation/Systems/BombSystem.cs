namespace MautKaKuva.Simulation
{
    public sealed class BombSystem : ISimulationSystem
    {
        public void Tick(MatchContext context, float deltaTime)
        {
            for (int i = 0; i < context.Bombs.Count; i++)
            {
                TickBomb(context, context.Bombs[i], deltaTime);
            }
        }

        private void TickBomb(MatchContext context, BombState bomb, float deltaTime)
        {
            if (!bomb.IsAlive)
            {
                return;
            }

            bomb.ArmTimer.Tick(deltaTime);

            if (bomb.IsArmed && TryExplode(context, bomb))
            {
                bomb.IsAlive = false;
                context.Events.RaiseBombRemoved(bomb);
            }
        }

        private bool TryExplode(MatchContext context, BombState bomb)
        {
            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState car = context.Cars[i];

                if (!IsTriggeredBy(context, bomb, car))
                {
                    continue;
                }

                context.Damage.Apply(car, bomb.Damage, bomb.OwnerId);
                return true;
            }

            return false;
        }

        private bool IsTriggeredBy(MatchContext context, BombState bomb, CarState car)
        {
            if (!car.IsAlive || car.Phase != CarPhase.Normal || !context.AreHostile(bomb.OwnerTeam, car.Team))
            {
                return false;
            }

            return (car.Position - bomb.Position).sqrMagnitude < bomb.Radius * bomb.Radius;
        }
    }
}
