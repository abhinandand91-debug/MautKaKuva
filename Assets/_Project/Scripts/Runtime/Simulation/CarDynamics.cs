using MautKaKuva.Data;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public static class CarDynamics
    {
        private const float SteerRiseRate = 9f;
        private const float SteerReturnRate = 15f;
        private const float GripToAccel = 3f;
        private const float StiffnessPerGrip = 6f;
        private const float MaxSlipAngle = 0.8f;
        private const float LowSpeedKinematic = 0.5f;
        private const float LowSpeedBlendRange = 2.5f;
        private const float LowSpeedSlideDamping = 8f;
        private const float YawDamping = 0.6f;
        private const float AccelReference = 12f;
        private const float AccelSmoothing = 0.25f;
        private const float DriftMinSpeed = 4f;
        private const float DriftMinSteer = 0.3f;
        private const float DriftMinBrake = 0.3f;
        private const float StopAssistSpeed = 3f;
        private const float StopAssistFactor = 2.2f;
        private const float TipMinSpeed = 4f;
        private const float TipLoadLimit = 0.2f;
        private const float TipRecoverRate = 2f;
        private const float TipSlowdown = 10f;
        private const float TipVelocityKept = 0.5f;
        private const float TipYawKept = 0.25f;

        public static void Step(CarState car, float deltaTime)
        {
            bool tipped = car.IsTipped;
            float throttle = tipped ? 0f : car.EffectiveThrottle();
            float steerInput = tipped ? 0f : car.Input.Steer;
            car.TipTimer.Tick(deltaTime);
            SlewSteer(car, steerInput, deltaTime);
            Vector2 forward = AngleUtil.Forward(car.Heading);
            Vector2 right = Right(forward);
            float forwardSpeed = Vector2.Dot(car.Velocity, forward);
            float lateralSpeed = Vector2.Dot(car.Velocity, right);
            bool drifting = !tipped && IsDrifting(car, forwardSpeed);
            float driven = DriveForward(car, forwardSpeed, throttle, tipped, deltaTime);
            TrackAcceleration(car, driven - forwardSpeed, deltaTime);
            Vector2 tyre = TyreAcceleration(car, forwardSpeed, lateralSpeed, drifting, out float yawAcceleration);
            car.Velocity += forward * (driven - forwardSpeed + tyre.y * deltaTime) + right * tyre.x * deltaTime;
            car.YawRate += yawAcceleration * deltaTime;
            ApplyLowSpeedHandling(car, driven, deltaTime);
            car.YawRate *= Mathf.Exp(-YawDamping * deltaTime);
            car.Heading += car.YawRate * Mathf.Rad2Deg * deltaTime;
            CheckTip(car, driven, deltaTime);
            car.Position += car.Velocity * deltaTime;
            car.Speed = Vector2.Dot(car.Velocity, AngleUtil.Forward(car.Heading));
        }

        public static bool IsDrifting(CarState car, float forwardSpeed)
        {
            bool braking = car.Input.Throttle < -DriftMinBrake;
            bool turning = Mathf.Abs(car.Input.Steer) > DriftMinSteer;
            return braking && turning && forwardSpeed > DriftMinSpeed;
        }

        public static float LateralSpeed(CarState car)
        {
            Vector2 forward = AngleUtil.Forward(car.Heading);
            return Vector2.Dot(car.Velocity, Right(forward));
        }

        public static float TargetSpeed(CarState car)
        {
            return TargetSpeed(car, car.EffectiveThrottle());
        }

        public static float SteerAngleFraction(float speed01)
        {
            return Mathf.Lerp(1f, 0.45f, Mathf.Clamp01(speed01));
        }

        public static float SteeringAngleDegrees(CarState car, float forwardSpeed)
        {
            CarTuningData tuning = car.Tuning;
            float speed01 = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / tuning.MaxSpeed);
            float fraction = Mathf.Lerp(1f, tuning.HighSpeedSteerFraction, speed01);
            return car.AppliedSteer * tuning.MaxSteerAngle * fraction;
        }

        private static float TargetSpeed(CarState car, float throttle)
        {
            CarTuningData tuning = car.Tuning;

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

        private static void SlewSteer(CarState car, float target, float deltaTime)
        {
            bool returning = Mathf.Abs(target) < Mathf.Abs(car.AppliedSteer) || Mathf.Sign(target) != Mathf.Sign(car.AppliedSteer);
            float rate = returning ? SteerReturnRate : SteerRiseRate;
            car.AppliedSteer = Mathf.MoveTowards(car.AppliedSteer, target, rate * deltaTime);
        }

        private static float DriveForward(CarState car, float forwardSpeed, float throttle, bool tipped, float deltaTime)
        {
            if (tipped)
            {
                return Mathf.MoveTowards(forwardSpeed, 0f, TipSlowdown * deltaTime);
            }

            float rate = DriveRate(car, forwardSpeed, throttle);
            return Mathf.MoveTowards(forwardSpeed, TargetSpeed(car, throttle), rate * deltaTime);
        }

        private static float DriveRate(CarState car, float forwardSpeed, float throttle)
        {
            CarTuningData tuning = car.Tuning;

            if (Mathf.Abs(throttle) < 0.05f)
            {
                bool slow = Mathf.Abs(forwardSpeed) < StopAssistSpeed;
                return tuning.CoastDeceleration * (slow ? StopAssistFactor : 1f);
            }

            bool opposing = Mathf.Sign(throttle) != Mathf.Sign(forwardSpeed) && Mathf.Abs(forwardSpeed) > 0.5f;

            if (opposing)
            {
                return tuning.BrakeDeceleration > 0f ? tuning.BrakeDeceleration : tuning.Acceleration * tuning.BrakeFactor;
            }

            float speed01 = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / tuning.MaxSpeed);
            float power = 1f - tuning.PowerFalloff * speed01;
            return tuning.Acceleration * power * car.AccelerationFactor();
        }

        private static void TrackAcceleration(CarState car, float speedChange, float deltaTime)
        {
            float acceleration = speedChange / deltaTime;
            car.LongitudinalAccel = Mathf.Lerp(car.LongitudinalAccel, acceleration, AccelSmoothing);
        }

        private static Vector2 TyreAcceleration(CarState car, float forwardSpeed, float lateralSpeed, bool drifting, out float yawAcceleration)
        {
            CarTuningData tuning = car.Tuning;
            float speed = Mathf.Max(Mathf.Abs(forwardSpeed), 0.01f);
            float direction = forwardSpeed >= 0f ? 1f : -1f;
            float steerAngle = SteeringAngleDegrees(car, forwardSpeed) * Mathf.Deg2Rad;
            float frontDistance = tuning.WheelBase * (1f - tuning.FrontWeightBias);
            float rearDistance = tuning.WheelBase * tuning.FrontWeightBias;
            float frontSlip = Mathf.Atan2(lateralSpeed + frontDistance * car.YawRate, speed) - steerAngle * direction;
            float rearSlip = Mathf.Atan2(lateralSpeed - rearDistance * car.YawRate, speed);
            float transfer = tuning.WeightTransfer * Mathf.Clamp(car.LongitudinalAccel / AccelReference, -1f, 1f);
            float frontLimit = tuning.Grip * GripToAccel * tuning.FrontGripFactor * (1f - transfer);
            float rearLimit = tuning.Grip * GripToAccel * tuning.RearGripFactor * (1f + transfer);
            rearLimit *= drifting ? tuning.HandbrakeRearGrip : 1f;
            float frontForce = TyreForce(frontSlip, tuning.Grip * StiffnessPerGrip * tuning.FrontGripFactor, frontLimit);
            float rearForce = TyreForce(rearSlip, tuning.Grip * StiffnessPerGrip * tuning.RearGripFactor, rearLimit);
            float cosine = Mathf.Cos(steerAngle);
            float sine = Mathf.Sin(steerAngle);
            yawAcceleration = (frontDistance * frontForce * cosine - rearDistance * rearForce) / tuning.YawInertia;
            return new Vector2(frontForce * cosine + rearForce, -frontForce * sine * direction);
        }

        private static float TyreForce(float slipAngle, float stiffness, float limit)
        {
            float clamped = Mathf.Clamp(slipAngle, -MaxSlipAngle, MaxSlipAngle);
            return Mathf.Clamp(-stiffness * clamped, -limit, limit);
        }

        private static void ApplyLowSpeedHandling(CarState car, float forwardSpeed, float deltaTime)
        {
            float blend = Mathf.Clamp01((Mathf.Abs(forwardSpeed) - LowSpeedKinematic) / LowSpeedBlendRange);

            if (blend >= 1f)
            {
                return;
            }

            float steerAngle = SteeringAngleDegrees(car, forwardSpeed) * Mathf.Deg2Rad;
            float kinematicYaw = forwardSpeed / car.Tuning.WheelBase * Mathf.Tan(steerAngle);
            car.YawRate = Mathf.Lerp(kinematicYaw, car.YawRate, blend);
            Vector2 forward = AngleUtil.Forward(car.Heading);
            Vector2 right = Right(forward);
            float lateral = Vector2.Dot(car.Velocity, right) * Mathf.Exp(-LowSpeedSlideDamping * (1f - blend) * deltaTime);
            car.Velocity = forward * Vector2.Dot(car.Velocity, forward) + right * lateral;
        }

        private static void CheckTip(CarState car, float forwardSpeed, float deltaTime)
        {
            float limit = car.Tuning.TipLateralAccel;

            if (limit <= 0f || car.IsTipped)
            {
                return;
            }

            float lateralAccel = Mathf.Abs(forwardSpeed * car.YawRate);
            bool overLimit = lateralAccel > limit && Mathf.Abs(forwardSpeed) > TipMinSpeed;
            car.TipLoad = overLimit ? car.TipLoad + deltaTime : Mathf.Max(0f, car.TipLoad - TipRecoverRate * deltaTime);

            if (car.TipLoad < TipLoadLimit)
            {
                return;
            }

            car.TipLoad = 0f;
            car.TipTimer.Start(car.Tuning.TipRecoverSeconds);
            car.Velocity *= TipVelocityKept;
            car.YawRate *= TipYawKept;
        }
    }
}
