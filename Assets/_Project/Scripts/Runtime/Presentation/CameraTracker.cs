using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class CameraTracker
    {
        private const float MaxSpeed = 45f;
        private const float VelocityBlend = 9f;
        private const float YawRateBlend = 8f;

        public Vector3 Position { get; private set; }
        public float Yaw { get; private set; }
        public Vector3 Velocity { get; private set; }
        public float YawRate { get; private set; }

        public void Snap(Vector3 position, float yaw)
        {
            Position = position;
            Yaw = yaw;
            Velocity = Vector3.zero;
            YawRate = 0f;
        }

        public void Step(Vector3 position, float yaw, float deltaTime, float positionSharpness, float yawSharpness, float teleportDistance)
        {
            if (deltaTime <= 0f)
            {
                return;
            }

            if ((position - Position).sqrMagnitude > teleportDistance * teleportDistance)
            {
                Snap(position, yaw);
                return;
            }

            Vector3 previous = Position;
            float previousYaw = Yaw;
            Position = Vector3.Lerp(Position, position, Blend(positionSharpness, deltaTime));
            Yaw = Mathf.LerpAngle(Yaw, yaw, Blend(yawSharpness, deltaTime));
            Vector3 rawVelocity = Vector3.ClampMagnitude((Position - previous) / deltaTime, MaxSpeed);
            float rawYawRate = Mathf.DeltaAngle(previousYaw, Yaw) / deltaTime;
            Velocity = Vector3.Lerp(Velocity, rawVelocity, Blend(VelocityBlend, deltaTime));
            YawRate = Mathf.Lerp(YawRate, rawYawRate, Blend(YawRateBlend, deltaTime));
        }

        private static float Blend(float sharpness, float deltaTime)
        {
            return 1f - Mathf.Exp(-sharpness * deltaTime);
        }
    }
}
