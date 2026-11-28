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
            car.Stop();
            car.LastPusherId = -1;
            car.FreezeHealsOnEscape = healsOnEscape;
            car.FreezeTimer.Start(seconds);
            car.FreezeLength = seconds;
            context.Events.RaiseCarFrozen(car);
        }
    }
}
