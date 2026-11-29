using UnityEngine;

namespace MautKaKuva.Ai
{
    public sealed class AttackState : IAiState
    {
        private const float LostRangeFactor = 2.5f;
        private const float MinSecondsBeforeBreak = 0.5f;

        private float duration;

        public void Enter(AiBrainContext context)
        {
            duration = context.Tuning.AttackSeconds * context.Range(0.7f, 1.3f);
        }

        public AiStateId Tick(AiBrainContext context, float deltaTime, ref AiDrive drive)
        {
            if (!context.HasTarget)
            {
                return AiStateId.Wander;
            }

            AiStateId next = NextState(context);

            if (next != AiStateId.Attack)
            {
                return next;
            }

            Vector2 point = AiSteering.LeadPoint(context.Car.Position, context.PerceivedTargetPosition, context.PerceivedTargetVelocity);
            drive = AiSteering.Drive(context, point, 1f);
            return AiStateId.Attack;
        }

        public void Exit(AiBrainContext context)
        {
            context.Coordinator.Release(context.Car.Id);
        }

        private AiStateId NextState(AiBrainContext context)
        {
            if (context.IsHealthLow())
            {
                return AiStateId.Retreat;
            }

            float distance = (context.PerceivedTargetPosition - context.Car.Position).magnitude;

            if (distance > context.Tuning.PreferredRange * LostRangeFactor)
            {
                return AiStateId.Approach;
            }

            if (context.StateTime > duration || HitJustLanded(context))
            {
                return AiStateId.Disengage;
            }

            return AiStateId.Attack;
        }

        private bool HitJustLanded(AiBrainContext context)
        {
            if (context.StateTime < MinSecondsBeforeBreak || !context.Car.ContactCooldown.IsRunning)
            {
                return false;
            }

            return context.Random.NextDouble() > context.Tuning.Aggression * 0.4f;
        }
    }
}
