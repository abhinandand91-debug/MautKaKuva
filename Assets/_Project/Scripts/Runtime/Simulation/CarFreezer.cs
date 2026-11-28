namespace MautKaKuva.Simulation
{
    public sealed class CarFreezer
    {
        private readonly MatchContext context;

        public CarFreezer(MatchContext context)
        {
            this.context = context;
        }

        public void Freeze(CarState car, float seconds, bool healsOnEscape)
        {
            if (!car.IsAlive || car.Phase != CarPhase.Normal)
            {
                return;
            }

            car.Phase = CarPhase.Frozen;
            car.Speed = 0f;
            car.LastPusherId = -1;
            car.FreezeHealsOnEscape = healsOnEscape;
            car.FreezeTimer.Start(seconds);
            context.Events.RaiseCarFrozen(car);
        }
    }
}
