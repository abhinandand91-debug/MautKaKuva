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
        private const float SpinThreshold = 1.4f;
        private const float SpinGain = 0.5f;
        private const float MaxSpinCorrection = 0.55f;

        public static Vector2 Tank(Vector2 stick, float lateralSpeed, float speed01, float assist)
        {
            float steer = stick.x * (1f - HighSpeedSteerLoss * speed01 * assist);
            steer += SlideCorrection(lateralSpeed, assist);
            return new Vector2(Mathf.Clamp(steer, -1f, 1f), stick.y);
        }

        public static Vector2 Direction(Vector2 stick, float heading, float cameraYaw, float lateralSpeed, float assist)
        {
            float magnitude = Mathf.Clamp01(stick.magnitude);

            if (magnitude < 0.01f)
            {
                return Vector2.zero;
            }

            float desired = cameraYaw + AngleUtil.HeadingOf(stick);
            float delta = Mathf.DeltaAngle(heading, desired);
            float steer = Mathf.Clamp(delta / FullLockAngle, -1f, 1f) + SlideCorrection(lateralSpeed, assist);
            return new Vector2(Mathf.Clamp(steer, -1f, 1f), magnitude * ThrottleFor(delta));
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

        private static float ThrottleFor(float delta)
        {
            float off = Mathf.Abs(delta);

            if (off > TurnAroundAngle)
            {
                return 0.3f;
            }

            return Mathf.Lerp(1f, 0.5f, off / TurnAroundAngle);
        }
    }
}
