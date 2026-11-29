using MautKaKuva.Controls;
using MautKaKuva.Data;
using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class FootballFeedback
    {
        private const float MinHapticGap = 0.1f;
        private const float StrongHitSpeed = 45f;
        private const float HitTrauma = 0.35f;
        private const float GoalPunchScale = 1.5f;

        private readonly CameraRig rig;
        private readonly IHaptics haptics;
        private MatchContext context;
        private float lastHaptic = -10f;

        public FootballFeedback(CameraRig rig, IHaptics haptics)
        {
            this.rig = rig;
            this.haptics = haptics;
        }

        public void Begin(MatchContext matchContext)
        {
            context = matchContext;
            context.Events.GoalScored += OnGoal;
            context.Events.BallHit += OnBallHit;
            context.Events.BoostPadTaken += OnPadTaken;
        }

        public void End()
        {
            context.Events.GoalScored -= OnGoal;
            context.Events.BallHit -= OnBallHit;
            context.Events.BoostPadTaken -= OnPadTaken;
            rig.CancelHitStop();
        }

        private void OnGoal(CarTeam scoring, int scorerId)
        {
            CameraFeelData feel = rig.Feel;
            rig.Impact(feel.DeathTrauma * 0.9f, feel.ImpactFovPunch * GoalPunchScale);
            rig.HitStop(feel.KillHitStopSeconds * 1.5f);
            haptics.Pulse(scoring == CarTeam.Player ? HapticKind.Heavy : HapticKind.Medium);
        }

        private void OnBallHit(CarState car, float speed)
        {
            if (car.Id != context.PlayerCarId)
            {
                return;
            }

            rig.Impact(Mathf.Clamp01(speed / StrongHitSpeed) * HitTrauma, 0f);
            Pulse(speed > 12f ? HapticKind.Medium : HapticKind.Light);
        }

        private void OnPadTaken(BoostPadState pad, CarState car)
        {
            if (car.Id == context.PlayerCarId)
            {
                Pulse(HapticKind.Tick);
            }
        }

        private void Pulse(HapticKind kind)
        {
            float now = Time.unscaledTime;

            if (now - lastHaptic < MinHapticGap)
            {
                return;
            }

            lastHaptic = now;
            haptics.Pulse(kind);
        }
    }
}
