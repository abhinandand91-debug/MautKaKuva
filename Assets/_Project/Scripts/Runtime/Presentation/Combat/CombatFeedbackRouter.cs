using System;
using System.Collections.Generic;
using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class CombatFeedbackRouter
    {
        private const float MinCollisionGap = 0.12f;
        private const float MinCollisionImpulse = 2.5f;

        private readonly List<ICombatFeedbackSink> sinks = new List<ICombatFeedbackSink>();
        private readonly HashSet<int> announcedShots = new HashSet<int>();
        private readonly HashSet<int> frozenCars = new HashSet<int>();
        private readonly HashSet<int> destroyedCars = new HashSet<int>();
        private readonly Func<float> clock;
        private MatchContext context;
        private float lastCollisionTime = -10f;

        public CombatFeedbackRouter(Func<float> clock)
        {
            this.clock = clock;
        }

        public void AddSink(ICombatFeedbackSink sink)
        {
            sinks.Add(sink);
        }

        public void Begin(MatchContext matchContext)
        {
            End();
            announcedShots.Clear();
            frozenCars.Clear();
            destroyedCars.Clear();
            lastCollisionTime = -10f;
            context = matchContext;
            context.Events.ProjectileSpawned += OnProjectileSpawned;
            context.Events.ProjectileRemoved += OnProjectileRemoved;
            context.Events.ProjectileHit += OnProjectileHit;
            context.Events.CarFrozen += OnCarFrozen;
            context.Events.CarEscaped += OnCarThawed;
            context.Events.CarRecovered += OnCarThawed;
            context.Events.CarDestroyed += OnCarDestroyed;
            context.Events.CarsCollided += OnCarsCollided;
        }

        public void End()
        {
            if (context == null)
            {
                return;
            }

            context.Events.ProjectileSpawned -= OnProjectileSpawned;
            context.Events.ProjectileRemoved -= OnProjectileRemoved;
            context.Events.ProjectileHit -= OnProjectileHit;
            context.Events.CarFrozen -= OnCarFrozen;
            context.Events.CarEscaped -= OnCarThawed;
            context.Events.CarRecovered -= OnCarThawed;
            context.Events.CarDestroyed -= OnCarDestroyed;
            context.Events.CarsCollided -= OnCarsCollided;
            context = null;
        }

        private bool IsPlayer(int carId)
        {
            return context != null && carId == context.PlayerCarId;
        }

        private void OnProjectileSpawned(ProjectileState projectile)
        {
            if (!announcedShots.Add(projectile.Id))
            {
                return;
            }

            CarState shooter = context.FindCar(projectile.OwnerId);

            for (int i = 0; i < sinks.Count; i++)
            {
                sinks[i].ShotFired(shooter, projectile.Position, projectile.Direction, projectile.FreezeSeconds > 0f, IsPlayer(projectile.OwnerId));
            }
        }

        private void OnProjectileRemoved(ProjectileState projectile)
        {
            announcedShots.Remove(projectile.Id);
        }

        private void OnProjectileHit(ProjectileState projectile, CarState victim, ProjectileOutcome outcome)
        {
            HitFeedback kind = outcome == ProjectileOutcome.Damaged ? HitFeedback.Damage : (outcome == ProjectileOutcome.Frozen ? HitFeedback.Freeze : HitFeedback.Blocked);
            bool byPlayer = IsPlayer(projectile.OwnerId);
            bool onPlayer = IsPlayer(victim.Id);

            for (int i = 0; i < sinks.Count; i++)
            {
                sinks[i].ShotImpact(projectile.Position, kind, victim, byPlayer, onPlayer);
            }
        }

        private void OnCarFrozen(CarState car)
        {
            if (!frozenCars.Add(car.Id))
            {
                return;
            }

            for (int i = 0; i < sinks.Count; i++)
            {
                sinks[i].CarFroze(car, IsPlayer(car.Id));
            }
        }

        private void OnCarThawed(CarState car)
        {
            if (!frozenCars.Remove(car.Id))
            {
                return;
            }

            for (int i = 0; i < sinks.Count; i++)
            {
                sinks[i].CarThawed(car, IsPlayer(car.Id));
            }
        }

        private void OnCarDestroyed(CarState car, int killerId)
        {
            if (!destroyedCars.Add(car.Id))
            {
                return;
            }

            frozenCars.Remove(car.Id);

            for (int i = 0; i < sinks.Count; i++)
            {
                sinks[i].CarExploded(car, IsPlayer(killerId));
            }
        }

        private void OnCarsCollided(CarState first, CarState second, float impulse)
        {
            float now = clock();

            if (impulse < MinCollisionImpulse || now - lastCollisionTime < MinCollisionGap)
            {
                return;
            }

            lastCollisionTime = now;
            bool involvesPlayer = IsPlayer(first.Id) || IsPlayer(second.Id);
            Vector2 middle = (first.Position + second.Position) * 0.5f;

            for (int i = 0; i < sinks.Count; i++)
            {
                sinks[i].CarsBumped(middle, impulse, involvesPlayer);
            }
        }
    }
}
