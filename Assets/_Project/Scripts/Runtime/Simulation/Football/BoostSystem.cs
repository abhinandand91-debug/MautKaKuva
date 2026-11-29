using MautKaKuva.Data;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class BoostSystem : ISimulationSystem
    {
        public void Tick(MatchContext context, float deltaTime)
        {
            FootballData data = context.Football.Data;

            for (int i = 0; i < context.Cars.Count; i++)
            {
                TickCar(context.Cars[i], data, deltaTime);
            }

            TickPads(context, data, deltaTime);
        }

        private void TickCar(CarState car, FootballData data, float deltaTime)
        {
            car.DashCooldown.Tick(deltaTime);

            if (!car.CanMove)
            {
                car.BoostActive = false;
                return;
            }

            UpdateBoost(car, data, deltaTime);
            TryDash(car, data);
        }

        private void UpdateBoost(CarState car, FootballData data, float deltaTime)
        {
            car.BoostActive = car.Input.Slot0 && car.Boost > 0f;

            if (!car.BoostActive)
            {
                return;
            }

            car.Boost = Mathf.Max(0f, car.Boost - data.BoostUsePerSecond * deltaTime);
            car.BoostSpeedFactor = data.BoostSpeedFactor;
            car.BoostAccelFactor = data.BoostAccelFactor;
        }

        private void TryDash(CarState car, FootballData data)
        {
            bool pressed = car.Input.Slot1 && !car.DashWasHeld;
            car.DashWasHeld = car.Input.Slot1;

            if (!pressed || car.DashCooldown.IsRunning || car.Boost < data.DashCost)
            {
                return;
            }

            car.Boost -= data.DashCost;
            car.Velocity += AngleUtil.Forward(car.Heading) * data.DashSpeed;
            car.DashCooldown.Start(data.DashCooldown);
        }

        private void TickPads(MatchContext context, FootballData data, float deltaTime)
        {
            for (int i = 0; i < context.Football.Pads.Count; i++)
            {
                BoostPadState pad = context.Football.Pads[i];
                pad.Respawn.Tick(deltaTime);

                if (pad.IsAvailable)
                {
                    TryPickup(context, data, pad);
                }
            }
        }

        private void TryPickup(MatchContext context, FootballData data, BoostPadState pad)
        {
            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState car = context.Cars[i];

                if (!car.CanMove || car.Boost >= data.BoostMax || !pad.Contains(car.Position))
                {
                    continue;
                }

                car.Boost = Mathf.Min(data.BoostMax, car.Boost + pad.Amount);
                pad.Respawn.Start(pad.RespawnSeconds);
                context.Events.RaiseBoostPadTaken(pad, car);
                return;
            }
        }
    }
}
