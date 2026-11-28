using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class PadSystem : ISimulationSystem
    {
        private readonly PadKillResolver resolver = new PadKillResolver();

        public void Tick(MatchContext context, float deltaTime)
        {
            for (int i = 0; i < context.Pads.Count; i++)
            {
                TickPad(context, context.Pads[i], deltaTime);
            }
        }

        private void TickPad(MatchContext context, PadState pad, float deltaTime)
        {
            if (pad.HasVictim)
            {
                TickKill(context, pad, deltaTime);
                return;
            }

            CatchFrozenCar(context, pad);
        }

        private void CatchFrozenCar(MatchContext context, PadState pad)
        {
            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState car = context.Cars[i];

                if (IsCatchable(car, pad))
                {
                    StartKill(context, pad, car);
                    return;
                }
            }
        }

        private bool IsCatchable(CarState car, PadState pad)
        {
            return car.IsAlive && car.Phase == CarPhase.Frozen && pad.Contains(car.Position);
        }

        private void StartKill(MatchContext context, PadState pad, CarState car)
        {
            car.Phase = CarPhase.Doomed;
            car.Speed = 0f;
            pad.VictimId = car.Id;
            pad.KillTimer.Start(KillDelay(context, pad));
            context.Events.RaisePadKillStarted(pad, car);
        }

        private float KillDelay(MatchContext context, PadState pad)
        {
            if (pad.Hazard != null)
            {
                return pad.Hazard.KillDelay;
            }

            return context.Config.PadKillDelay;
        }

        private void TickKill(MatchContext context, PadState pad, float deltaTime)
        {
            CarState victim = context.FindCar(pad.VictimId);

            if (victim == null || !victim.IsAlive)
            {
                pad.VictimId = -1;
                return;
            }

            if (pad.KillTimer.Tick(deltaTime))
            {
                pad.VictimId = -1;
                resolver.Resolve(context, victim);
            }
        }
    }
}
