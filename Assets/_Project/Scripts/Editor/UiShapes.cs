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

        private static bool InsidePolygon(Vector2 p, Vector2[] points)
        {
            bool inside = false;

            for (int i = 0, j = points.Length - 1; i < points.Length; j = i++)
            {
                bool crosses = (points[i].y > p.y) != (points[j].y > p.y);

                if (crosses && p.x < (points[j].x - points[i].x) * (p.y - points[i].y) / (points[j].y - points[i].y) + points[i].x)
                {
                    inside = !inside;
                }
            }

            return inside;
        }

        private static float DistanceToPolygon(Vector2 p, Vector2[] points)
        {
            float best = float.MaxValue;

            for (int i = 0, j = points.Length - 1; i < points.Length; j = i++)
            {
                Vector2 closest = MautKaKuva.Simulation.HullGeometry.ClosestOnSegment(points[j], points[i], p);
                best = Mathf.Min(best, (p - closest).magnitude);
            }

            return best;
        }

        private static bool Poly(Vector2 p, Vector2[] points, float dilate)
        {
            return InsidePolygon(p, points) || (dilate > 0f && DistanceToPolygon(p, points) < dilate);
        }

        private static readonly Vector2[] BoltPoints = { new Vector2(-12f, 58f), new Vector2(26f, 58f), new Vector2(6f, 14f), new Vector2(34f, 14f), new Vector2(-24f, -60f), new Vector2(-6f, -8f), new Vector2(-34f, -8f) };
        private static readonly Vector2[] ShieldPoints = { new Vector2(-40f, 52f), new Vector2(40f, 52f), new Vector2(40f, 2f), new Vector2(0f, -60f), new Vector2(-40f, 2f) };
        private static readonly Vector2[] BladePoints = { new Vector2(-16f, -34f), new Vector2(16f, -34f), new Vector2(0f, 60f) };
        private static readonly Vector2[] BulletTip = { new Vector2(-17f, 14f), new Vector2(17f, 14f), new Vector2(0f, 58f) };
        private static readonly Vector2[] DashA = { new Vector2(-46f, 52f), new Vector2(-6f, 4f), new Vector2(-46f, -44f), new Vector2(-30f, -44f), new Vector2(10f, 4f), new Vector2(-30f, 52f) };
        private static readonly Vector2[] DashB = { new Vector2(2f, 52f), new Vector2(42f, 4f), new Vector2(2f, -44f), new Vector2(18f, -44f), new Vector2(58f, 4f), new Vector2(18f, 52f) };

        public static bool Bolt(Vector2 p, float dilate) { return Poly(p, BoltPoints, dilate); }

        public static bool ShieldIcon(Vector2 p, float dilate)
        {
            if (Poly(p, ShieldPoints, dilate))
            {
                return true;
            }

            return false;
        }

        public static bool Blade(Vector2 p, float dilate)
        {
            bool guard = Mathf.Abs(p.x) < 34f + dilate && Mathf.Abs(p.y + 40f) < 7f + dilate;
            bool grip = Mathf.Abs(p.x) < 6f + dilate && p.y < -40f + dilate && p.y > -62f - dilate;
            return Poly(p, BladePoints, dilate) || guard || grip;
        }

        public static bool Bullet(Vector2 p, float dilate)
        {
            bool body = Mathf.Abs(p.x) < 17f + dilate && p.y > -50f - dilate && p.y < 14f + dilate;
            bool band = Mathf.Abs(p.x) < 21f + dilate && Mathf.Abs(p.y + 38f) < 6f + dilate;
            return body || band || Poly(p, BulletTip, dilate);
        }

        public static bool Dash(Vector2 p, float dilate) { return Poly(p, DashA, dilate) || Poly(p, DashB, dilate); }

        public static bool Snowflake(Vector2 p, float dilate)
        {
            float width = 6f + dilate;

            for (int i = 0; i < 3; i++)
            {
                float angle = i * 60f * Mathf.Deg2Rad;
                Vector2 axis = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                float along = Vector2.Dot(p, axis);
                float across = Mathf.Abs(p.x * -axis.y + p.y * axis.x);

                if (Mathf.Abs(along) < 56f + dilate && across < width)
                {
                    return true;
                }
            }

            return p.magnitude < 16f + dilate;
        }

        public static bool Flame(Vector2 p, float dilate)
        {
            bool bulb = (p - new Vector2(0f, -14f)).magnitude < 34f + dilate;
            Vector2[] tip = { new Vector2(-28f, -4f), new Vector2(28f, -4f), new Vector2(4f, 60f) };
            return bulb || Poly(p, tip, dilate);
        }

        public static bool Bomb(Vector2 p, float dilate)
        {
            bool body = (p - new Vector2(0f, -10f)).magnitude < 38f + dilate;
            bool fuse = Mathf.Abs(p.x - 16f) < 6f + dilate && p.y > 22f - dilate && p.y < 46f + dilate;
            bool spark = (p - new Vector2(22f, 52f)).magnitude < 9f + dilate;
            return body || fuse || spark;
        }

        public static bool Plus(Vector2 p, float dilate)
        {
            return (Mathf.Abs(p.x) < 12f + dilate && Mathf.Abs(p.y) < 50f + dilate) || (Mathf.Abs(p.y) < 12f + dilate && Mathf.Abs(p.x) < 50f + dilate);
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

        public static bool Arrow(Vector2 point, float dilate)
        {
            bool shaft = Mathf.Abs(point.x) < 10f + dilate && point.y > -58f - dilate && point.y < 8f;
            float headT = Mathf.Clamp01((60f + dilate - point.y) / 52f);
            bool head = point.y >= 8f - dilate && point.y < 60f + dilate && Mathf.Abs(point.x) < headT * (38f + dilate);
            return shaft || head;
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
