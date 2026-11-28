using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class MovementSystem : ISimulationSystem
    {
        private const float WallSlideKept = 0.9f;

        public void Tick(MatchContext context, float deltaTime)
        {
            for (int i = 0; i < context.Cars.Count; i++)
            {
                MoveCar(context, context.Cars[i], deltaTime);
            }
        }

        private void MoveCar(MatchContext context, CarState car, float deltaTime)
        {
            car.SavePrevious();

            if (!car.CanMove)
            {
                car.Stop();
                return;
            }

            CarDynamics.Step(car, deltaTime);
            HandleWall(context, car);
        }

        private void HandleWall(MatchContext context, CarState car)
        {
            Vector2 before = car.Position;
            ArenaBounds.KeepInside(context, car);

            if (before == car.Position)
            {
                return;
            }

            BounceOffWall(car, before.normalized);
        }

        private void BounceOffWall(CarState car, Vector2 outward)
        {
            float outwardSpeed = Vector2.Dot(car.Velocity, outward);

            if (outwardSpeed <= 0f)
            {
                return;
            }

            float bounce = car.Tuning.WallBounce;
            car.Velocity -= outward * outwardSpeed * (1f + bounce);
            car.Velocity *= WallSlideKept;
            car.Speed = Vector2.Dot(car.Velocity, AngleUtil.Forward(car.Heading));
        }
    }
}
