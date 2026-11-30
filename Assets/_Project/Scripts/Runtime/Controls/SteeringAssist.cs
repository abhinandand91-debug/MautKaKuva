using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Controls
{
    public static class SteeringAssist
    {
        private const float FullLockAngle = 40f;
        private const float TurnAroundAngle = 110f;
        private const float SlideGain = 0.12f;
        private const float MaxSlideCorrection = 0.35f;
        private const float HighSpeedSteerLoss = 0.25f;
        private const float FullThrottlePush = 0.4f;
        private const float EasyTurnAngle = 60f;
        private const float SharpTurnThrottle = 0.7f;
        private const float ReverseAngle = 120f;
        private const float ReverseSpeedLimit = 2f;
        private const float ReverseThrottle = 0.8f;
        private const float DirectionYawDamping = 0.22f;
        private const float SpinThreshold = 1.4f;
        private const float SpinGain = 0.5f;
        private const float MaxSpinCorrection = 0.55f;

        public static Vector2 Tank(Vector2 stick, float lateralSpeed, float speed01, float assist)
        {
            float steer = stick.x * (1f - HighSpeedSteerLoss * speed01 * assist);
            steer += SlideCorrection(lateralSpeed, assist);
            return new Vector2(Mathf.Clamp(steer, -1f, 1f), stick.y);
        }

        public static Vector2 Direction(Vector2 stick, float heading, float cameraYaw, float lateralSpeed, float assist, float yawRate = 0f, float forwardSpeed = 0f)
        {
            float magnitude = Mathf.Clamp01(stick.magnitude);

            if (magnitude < 0.01f)
            {
                return Vector2.zero;
            }

            float desired = cameraYaw + AngleUtil.HeadingOf(stick);
            float delta = Mathf.DeltaAngle(heading, desired);

            if (Mathf.Abs(delta) > ReverseAngle && forwardSpeed < ReverseSpeedLimit)
            {
                return Reverse(stick, heading, desired, magnitude);
            }

            float steer = Mathf.Clamp(delta / FullLockAngle, -1f, 1f) + SlideCorrection(lateralSpeed, assist) - YawDamping(yawRate, delta);
            return new Vector2(Mathf.Clamp(steer, -1f, 1f), PushToThrottle(magnitude) * ThrottleFor(delta));
        }

        private static Vector2 Reverse(Vector2 stick, float heading, float desired, float magnitude)
        {
            float rearDelta = Mathf.DeltaAngle(heading + 180f, desired);
            float steer = -Mathf.Clamp(rearDelta / FullLockAngle, -1f, 1f);
            return new Vector2(steer, -magnitude * ReverseThrottle);
        }

        private static float YawDamping(float yawRate, float delta)
        {
            float closeness = 1f - Mathf.Clamp01(Mathf.Abs(delta) / FullLockAngle);
            return yawRate * DirectionYawDamping * (0.4f + 0.6f * closeness);
        }

        public static float SpinCatch(float yawRate, float steerInput, float assist)
        {
            float excess = Mathf.Abs(yawRate) - SpinThreshold;

            if (excess <= 0f || assist <= 0f)
            {
                return 0f;
            }

            float strength = Mathf.Min(excess * SpinGain * assist, MaxSpinCorrection);
            float free = 1f - Mathf.Clamp01(Mathf.Abs(steerInput));
            return -Mathf.Sign(yawRate) * strength * free;
        }

        public static float SlideCorrection(float lateralSpeed, float assist)
        {
            return Mathf.Clamp(lateralSpeed * SlideGain * assist, -MaxSlideCorrection, MaxSlideCorrection);
        }

        private static float PushToThrottle(float magnitude)
        {
            return Mathf.Clamp01(magnitude / FullThrottlePush);
        }

        private static float ThrottleFor(float delta)
        {
            float off = Mathf.Abs(delta);

            if (off > TurnAroundAngle)
            {
                return 0.3f;
            }

            if (off <= EasyTurnAngle)
            {
                return 1f;
            }

            return Mathf.Lerp(1f, SharpTurnThrottle, (off - EasyTurnAngle) / (TurnAroundAngle - EasyTurnAngle));
        }
    }
}
