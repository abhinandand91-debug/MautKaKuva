using UnityEngine;

namespace MautKaKuva.Ai
{
    public sealed class DisengageState : IAiState
    {
        private const float OrbitDegrees = 40f;

        private float duration;
        private float orbitSign;

        public void Enter(AiBrainContext context)
        {
            duration = context.Tuning.RestSeconds * context.Range(0.7f, 1.3f);
            orbitSign = context.Sign();
        }

        public AiStateId Tick(AiBrainContext context, float deltaTime, ref AiDrive drive)
        {
            if (!context.HasTarget)
            {
                return AiStateId.Wander;
            }

            if (context.IsHealthLow())
            {
                return AiStateId.Retreat;
            }

            if (context.StateTime > duration)
            {
                return AiStateId.Approach;
            }

            drive = AiSteering.Drive(context, OrbitPoint(context), 0.7f);
            return AiStateId.Disengage;
        }

        public void Exit(AiBrainContext context)
        {
        }

        private Vector2 OrbitPoint(AiBrainContext context)
        {
            Vector2 fromTarget = context.Car.Position - context.PerceivedTargetPosition;
            Vector2 direction = fromTarget.sqrMagnitude < 0.01f ? Vector2.up : fromTarget.normalized;
            Vector2 rotated = AiSteering.Rotate(direction, OrbitDegrees * orbitSign);
            return context.PerceivedTargetPosition + rotated * context.Tuning.PreferredRange;
        }
    }
}
