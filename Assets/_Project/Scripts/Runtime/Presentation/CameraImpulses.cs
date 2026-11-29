using MautKaKuva.Data;
using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class CameraImpulses
    {
        private readonly CameraRig rig;
        private readonly CameraFeelData feel;
        private MatchContext context;
        private float lastHitTime = -10f;
        private float lastCollisionTime = -10f;

        public CameraImpulses(CameraRig rig, CameraFeelData feel)
        {
            this.rig = rig;
            this.feel = feel;
        }

        public void Begin(MatchContext matchContext)
        {
            context = matchContext;
            context.Events.DamageDealt += OnDamageDealt;
            context.Events.PlayerDied += OnPlayerDied;
            context.Events.CarDestroyed += OnCarDestroyed;
            context.Events.TowStarted += OnTowStarted;
            context.Events.CarsCollided += OnCarsCollided;
            context.Events.TetherBroken += OnTetherBroken;
        }

        public void End()
        {
            context.Events.DamageDealt -= OnDamageDealt;
            context.Events.PlayerDied -= OnPlayerDied;
            context.Events.CarDestroyed -= OnCarDestroyed;
            context.Events.TowStarted -= OnTowStarted;
            context.Events.CarsCollided -= OnCarsCollided;
            context.Events.TetherBroken -= OnTetherBroken;
            rig.CancelHitStop();
        }

        private void OnDamageDealt(CarState car, float amount, int attackerId)
        {
            if (amount < feel.MinHitDamage || Time.unscaledTime - lastHitTime < feel.HitCooldownSeconds)
            {
                return;
            }

            if (car.Id == context.PlayerCarId)
            {
                lastHitTime = Time.unscaledTime;
                float trauma = Mathf.Min(amount * feel.TraumaPerDamage, feel.MaxHitTrauma);
                rig.Impact(trauma, feel.ImpactFovPunch * Mathf.Clamp01(amount / (car.MaxHealth * 0.2f)));
                return;
            }

            if (attackerId == context.PlayerCarId)
            {
                lastHitTime = Time.unscaledTime;
                rig.Impact(feel.DealHitTrauma, 0f);
            }
        }

        private void OnCarsCollided(CarState first, CarState second, float impulse)
        {
            bool involvesPlayer = first.Id == context.PlayerCarId || second.Id == context.PlayerCarId;

            if (!involvesPlayer || impulse < feel.MinCollisionImpulse || Time.unscaledTime - lastCollisionTime < feel.CollisionCooldownSeconds)
            {
                return;
            }

            lastCollisionTime = Time.unscaledTime;
            float trauma = Mathf.Min((impulse - feel.MinCollisionImpulse) * feel.CollisionTraumaScale + 0.08f, feel.MaxCollisionTrauma);
            rig.Impact(trauma, 0f);
        }

        private void OnTetherBroken(CarState tower, CarState towed, int breakerId)
        {
            if (tower.Id == context.PlayerCarId || towed.Id == context.PlayerCarId)
            {
                rig.Impact(feel.TowAttachTrauma, 0f);
            }
        }

        private void OnTowStarted(CarState tower, CarState towed)
        {
            if (tower.Id == context.PlayerCarId)
            {
                rig.Impact(feel.TowAttachTrauma, 0f);
            }
        }

        private void OnCarDestroyed(CarState car, int killerId)
        {
            if (killerId != context.PlayerCarId)
            {
                return;
            }

            rig.Impact(feel.KillTrauma, feel.ImpactFovPunch);
            rig.HitStop(feel.KillHitStopSeconds);
        }

        private void OnPlayerDied(CarState car, int livesLeft)
        {
            rig.Impact(feel.DeathTrauma, feel.ImpactFovPunch * 1.5f);
            rig.HitStop(feel.DeathHitStopSeconds);
        }
    }
}
