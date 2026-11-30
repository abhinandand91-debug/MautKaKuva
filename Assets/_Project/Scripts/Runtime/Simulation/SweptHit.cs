using UnityEngine;

namespace MautKaKuva.Simulation
{
    public static class SweptHit
    {
        private const float MovementEpsilon = 0.000001f;

        public static bool TryFirstContact(Vector2 start, Vector2 delta, Vector2 axis, float halfSegment, float radius, out float time)
        {
            Vector2 side = new Vector2(axis.y, -axis.x);
            float u0 = Vector2.Dot(start, axis);
            float v0 = Vector2.Dot(start, side);
            float du = Vector2.Dot(delta, axis);
            float dv = Vector2.Dot(delta, side);
            float best = float.MaxValue;

            if (RectangleEntry(u0, du, halfSegment, v0, dv, radius, out float rectangleTime))
            {
                best = rectangleTime;
            }

            if (CircleEntry(u0 - halfSegment, v0, du, dv, radius, out float frontTime) && frontTime < best)
            {
                best = frontTime;
            }

            if (CircleEntry(u0 + halfSegment, v0, du, dv, radius, out float rearTime) && rearTime < best)
            {
                best = rearTime;
            }

            time = best;
            return best <= 1f;
        }

        private static bool RectangleEntry(float u0, float du, float halfLength, float v0, float dv, float halfWidth, out float time)
        {
            float enter = 0f;
            float exit = 1f;
            time = 0f;

            if (!ClipSlab(u0, du, -halfLength, halfLength, ref enter, ref exit) || !ClipSlab(v0, dv, -halfWidth, halfWidth, ref enter, ref exit))
            {
                return false;
            }

            time = enter;
            return enter <= exit;
        }

        private static bool ClipSlab(float start, float delta, float low, float high, ref float enter, ref float exit)
        {
            if (Mathf.Abs(delta) < MovementEpsilon)
            {
                return start >= low && start <= high;
            }

            float first = (low - start) / delta;
            float second = (high - start) / delta;

            if (first > second)
            {
                float swap = first;
                first = second;
                second = swap;
            }

            enter = Mathf.Max(enter, first);
            exit = Mathf.Min(exit, second);
            return enter <= exit;
        }

        private static bool CircleEntry(float x0, float y0, float dx, float dy, float radius, out float time)
        {
            time = 0f;
            float c = x0 * x0 + y0 * y0 - radius * radius;

            if (c <= 0f)
            {
                return true;
            }

            float a = dx * dx + dy * dy;

            if (a < MovementEpsilon)
            {
                return false;
            }

            float b = 2f * (x0 * dx + y0 * dy);
            float discriminant = b * b - 4f * a * c;

            if (discriminant < 0f)
            {
                return false;
            }

            float root = (-b - Mathf.Sqrt(discriminant)) / (2f * a);

            if (root < 0f || root > 1f)
            {
                return false;
            }

            time = root;
            return true;
        }
    }
}
