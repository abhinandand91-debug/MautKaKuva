using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Ai
{
    public static class AiSteering
    {
        private const float FullLockAngle = 40f;
        private const float TurnAroundAngle = 100f;
        private const float WallMargin = 7f;
        private const float SeparationRadius = 5f;
        private const float MaxLeadSeconds = 0.8f;
        private const float AssumedSpeed = 12f;

        public static AiDrive Drive(AiBrainContext context, Vector2 point, float throttleScale)
        {
            return DriveCar(context.Match, context.Car, point, throttleScale, context.AimOffsetDegrees);
        }

        public static AiDrive DriveCar(MatchContext match, CarState car, Vector2 point, float throttleScale, float aimOffsetDegrees)
        {
            Vector2 direction = DirectionTo(car, point);
            direction = AvoidWall(match, car, direction);
            direction = Separate(match, car, direction);
            direction = Rotate(direction, aimOffsetDegrees);
            return ToDrive(car, direction, throttleScale);
        }

        public static Vector2 LeadPoint(Vector2 from, Vector2 targetPosition, Vector2 targetVelocity)
        {
            float distance = (targetPosition - from).magnitude;
            float seconds = Mathf.Min(distance / AssumedSpeed, MaxLeadSeconds);
            return targetPosition + targetVelocity * seconds;
        }

        public static Vector2 Rotate(Vector2 vector, float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            float cos = Mathf.Cos(radians);
            float sin = Mathf.Sin(radians);
            return new Vector2(vector.x * cos - vector.y * sin, vector.x * sin + vector.y * cos);
        }

        private static Vector2 DirectionTo(CarState car, Vector2 point)
        {
            Vector2 delta = point - car.Position;

            if (delta.sqrMagnitude < 0.0001f)
            {
                return AngleUtil.Forward(car.Heading);
            }

            return delta.normalized;
        }

        private static Vector2 AvoidWall(MatchContext context, CarState car, Vector2 direction)
        {
            float limit = context.Config.ArenaRadius - car.Radius - car.HalfSegment;
            float radius = car.Position.magnitude;
            float start = limit - WallMargin;

            if (radius <= start)
            {
                return direction;
            }

            Vector2 inward = -car.Position / radius;
            float weight = Mathf.Clamp01((radius - start) / WallMargin) * 1.6f;
            return (direction + inward * weight).normalized;
        }

        private static Vector2 Separate(MatchContext context, CarState car, Vector2 direction)
        {
            Vector2 push = Vector2.zero;

            for (int i = 0; i < context.Cars.Count; i++)
            {
                push += PushFrom(car, context.Cars[i]);
            }

            if (push == Vector2.zero)
            {
                return direction;
            }

            return (direction + push).normalized;
        }

        private static Vector2 PushFrom(CarState car, CarState other)
        {
            if (other.Id == car.Id || !other.IsAlive || other.Team != car.Team)
            {
                return Vector2.zero;
            }

            Vector2 away = car.Position - other.Position;
            float distance = away.magnitude;

            if (distance >= SeparationRadius || distance < 0.001f)
            {
                return Vector2.zero;
            }

            return away / distance * (1f - distance / SeparationRadius) * 0.8f;
        }

        private static AiDrive ToDrive(CarState car, Vector2 direction, float throttleScale)
        {
            float angle = AngleUtil.AngleTo(car.Heading, direction);
            AiDrive drive = new AiDrive();
            drive.Steer = Mathf.Clamp(angle / FullLockAngle, -1f, 1f);
            drive.Throttle = ThrottleFor(angle) * throttleScale;
            return drive;
        }

        private static float ThrottleFor(float angle)
        {
            float off = Mathf.Abs(angle);

            if (off > TurnAroundAngle)
            {
                return 0.3f;
            }

            return Mathf.Lerp(1f, 0.45f, off / TurnAroundAngle);
        }
    }
}
