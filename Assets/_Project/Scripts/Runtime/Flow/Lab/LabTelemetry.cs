using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.Flow.Lab
{
    public sealed class LabTelemetry
    {
        private const float StartThreshold = 0.5f;
        private const float Gravity = 9.81f;

        private bool timing;
        private float timer;

        public float Speed { get; private set; }
        public float TopSpeed { get; private set; }
        public float TimeToNinetyPercent { get; private set; } = -1f;
        public float LateralG { get; private set; }
        public float PeakLateralG { get; private set; }
        public float SteerAngle { get; private set; }
        public float Health { get; private set; }
        public float MaxHealth { get; private set; }
        public bool Drifting { get; private set; }
        public bool Tipped { get; private set; }

        public void Reset()
        {
            timing = false;
            timer = 0f;
            TopSpeed = 0f;
            TimeToNinetyPercent = -1f;
            PeakLateralG = 0f;
        }

        public void Update(CarState car, float deltaTime)
        {
            if (car == null)
            {
                return;
            }

            Speed = Mathf.Abs(car.Speed);
            TopSpeed = Mathf.Max(TopSpeed, Speed);
            LateralG = Mathf.Abs(car.Speed * car.YawRate) / Gravity;
            PeakLateralG = Mathf.Max(PeakLateralG, LateralG);
            SteerAngle = CarDynamics.SteeringAngleDegrees(car, car.Speed);
            Health = car.Health;
            MaxHealth = car.MaxHealth;
            Drifting = CarDynamics.IsDrifting(car, car.Speed);
            Tipped = car.IsTipped;
            TrackAcceleration(car, deltaTime);
        }

        private void TrackAcceleration(CarState car, float deltaTime)
        {
            if (!timing && Speed < StartThreshold && car.Input.Throttle > 0.9f)
            {
                timing = true;
                timer = 0f;
                TimeToNinetyPercent = -1f;
            }

            if (!timing)
            {
                return;
            }

            timer += deltaTime;

            if (car.Input.Throttle < 0.5f)
            {
                timing = false;
            }
            else if (Speed >= car.Tuning.MaxSpeed * 0.9f)
            {
                TimeToNinetyPercent = timer;
                timing = false;
            }
        }
    }
}
