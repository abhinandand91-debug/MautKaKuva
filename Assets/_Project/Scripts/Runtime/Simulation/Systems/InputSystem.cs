using System.Collections.Generic;

namespace MautKaKuva.Simulation
{
    public sealed class InputSystem : ISimulationSystem
    {
        private readonly Dictionary<int, ICarInputSource> sources = new Dictionary<int, ICarInputSource>();

        public void Register(int carId, ICarInputSource source)
        {
            sources[carId] = source;
        }

        public void Tick(MatchContext context, float deltaTime)
        {
            for (int i = 0; i < context.Cars.Count; i++)
            {
                ReadInput(context, context.Cars[i], deltaTime);
            }
        }

        private void ReadInput(MatchContext context, CarState car, float deltaTime)
        {
            if (!car.IsAlive)
            {
                return;
            }

            if (sources.TryGetValue(car.Id, out ICarInputSource source))
            {
                car.Input = source.Read(car, context, deltaTime);
            }
        }
    }
}
