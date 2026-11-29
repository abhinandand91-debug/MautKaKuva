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

        private const float StarOuter = 58f;
        private const float StarInner = 24f;

        public static bool Star(Vector2 point, float dilate)
        {
            float angle = Mathf.Atan2(point.x, point.y) * Mathf.Rad2Deg;
            float local = Mathf.Repeat(angle + 36f, 72f) - 36f;
            float radians = local * Mathf.Deg2Rad;
            float edgeAngle = 36f * Mathf.Deg2Rad;
            Vector2 outer = new Vector2(0f, StarOuter);
            Vector2 inner = new Vector2(Mathf.Sin(edgeAngle) * StarInner, Mathf.Cos(edgeAngle) * StarInner);
            Vector2 flat = new Vector2(Mathf.Sin(Mathf.Abs(radians)) * point.magnitude, Mathf.Cos(Mathf.Abs(radians)) * point.magnitude);
            Vector2 edge = inner - outer;
            float cross = edge.x * (flat.y - outer.y) - edge.y * (flat.x - outer.x);
            return cross <= dilate * edge.magnitude;
        }

        public static Color HazardStripe(Vector2 point)
        {
            bool yellow = Mathf.Repeat((point.x + point.y) / 12f, 2f) < 1f;
            return yellow ? new Color(1f, 0.78f, 0.1f) : new Color(0.07f, 0.06f, 0.05f);
        }

        public static bool DeathEmblem(Vector2 point, float dilate)
        {
            float radius = point.magnitude;

            if (Mathf.Abs(radius - 104f) < 9f + dilate)
            {
                return true;
            }

            float angle = Mathf.Atan2(point.y, point.x) / (Mathf.PI * 2f) + 0.5f;
            bool dash = Mathf.Repeat(angle * 16f, 1f) < 0.55f;

            if (dash && Mathf.Abs(radius - 72f) < 6f + dilate)
            {
                return true;
            }

            bool vertical = Mathf.Abs(point.x) < 7f + dilate && Mathf.Abs(point.y) < 40f + dilate;
            bool horizontal = Mathf.Abs(point.y) < 7f + dilate && Mathf.Abs(point.x) < 40f + dilate;
            return vertical || horizontal;
        }

        public static Color BallEmblem(Vector2 point)
        {
            float radius = point.magnitude;

            if (radius > 112f)
            {
                return Color.clear;
            }

            if (radius > 102f)
            {
                return Gray(0.05f);
            }

            return BallPattern(point, radius) ? Gray(0.12f) : new Color(0.96f, 0.96f, 0.96f);
        }

        private static bool BallPattern(Vector2 point, float radius)
        {
            float angle = Mathf.Atan2(point.y, point.x) * Mathf.Rad2Deg;
            float sector = Mathf.Repeat(angle + 90f, 72f) - 36f;
            bool pentagon = radius * Mathf.Cos(sector * Mathf.Deg2Rad) <= 30f * Mathf.Cos(36f * Mathf.Deg2Rad);
            float spokeAngle = Mathf.Repeat(angle + 90f + 36f, 72f) - 36f;
            float across = Mathf.Abs(Mathf.Sin(spokeAngle * Mathf.Deg2Rad) * radius);
            bool spoke = across < 5f && radius > 28f && radius < 78f;
            return pentagon || spoke;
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
