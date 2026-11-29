using UnityEngine;

namespace MautKaKuva.Ai
{
    public sealed class RetreatState : IAiState
    {
        private const float FleeDistance = 14f;
        private const float ImmunityExtra = 6f;
        private const float SideSlipDegrees = 30f;

        private float duration;
        private float side;

        public void Enter(AiBrainContext context)
        {
            duration = context.Range(2f, 4f);
            side = context.Sign();
            context.RetreatImmunity = duration + ImmunityExtra;
        }

        public AiStateId Tick(AiBrainContext context, float deltaTime, ref AiDrive drive)
        {
            if (!context.HasTarget || context.StateTime > duration)
            {
                return AiStateId.Approach;
            }

            Vector2 away = context.Car.Position - context.PerceivedTargetPosition;
            Vector2 direction = away.sqrMagnitude < 0.01f ? Vector2.up : away.normalized;
            Vector2 slipped = AiSteering.Rotate(direction, SideSlipDegrees * side);
            drive = AiSteering.Drive(context, context.Car.Position + slipped * FleeDistance, 0.95f);
            return AiStateId.Retreat;
        }

        public void Exit(AiBrainContext context)
        {
        }
    }
}
