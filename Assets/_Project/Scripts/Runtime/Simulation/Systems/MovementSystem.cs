using MautKaKuva.Data;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class MovementSystem : ISimulationSystem
    {
        private const float WallSpeedKept = 0.5f;
        private const float MinTurnFactor = 0.25f;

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
                car.Speed = 0f;
                return;
            }

            UpdateSpeed(car, deltaTime);
            UpdateHeading(car, deltaTime);
            car.Position += AngleUtil.Forward(car.Heading) * car.Speed * deltaTime;
            HandleWall(context, car);
        }

        private void UpdateSpeed(CarState car, float deltaTime)
        {
            float target = TargetSpeed(car);
            car.Speed = Mathf.MoveTowards(car.Speed, target, car.Tuning.Acceleration * deltaTime);
        }

        private float TargetSpeed(CarState car)
        {
            CarTuningData tuning = car.Tuning;
            float throttle = car.Input.Throttle;

            if (throttle >= 0f)
            {
                return throttle * tuning.MaxSpeed * car.SpeedMultiplier();
            }

            return throttle * tuning.MaxSpeed * tuning.ReverseFactor;
        }

        private void UpdateHeading(CarState car, float deltaTime)
        {
            float speedFactor = Mathf.Clamp01(Mathf.Abs(car.Speed) / car.Tuning.MaxSpeed + MinTurnFactor);
            float direction = Mathf.Sign(car.Speed);
            car.Heading += car.Input.Steer * car.Tuning.TurnRate * speedFactor * direction * deltaTime;
        }

        private void HandleWall(MatchContext context, CarState car)
        {
            Vector2 before = car.Position;
            ArenaBounds.KeepInside(context, car);

            if (before != car.Position)
            {
                car.Speed *= WallSpeedKept;
            }
        }
    }
}
