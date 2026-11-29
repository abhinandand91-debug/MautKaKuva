using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Controls
{
    public static class AimAssist
    {
        private const float ConeDegrees = 18f;
        private const float Range = 28f;
        private const float FullLockAngle = 40f;
        private const float Strength = 0.5f;
        private const float LockFullAngle = 35f;
        private const float LockStrength = 0.7f;
        private const float LockOverrideSteer = 0.6f;

        public static float Apply(CarState car, MatchContext context, float steer)
        {
            float angle = FindAngle(car, context);

            if (float.IsNaN(angle))
            {
                return steer;
            }

            return Mathf.Clamp(steer + Nudge(angle), -1f, 1f);
        }

        public static float LockNudge(float steer, float angle)
        {
            if (Mathf.Abs(steer) > LockOverrideSteer)
            {
                return steer;
            }

            return Mathf.Clamp(steer + Mathf.Clamp(angle / LockFullAngle, -1f, 1f) * LockStrength, -1f, 1f);
        }

        public static float Nudge(float angle)
        {
            return Mathf.Clamp(angle / FullLockAngle, -1f, 1f) * Strength;
        }

        public static float FindAngle(CarState car, MatchContext context)
        {
            float bestDistance = Range;
            float bestAngle = float.NaN;

            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState other = context.Cars[i];

                if (!IsCandidate(car, other, context))
                {
                    continue;
                }

                Vector2 delta = other.Position - car.Position;
                float angle = AngleUtil.AngleTo(car.Heading, delta);

                if (Mathf.Abs(angle) <= ConeDegrees && delta.magnitude < bestDistance)
                {
                    bestDistance = delta.magnitude;
                    bestAngle = angle;
                }
            }

            return bestAngle;
        }

        private static bool IsCandidate(CarState car, CarState other, MatchContext context)
        {
            if (other.Id == car.Id || !other.IsAlive || other.Phase != CarPhase.Normal)
            {
                return false;
            }

            return context.AreHostile(car.Team, other.Team);
        }
    }
}
