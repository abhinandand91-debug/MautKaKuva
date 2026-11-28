using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class FreezeSystem : ISimulationSystem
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

            if (car.Phase == CarPhase.Normal && car.Team == CarTeam.Enemy)
            {
                TryFreeze(context, car);
            }
            else if (car.Phase == CarPhase.Frozen)
            {
                TickFrozen(context, car, deltaTime);
            }
        }

        private void TryFreeze(MatchContext context, CarState car)
        {
            float threshold = car.MaxHealth * context.Config.FreezeThresholdFraction;

            if (car.Health <= threshold)
            {
                context.Freezer.Freeze(car, context.Config.FreezeDuration, true);
            }
        }

        private void TickFrozen(MatchContext context, CarState car, float deltaTime)
        {
            if (car.FreezeTimer.Tick(deltaTime))
            {
                Escape(context, car);
            }
        }

        private void Escape(MatchContext context, CarState car)
        {
            car.Phase = CarPhase.Normal;

            if (car.FreezeHealsOnEscape)
            {
                car.Health = Mathf.Min(car.Health + context.Config.EscapeHeal, car.MaxHealth);
            }

            context.Events.RaiseCarEscaped(car);
        }
    }
}
