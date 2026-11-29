using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class CollisionSystem : ISimulationSystem
    {
        private const float FrontDotRequired = 0.5f;
        private const float FrozenMobility = 1f;
        private const float NormalMobility = 0.5f;
        private const float MaxPushPerTick = 0.35f;
        private const float MaxSpin = 6f;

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

            float broad = first.Radius + first.HalfSegment + second.Radius + second.HalfSegment;

            if ((second.Position - first.Position).sqrMagnitude >= broad * broad)
            {
                return;
            }

            if (!HullGeometry.Overlap(first, second, out Vector2 normal, out float depth, out Vector2 contact))
            {
                return;
            }

            TryContactDamage(context, first, second, normal);
            TryContactDamage(context, second, first, -normal);
            TrackPusher(first, second);
            ApplyImpulse(context, first, second, normal, contact);
            Separate(context, first, second, normal, depth);
        }

        private void ApplyImpulse(MatchContext context, CarState first, CarState second, Vector2 normal, Vector2 contact)
        {
            if (first.Phase != CarPhase.Normal || second.Phase != CarPhase.Normal)
            {
                return;
            }

            Vector2 armFirst = contact - first.Position;
            Vector2 armSecond = contact - second.Position;
            Vector2 pointFirst = first.Velocity + Spin(armFirst, -first.YawRate);
            Vector2 pointSecond = second.Velocity + Spin(armSecond, -second.YawRate);
            float approach = Vector2.Dot(pointSecond - pointFirst, normal);

            if (approach >= 0f)
            {
                return;
            }

            float inverseMassFirst = 1f / first.Tuning.Mass;
            float inverseMassSecond = 1f / second.Tuning.Mass;
            float inverseInertiaFirst = inverseMassFirst / first.Tuning.YawInertia;
            float inverseInertiaSecond = inverseMassSecond / second.Tuning.YawInertia;
            float crossFirst = Cross(armFirst, normal);
            float crossSecond = Cross(armSecond, normal);
            float restitution = (first.Tuning.CarRestitution + second.Tuning.CarRestitution) * 0.5f;
            float denominator = inverseMassFirst + inverseMassSecond + crossFirst * crossFirst * inverseInertiaFirst + crossSecond * crossSecond * inverseInertiaSecond;
            float impulse = -(1f + restitution) * approach / denominator;
            first.Velocity -= normal * impulse * inverseMassFirst;
            second.Velocity += normal * impulse * inverseMassSecond;
            first.YawRate = Mathf.Clamp(first.YawRate + crossFirst * impulse * inverseInertiaFirst, -MaxSpin, MaxSpin);
            second.YawRate = Mathf.Clamp(second.YawRate - crossSecond * impulse * inverseInertiaSecond, -MaxSpin, MaxSpin);
            AddTetherStress(context, first, second, impulse);
            context.Events.RaiseCarsCollided(first, second, impulse);
        }

        private static Vector2 Spin(Vector2 arm, float angularVelocity)
        {
            return new Vector2(-arm.y, arm.x) * angularVelocity;
        }

        private static float Cross(Vector2 a, Vector2 b)
        {
            return a.x * b.y - a.y * b.x;
        }

        private void AddTetherStress(MatchContext context, CarState first, CarState second, float impulse)
        {
            if (context.TeamBattle == null || !context.AreHostile(first.Team, second.Team))
            {
                return;
            }

            float stress = impulse * context.TeamBattle.Data.RamStressPerImpulse;
            StressTower(first, second, stress);
            StressTower(second, first, stress);
        }

        private void StressTower(CarState tower, CarState rammer, float stress)
        {
            if (!tower.IsTowing)
            {
                return;
            }

            tower.TetherStress += stress;
            tower.LastAttackerId = rammer.Id;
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

            float push = Mathf.Min(overlap, MaxPushPerTick);
            first.Position -= normal * push * (firstMobility / total);
            second.Position += normal * push * (secondMobility / total);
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
