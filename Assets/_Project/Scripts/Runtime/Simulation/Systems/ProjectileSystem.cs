using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class ProjectileSystem : ISimulationSystem
    {
        private const float MinStep = 0.000001f;
        private const float TieEpsilon = 0.00001f;

        public void Tick(MatchContext context, float deltaTime)
        {
            for (int i = 0; i < context.Projectiles.Count; i++)
            {
                TickProjectile(context, context.Projectiles[i], deltaTime);
            }
        }

        private void TickProjectile(MatchContext context, ProjectileState projectile, float deltaTime)
        {
            if (!projectile.IsAlive)
            {
                return;
            }

            float rangeBefore = projectile.RangeLeft;
            Advance(projectile, deltaTime);

            if (TrySweptHit(context, projectile, rangeBefore, deltaTime))
            {
                return;
            }

            if (IsOutOfRange(context, projectile))
            {
                Remove(context, projectile);
            }
        }

        private void Advance(ProjectileState projectile, float deltaTime)
        {
            float step = projectile.Speed * deltaTime;
            projectile.PreviousPosition = projectile.Position;
            projectile.Position += projectile.Direction * step;
            projectile.RangeLeft -= step;
        }

        private bool IsOutOfRange(MatchContext context, ProjectileState projectile)
        {
            if (projectile.RangeLeft <= 0f)
            {
                return true;
            }

            return projectile.Position.magnitude > context.Config.ArenaRadius;
        }

        private bool TrySweptHit(MatchContext context, ProjectileState projectile, float rangeBefore, float deltaTime)
        {
            float step = projectile.Speed * deltaTime;
            float reach = Mathf.Clamp(rangeBefore, 0f, Mathf.Max(0f, step));
            float fraction = step > MinStep ? reach / step : 1f;
            Vector2 travel = projectile.Direction * reach;
            CarState best = null;
            float bestTime = float.MaxValue;

            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState car = context.Cars[i];

                if (!CanBeHit(context, projectile, car) || !TryContact(projectile, car, travel, fraction, out float time))
                {
                    continue;
                }

                if (best == null || time < bestTime - TieEpsilon || (time <= bestTime + TieEpsilon && car.Id < best.Id))
                {
                    best = car;
                    bestTime = Mathf.Min(bestTime, time);
                }
            }

            if (best == null)
            {
                return false;
            }

            projectile.Position = projectile.PreviousPosition + travel * bestTime;
            ApplyHit(context, projectile, best);
            Remove(context, projectile);
            return true;
        }

        private static bool TryContact(ProjectileState projectile, CarState car, Vector2 travel, float fraction, out float time)
        {
            Vector2 carMotion = (car.Position - car.PreviousPosition) * fraction;
            Vector2 relativeStart = projectile.PreviousPosition - car.PreviousPosition;
            Vector2 relativeTravel = travel - carMotion;
            Vector2 axis = AngleUtil.Forward(car.Heading);
            return SweptHit.TryFirstContact(relativeStart, relativeTravel, axis, car.HalfSegment, car.Radius, out time);
        }

        private void ApplyHit(MatchContext context, ProjectileState projectile, CarState car)
        {
            ProjectileOutcome outcome;

            if (projectile.FreezeSeconds > 0f)
            {
                context.Freezer.Freeze(car, projectile.FreezeSeconds, false);
                outcome = car.Phase == CarPhase.Frozen ? ProjectileOutcome.Frozen : ProjectileOutcome.Blocked;
            }
            else
            {
                outcome = context.Damage.Apply(car, projectile.Damage, projectile.OwnerId) ? ProjectileOutcome.Damaged : ProjectileOutcome.Blocked;
            }

            context.Events.RaiseProjectileHit(projectile, car, outcome);
        }

        private bool CanBeHit(MatchContext context, ProjectileState projectile, CarState car)
        {
            if (!car.IsAlive || car.Id == projectile.OwnerId || car.Phase != CarPhase.Normal)
            {
                return false;
            }

            return context.AreHostile(projectile.OwnerTeam, car.Team);
        }

        private void Remove(MatchContext context, ProjectileState projectile)
        {
            projectile.IsAlive = false;
            context.Events.RaiseProjectileRemoved(projectile);
        }
    }
}
