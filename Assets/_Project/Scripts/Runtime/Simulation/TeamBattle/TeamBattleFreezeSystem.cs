namespace MautKaKuva.Simulation
{
    public sealed class TeamBattleFreezeSystem : ISimulationSystem
    {
        public void Tick(MatchContext context, float deltaTime)
        {
            for (int i = 0; i < context.Cars.Count; i++)
            {
                TickCar(context, context.Cars[i], deltaTime);
            }
        }

        private void TickCar(MatchContext context, CarState car, float deltaTime)
        {
            if (!car.IsAlive)
            {
                return;
            }

            if (car.Phase == CarPhase.Normal)
            {
                TryFreeze(context, car);
            }
            else if (car.Phase == CarPhase.Frozen && car.FreezeTimer.Tick(deltaTime))
            {
                Recover(context, car);
            }
        }

        private void TryFreeze(MatchContext context, CarState car)
        {
            Data.TeamBattleData data = context.TeamBattle.Data;

            if (car.Health <= car.MaxHealth * data.FreezeThresholdFraction)
            {
                context.Freezer.Freeze(car, data.FreezeSeconds, false);
            }
        }

        private void Recover(MatchContext context, CarState car)
        {
            Data.TeamBattleData data = context.TeamBattle.Data;
            car.Phase = CarPhase.Normal;
            car.Health = data.RecoveryHealth;
            car.Invulnerable.Start(data.RecoveryProtectionSeconds);
            car.LastAttackerId = -1;
            context.Events.RaiseCarRecovered(car);
        }
    }
}
