using MautKaKuva.Data;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public static class CarBallPhysics
    {
        private const float MinHitSpeed = 1.5f;

        public static bool Resolve(CarState car, BallState ball, FootballData data, float carRadius, out float impactSpeed)
        {
            impactSpeed = 0f;
            Vector2 delta = ball.Position - car.Position;
            float minimum = carRadius + ball.Radius;

            if (delta.sqrMagnitude >= minimum * minimum)
            {
                return false;
            }

            float distance = delta.magnitude;
            Vector2 normal = distance < 0.0001f ? Vector2.up : delta / distance;
            ball.Position = car.Position + normal * minimum;
            float approach = Vector2.Dot(ball.Velocity - car.Velocity, normal);

            if (approach >= 0f)
            {
                return false;
            }

            impactSpeed = ApplyImpulse(car, ball, data, normal, approach);
            return impactSpeed >= MinHitSpeed;
        }

        private static float ApplyImpulse(CarState car, BallState ball, FootballData data, Vector2 normal, float approach)
        {
            float carMass = car.Tuning.Mass;
            float kick = car.BoostActive ? data.BoostKickBonus : 1f;
            float impulse = -(1f + data.CarRestitution) * approach / (1f / ball.Mass + 1f / carMass) * kick;
            ball.Velocity += normal * impulse / ball.Mass;
            car.Velocity -= normal * impulse / carMass * data.CarRecoil;
            return impulse / ball.Mass;
        }
    }
}
