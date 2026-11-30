using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.Controls
{
    public static class TurretAimMath
    {
        public static bool TryGetGoalYaw(TargetLock targetLock, CarState owner, MatchContext context, float maxAngle, out float yaw)
        {
            yaw = 0f;

            if (targetLock == null || owner == null || context == null || !targetLock.Active)
            {
                return false;
            }

            if (!targetLock.TryGetAngle(owner, context, out float angle))
            {
                return false;
            }

            yaw = ClampYaw(angle, maxAngle);
            return true;
        }

        public static float ClampYaw(float yaw, float maxAngle)
        {
            return TurretMath.ClampYaw(yaw, maxAngle);
        }

        public static float StepYaw(float current, float goal, float maxSpeed, float smoothingTime, float deltaTime)
        {
            return TurretMath.StepYaw(current, goal, maxSpeed, smoothingTime, deltaTime);
        }
    }
}
