using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class ProjectileSystem : ISimulationSystem
    {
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

            Advance(projectile, deltaTime);

            if (IsOutOfRange(context, projectile) || HitSomeone(context, projectile))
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

        private bool HitSomeone(MatchContext context, ProjectileState projectile)
        {
            for (int i = 0; i < context.Cars.Count; i++)
            {
                if (TryHit(context, projectile, context.Cars[i]))
                {
                    return true;
                }
            }

            return false;
        }

        private bool TryHit(MatchContext context, ProjectileState projectile, CarState car)
        {
            if (!CanBeHit(context, projectile, car))
            {
                return false;
            }

            float radius = context.Config.CarRadius;

            if ((car.Position - projectile.Position).sqrMagnitude > radius * radius)
            {
                return false;
            }

            ApplyHit(context, projectile, car);
            return true;
        }

        private void ApplyHit(MatchContext context, ProjectileState projectile, CarState car)
        {
            if (projectile.FreezeSeconds > 0f)
            {
                context.Freezer.Freeze(car, projectile.FreezeSeconds, false);
                return;
            }

            context.Damage.Apply(car, projectile.Damage, projectile.OwnerId);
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
