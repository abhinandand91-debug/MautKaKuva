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
        }

        public void End()
        {
            context.Events.DamageDealt -= OnDamageDealt;
            context.Events.PlayerDied -= OnPlayerDied;
            context.Events.CarDestroyed -= OnCarDestroyed;
            context.Events.TowStarted -= OnTowStarted;
            rig.CancelHitStop();
        }

        private void OnDamageDealt(CarState car, float amount, int attackerId)
        {
            if (car.Id == context.PlayerCarId)
            {
                float trauma = Mathf.Min(amount * feel.TraumaPerDamage, feel.MaxHitTrauma);
                rig.Impact(trauma, feel.ImpactFovPunch);
                return;
            }

            if (attackerId == context.PlayerCarId)
            {
                rig.Impact(feel.DealHitTrauma, 0f);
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
