using UnityEngine;

namespace MautKaKuva.Utils
{
    public static class MathUtil
    {
        public static float Fraction(float value, float max)
        {
            if (max <= 0f)
            {
                return 0f;
            }

            return Mathf.Clamp01(value / max);
        }

        public static Vector3 ToWorld(Vector2 flat)
        {
            return new Vector3(flat.x, 0f, flat.y);
        }

        public static Vector2 ClampToCircle(Vector2 point, float radius)
        {
            float distance = point.magnitude;

            if (distance <= radius)
            {
                return point;
            }

            return point / distance * radius;
        }

        public static float ExpApproach(float current, float target, float sharpness, float deltaTime)
        {
            float blend = 1f - Mathf.Exp(-sharpness * deltaTime);
            return Mathf.Lerp(current, target, blend);
        }
    }
}
