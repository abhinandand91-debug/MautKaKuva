using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class CollisionSystem : ISimulationSystem
    {
        private const float FrontDotRequired = 0.5f;
        private const float FrozenMobility = 1f;
        private const float NormalMobility = 0.5f;

        public void Tick(MatchContext context, float deltaTime)
        {
            int count = context.Cars.Count;

            for (int i = 0; i < count; i++)
            {
                for (int j = i + 1; j < count; j++)
                {
                    ResolvePair(context, context.Cars[i], context.Cars[j]);
                }
            }
        }

        private void ResolvePair(MatchContext context, CarState first, CarState second)
        {
            if (!first.IsAlive || !second.IsAlive)
            {
                return;
            }

            Vector2 delta = second.Position - first.Position;
            float minDistance = context.Config.CarRadius * 2f;

            if (delta.sqrMagnitude >= minDistance * minDistance)
            {
                return;
            }

            float distance = delta.magnitude;
            Vector2 normal = SafeNormal(delta, distance);

            TryContactDamage(context, first, second, normal);
            TryContactDamage(context, second, first, -normal);
            TrackPusher(first, second);
            ApplyImpulse(first, second, normal);
            Separate(context, first, second, normal, minDistance - distance);
        }

        private void ApplyImpulse(CarState first, CarState second, Vector2 normal)
        {
            if (first.Phase != CarPhase.Normal || second.Phase != CarPhase.Normal)
            {
                return;
            }

            float approach = Vector2.Dot(second.Velocity - first.Velocity, normal);

            if (approach >= 0f)
            {
                return;
            }

            float inverseFirst = 1f / first.Tuning.Mass;
            float inverseSecond = 1f / second.Tuning.Mass;
            float restitution = (first.Tuning.CarRestitution + second.Tuning.CarRestitution) * 0.5f;
            float impulse = -(1f + restitution) * approach / (inverseFirst + inverseSecond);
            first.Velocity -= normal * impulse * inverseFirst;
            second.Velocity += normal * impulse * inverseSecond;
        }

        private Vector2 SafeNormal(Vector2 delta, float distance)
        {
            if (distance < 0.0001f)
            {
                return Vector2.up;
            }

            return delta / distance;
        }

        private void TryContactDamage(MatchContext context, CarState attacker, CarState victim, Vector2 normal)
        {
            if (!CanHit(context, attacker, victim, normal))
            {
                return;
            }

            context.Damage.Apply(victim, attacker.MeleeDamage(), attacker.Id);
            attacker.ContactCooldown.Start(context.Config.ContactCooldown);
        }

        private bool CanHit(MatchContext context, CarState attacker, CarState victim, Vector2 normal)
        {
            if (attacker.Phase != CarPhase.Normal || victim.Phase != CarPhase.Normal)
            {
                return false;
            }

            if (attacker.ContactCooldown.IsRunning || attacker.Speed < context.Config.MinHitSpeed)
            {
                return false;
            }

            if (!context.AreHostile(attacker.Team, victim.Team) || attacker.MeleeDamage() <= 0f)
            {
                return false;
            }

            return Vector2.Dot(AngleUtil.Forward(attacker.Heading), normal) > FrontDotRequired;
        }

        private void TrackPusher(CarState first, CarState second)
        {
            if (second.Phase == CarPhase.Frozen && first.Phase == CarPhase.Normal)
            {
                second.LastPusherId = first.Id;
            }

            if (first.Phase == CarPhase.Frozen && second.Phase == CarPhase.Normal)
            {
                first.LastPusherId = second.Id;
            }
        }

        private void Separate(MatchContext context, CarState first, CarState second, Vector2 normal, float overlap)
        {
            float firstMobility = Mobility(first);
            float secondMobility = Mobility(second);
            float total = firstMobility + secondMobility;

            if (total <= 0f)
            {
                return;
            }

            first.Position -= normal * overlap * (firstMobility / total);
            second.Position += normal * overlap * (secondMobility / total);
            ArenaBounds.KeepInside(context, first);
            ArenaBounds.KeepInside(context, second);
        }

        private float Mobility(CarState car)
        {
            if (car.Phase == CarPhase.Doomed)
            {
                return 0f;
            }

            if (car.Phase == CarPhase.Frozen)
            {
                return FrozenMobility;
            }

            return NormalMobility;
        }
    }
}
