using MautKaKuva.Controls;
using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class MatchHaptics
    {
        private const float MinPulseGap = 0.09f;
        private const float HeavyHitDamage = 25f;

        private readonly IHaptics haptics;
        private MatchContext context;
        private float lastPulseTime = -10f;

        public MatchHaptics(IHaptics haptics)
        {
            this.haptics = haptics;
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
        }

        private void OnDamageDealt(CarState car, float amount, int attackerId)
        {
            if (car.Id != context.PlayerCarId)
            {
                return;
            }

            if (amount >= HeavyHitDamage)
            {
                Pulse(HapticKind.Heavy);
                return;
            }

            Pulse(HapticKind.Medium);
        }

        private void OnPlayerDied(CarState car, int livesLeft)
        {
            Pulse(HapticKind.Heavy, true);
        }

        private void OnTowStarted(CarState tower, CarState towed)
        {
            if (tower.Id == context.PlayerCarId)
            {
                Pulse(HapticKind.Medium, true);
            }
        }

        private void OnCarDestroyed(CarState car, int killerId)
        {
            if (killerId == context.PlayerCarId)
            {
                Pulse(HapticKind.Light, true);
            }
        }

        private void Pulse(HapticKind kind, bool force = false)
        {
            float now = Time.unscaledTime;

            if (!force && now - lastPulseTime < MinPulseGap)
            {
                return;
            }

            lastPulseTime = now;
            haptics.Pulse(kind);
        }
    }
}
