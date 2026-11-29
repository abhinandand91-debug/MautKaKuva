using MautKaKuva.Data;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public static class CarDynamics
    {
        private const float MinTurnFactor = 0.25f;

        public static void Step(CarState car, float deltaTime)
        {
            Vector2 forward = AngleUtil.Forward(car.Heading);
            float forwardSpeed = Vector2.Dot(car.Velocity, forward);
            float driven = DriveForward(car, forwardSpeed, deltaTime);
            car.Velocity += forward * (driven - forwardSpeed);
            car.Heading += TurnAmount(car, driven, deltaTime);
            ApplyGrip(car, deltaTime);
            car.Position += car.Velocity * deltaTime;
        }

        public static float LateralSpeed(CarState car)
        {
            Vector2 forward = AngleUtil.Forward(car.Heading);
            return Vector2.Dot(car.Velocity, Right(forward));
        }

        public static float TargetSpeed(CarState car)
        {
            CarTuningData tuning = car.Tuning;
            float throttle = car.EffectiveThrottle();

            if (throttle >= 0f)
            {
                return throttle * tuning.MaxSpeed * car.SpeedMultiplier();
            }

            return throttle * tuning.MaxSpeed * tuning.ReverseFactor;
        }

        private static Vector2 Right(Vector2 forward)
        {
            return new Vector2(forward.y, -forward.x);
        }

        private static float DriveForward(CarState car, float forwardSpeed, float deltaTime)
        {
            float rate = DriveRate(car, forwardSpeed);
            return Mathf.MoveTowards(forwardSpeed, TargetSpeed(car), rate * deltaTime);
        }

        private static float DriveRate(CarState car, float forwardSpeed)
        {
            CarTuningData tuning = car.Tuning;
            float throttle = car.EffectiveThrottle();

            if (Mathf.Abs(throttle) < 0.05f)
            {
                return tuning.CoastDeceleration;
            }

            bool opposing = Mathf.Sign(throttle) != Mathf.Sign(forwardSpeed) && Mathf.Abs(forwardSpeed) > 0.5f;

            if (opposing)
            {
                return tuning.Acceleration * tuning.BrakeFactor;
            }

            return tuning.Acceleration * car.AccelerationFactor();
        }

        private static void ApplyGrip(CarState car, float deltaTime)
        {
            Vector2 forward = AngleUtil.Forward(car.Heading);
            float forwardSpeed = Vector2.Dot(car.Velocity, forward);
            float lateralSpeed = Vector2.Dot(car.Velocity, Right(forward));
            lateralSpeed *= Mathf.Exp(-car.Tuning.Grip * deltaTime);
            car.Velocity = forward * forwardSpeed + Right(forward) * lateralSpeed;
            car.Speed = forwardSpeed;
        }

        private static float TurnAmount(CarState car, float forwardSpeed, float deltaTime)
        {
            float speedFactor = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / car.Tuning.MaxSpeed + MinTurnFactor);
            float direction = Mathf.Sign(forwardSpeed);
            return car.Input.Steer * car.Tuning.TurnRate * speedFactor * direction * deltaTime;
        }
    }
}
