using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public static class HullGeometry
    {
        public static Vector2 FrontPoint(CarState car)
        {
            return car.Position + AngleUtil.Forward(car.Heading) * car.HalfSegment;
        }

        public static Vector2 RearPoint(CarState car)
        {
            return car.Position - AngleUtil.Forward(car.Heading) * car.HalfSegment;
        }

        public static float DistanceToPoint(CarState car, Vector2 point)
        {
            Vector2 closest = ClosestOnSegment(RearPoint(car), FrontPoint(car), point);
            return (point - closest).magnitude;
        }

        public static bool Overlap(CarState first, CarState second, out Vector2 normal, out float depth, out Vector2 contact)
        {
            ClosestPoints(RearPoint(first), FrontPoint(first), RearPoint(second), FrontPoint(second), out Vector2 pointFirst, out Vector2 pointSecond);
            Vector2 delta = pointSecond - pointFirst;
            float distance = delta.magnitude;
            float reach = first.Radius + second.Radius;
            depth = reach - distance;
            normal = distance > 0.0001f ? delta / distance : Fallback(first, second);
            contact = pointFirst + normal * (first.Radius - depth * 0.5f);
            return depth > 0f;
        }

        public static float FarthestFromOrigin(CarState car)
        {
            float front = FrontPoint(car).magnitude;
            float rear = RearPoint(car).magnitude;
            return Mathf.Max(front, rear) + car.Radius;
        }

        public static Vector2 ClosestOnSegment(Vector2 a, Vector2 b, Vector2 point)
        {
            Vector2 ab = b - a;
            float lengthSquared = ab.sqrMagnitude;

            if (lengthSquared < 0.000001f)
            {
                return a;
            }

            float t = Mathf.Clamp01(Vector2.Dot(point - a, ab) / lengthSquared);
            return a + ab * t;
        }

        public static void ClosestPoints(Vector2 a1, Vector2 a2, Vector2 b1, Vector2 b2, out Vector2 onA, out Vector2 onB)
        {
            Vector2 d1 = a2 - a1;
            Vector2 d2 = b2 - b1;
            Vector2 r = a1 - b1;
            float a = Vector2.Dot(d1, d1);
            float e = Vector2.Dot(d2, d2);
            float f = Vector2.Dot(d2, r);
            float s;
            float t;

            if (a <= 0.000001f && e <= 0.000001f)
            {
                s = 0f;
                t = 0f;
            }
            else if (a <= 0.000001f)
            {
                s = 0f;
                t = Mathf.Clamp01(f / e);
            }
            else
            {
                float c = Vector2.Dot(d1, r);

                if (e <= 0.000001f)
                {
                    t = 0f;
                    s = Mathf.Clamp01(-c / a);
                }
                else
                {
                    float b = Vector2.Dot(d1, d2);
                    float denominator = a * e - b * b;
                    s = denominator > 0.000001f ? Mathf.Clamp01((b * f - c * e) / denominator) : 0f;
                    t = (b * s + f) / e;

                    if (t < 0f)
                    {
                        t = 0f;
                        s = Mathf.Clamp01(-c / a);
                    }
                    else if (t > 1f)
                    {
                        t = 1f;
                        s = Mathf.Clamp01((b - c) / a);
                    }
                }
            }

            onA = a1 + d1 * s;
            onB = b1 + d2 * t;
        }

        private static Vector2 Fallback(CarState first, CarState second)
        {
            Vector2 delta = second.Position - first.Position;
            return delta.sqrMagnitude > 0.0001f ? delta.normalized : Vector2.up;
        }
    }
}
