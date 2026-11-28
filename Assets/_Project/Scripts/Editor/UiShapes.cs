using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class UiShapes
    {
        public static float RoundRect(Vector2 point, float half, float radius)
        {
            Vector2 q = new Vector2(Mathf.Abs(point.x), Mathf.Abs(point.y)) - Vector2.one * (half - radius);
            Vector2 outside = new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f));
            return outside.magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - radius;
        }

        public static Color Panel(Vector2 point, float half, float radius, float outline, float topShade, float bottomShade, bool rivets)
        {
            float distance = RoundRect(point, half, radius);

            if (distance > 0f)
            {
                return Color.clear;
            }

            float depth = -distance;

            if (depth < outline)
            {
                return Gray(0.05f);
            }

            float t = Mathf.Clamp01((point.y + half) / (half * 2f));
            float shade = Mathf.Lerp(bottomShade, topShade, t);
            shade += InnerEdge(depth, outline, t);

            if (rivets)
            {
                shade = RivetShade(point, half, radius, shade);
            }

            return Gray(shade);
        }

        public static bool Heart(Vector2 point, float scale)
        {
            float x = point.x / (50f * scale);
            float y = (point.y + 2f) / (50f * scale);
            float a = x * x + y * y - 1f;
            return a * a * a - x * x * y * y * y <= 0f;
        }

        public static bool Crosshair(Vector2 point, float dilate)
        {
            float distance = point.magnitude;

            if (Mathf.Abs(distance - 30f) < 5f + dilate)
            {
                return true;
            }

            bool vertical = Mathf.Abs(point.x) < 4f + dilate && Mathf.Abs(point.y) > 18f - dilate && Mathf.Abs(point.y) < 56f + dilate;
            bool horizontal = Mathf.Abs(point.y) < 4f + dilate && Mathf.Abs(point.x) > 18f - dilate && Mathf.Abs(point.x) < 56f + dilate;
            return vertical || horizontal;
        }

        public static Color Outlined(bool inside, bool outside)
        {
            if (inside)
            {
                return Color.white;
            }

            return outside ? Gray(0.05f) : Color.clear;
        }

        private static float InnerEdge(float depth, float outline, float t)
        {
            if (depth < outline + 2f)
            {
                return 0.16f * t;
            }

            if (depth < outline + 5f && t < 0.5f)
            {
                return -0.08f;
            }

            return 0f;
        }

        private static float RivetShade(Vector2 point, float half, float radius, float shade)
        {
            float offset = half - radius * 0.85f;
            float x = Mathf.Abs(point.x) - offset;
            float y = Mathf.Abs(point.y) - offset;
            float distance = Mathf.Sqrt(x * x + y * y);

            if (distance < 3f)
            {
                return 0.3f;
            }

            return distance < 4.4f ? 1f : shade;
        }

        private static Color Gray(float value)
        {
            return new Color(value, value, value, 1f);
        }
    }
}
