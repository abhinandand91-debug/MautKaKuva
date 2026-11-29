using MautKaKuva.Data;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public static class BallPhysics
    {
        public const int NorthGoal = 0;
        public const int SouthGoal = 1;

        private const float BackWallRestitution = 0.3f;
        private const float EdgeTolerance = 0.3f;

        public static void Step(BallState ball, FootballData data, float arenaRadius, float deltaTime)
        {
            ball.PreviousPosition = ball.Position;
            ball.Velocity *= Mathf.Exp(-data.BallDrag * deltaTime);
            ball.Position += ball.Velocity * deltaTime;
            Resolve(ball, data, arenaRadius);
        }

        public static Vector2 Axis(int goalIndex)
        {
            return goalIndex == NorthGoal ? Vector2.up : Vector2.down;
        }

        public static int ScoredGoal(BallState ball, FootballData data, float arenaRadius)
        {
            for (int goal = 0; goal < 2; goal++)
            {
                Vector2 axis = Axis(goal);
                float along = Vector2.Dot(ball.Position, axis);
                float lateral = Mathf.Abs(Vector2.Dot(ball.Position, Perpendicular(axis)));

                if (along >= arenaRadius && lateral <= data.GoalHalfWidth)
                {
                    return goal;
                }
            }

            return -1;
        }

        private static void Resolve(BallState ball, FootballData data, float arenaRadius)
        {
            float limit = arenaRadius - ball.Radius;

            if (ball.Position.magnitude <= limit)
            {
                return;
            }

            int goal = ChannelAt(ball, data, limit);

            if (goal < 0)
            {
                BounceOffWall(ball, data, limit);
                return;
            }

            ResolveChannel(ball, data, arenaRadius, Axis(goal));
        }

        private static int ChannelAt(BallState ball, FootballData data, float limit)
        {
            for (int goal = 0; goal < 2; goal++)
            {
                Vector2 axis = Axis(goal);
                float along = Vector2.Dot(ball.Position, axis);
                float lateral = Mathf.Abs(Vector2.Dot(ball.Position, Perpendicular(axis)));

                if (along > 0f && lateral < data.GoalHalfWidth - ball.Radius * EdgeTolerance)
                {
                    return goal;
                }
            }

            return -1;
        }

        private static void BounceOffWall(BallState ball, FootballData data, float limit)
        {
            Vector2 normal = ball.Position.normalized;
            float outward = Vector2.Dot(ball.Velocity, normal);

            if (outward > 0f)
            {
                ball.Velocity -= normal * outward * (1f + data.WallRestitution);
            }

            ball.Position = normal * limit;
        }

        private static void ResolveChannel(BallState ball, FootballData data, float arenaRadius, Vector2 axis)
        {
            Vector2 side = Perpendicular(axis);
            float along = Vector2.Dot(ball.Position, axis);
            float lateral = Vector2.Dot(ball.Position, side);
            float alongSpeed = Vector2.Dot(ball.Velocity, axis);
            float lateralSpeed = Vector2.Dot(ball.Velocity, side);
            float maxLateral = data.GoalHalfWidth - ball.Radius;
            float maxAlong = arenaRadius + data.GoalDepth - ball.Radius;

            if (Mathf.Abs(lateral) > maxLateral)
            {
                lateral = Mathf.Sign(lateral) * maxLateral;
                lateralSpeed = -lateralSpeed * data.WallRestitution;
            }

            if (along > maxAlong)
            {
                along = maxAlong;
                alongSpeed = -Mathf.Abs(alongSpeed) * BackWallRestitution;
            }

            ball.Position = axis * along + side * lateral;
            ball.Velocity = axis * alongSpeed + side * lateralSpeed;
        }

        private static Vector2 Perpendicular(Vector2 axis)
        {
            return new Vector2(axis.y, -axis.x);
        }
    }
}
