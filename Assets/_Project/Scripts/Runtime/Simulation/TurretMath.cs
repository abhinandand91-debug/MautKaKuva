using UnityEngine;

namespace MautKaKuva.Simulation
{
    public static class TurretMath
    {
        public static float ClampYaw(float yaw, float maxAngle)
        {
            float limit = Mathf.Max(0f, maxAngle);
            return Mathf.Clamp(Mathf.DeltaAngle(0f, yaw), -limit, limit);
        }

        public static float StepYaw(float current, float goal, float maxSpeed, float smoothingTime, float deltaTime)
        {
            if (!(deltaTime > 0f) || float.IsInfinity(deltaTime))
            {
                return current;
            }

            float delta = Mathf.DeltaAngle(current, goal);
            float wanted = smoothingTime > 0f ? delta * (1f - Mathf.Exp(-deltaTime / smoothingTime)) : delta;
            float limit = Mathf.Max(0f, maxSpeed) * deltaTime;
            return current + Mathf.Clamp(wanted, -limit, limit);
        }
    }
}
