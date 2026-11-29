using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.Ai
{
    public sealed class GuardState : IAiState
    {
        private const float MaxSeconds = 25f;
        private const float DutyCooldownSeconds = 6f;
        private const float DefaultCaptureRadius = 6.5f;
        private const float ThreatMargin = 22f;
        private const float OrbitFraction = 0.55f;
        private const float OrbitDegreesPerSecond = 42f;
        private const float LeashFactor = 2.6f;

        public void Enter(AiBrainContext context)
        {
        }

        public AiStateId Tick(AiBrainContext context, float deltaTime, ref AiDrive drive)
        {
            CarState ally = context.Match.FindCar(context.GuardAllyId);

            if (ally == null || !ally.IsAlive || ally.Phase != CarPhase.Frozen || ally.IsTowed || context.StateTime > MaxSeconds || context.IsHealthLow())
            {
                return AiStateId.Approach;
            }

            float captureRadius = CaptureRadius(context);
            CarState threat = AiPerception.NearestThreatTo(context.Car, context.Match, ally.Position, captureRadius + ThreatMargin);

            if (threat != null)
            {
                return Confront(context, ally, threat, captureRadius, ref drive);
            }

            context.Target = null;
            drive = AiSteering.Drive(context, OrbitPoint(context, ally, captureRadius), 0.55f);
            return AiStateId.Guard;
        }

        public void Exit(AiBrainContext context)
        {
            context.GuardCooldown = DutyCooldownSeconds;
            context.GuardAllyId = -1;
        }

        private static AiStateId Confront(AiBrainContext context, CarState ally, CarState threat, float captureRadius, ref AiDrive drive)
        {
            context.Target = threat;
            context.TargetId = threat.Id;
            context.PerceivedTargetPosition = threat.Position;
            float leash = captureRadius * LeashFactor;

            if ((context.Car.Position - ally.Position).magnitude > leash && (threat.Position - ally.Position).magnitude > leash)
            {
                drive = AiSteering.Drive(context, ally.Position, 0.9f);
                return AiStateId.Guard;
            }

            Vector2 point = AiSteering.LeadPoint(context.Car.Position, threat.Position, threat.Velocity);
            drive = AiSteering.Drive(context, point, 1f);
            return AiStateId.Guard;
        }

        private static Vector2 OrbitPoint(AiBrainContext context, CarState ally, float captureRadius)
        {
            float angle = context.StateTime * OrbitDegreesPerSecond + context.Car.Id * 97f;
            Vector2 offset = AiSteering.Rotate(Vector2.up, angle) * captureRadius * OrbitFraction;
            return ally.Position + offset;
        }

        private static float CaptureRadius(AiBrainContext context)
        {
            return context.Match.TeamBattle != null ? context.Match.TeamBattle.Data.CaptureRadius : DefaultCaptureRadius;
        }
    }
}
