using UnityEngine;

namespace MautKaKuva.Ai
{
    public sealed class ApproachState : IAiState
    {
        private const float EnterRangeFactor = 1.3f;

        public void Enter(AiBrainContext context)
        {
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

            float distance = (context.PerceivedTargetPosition - context.Car.Position).magnitude;

            if (distance < context.Tuning.PreferredRange * EnterRangeFactor)
            {
                return ChooseEngagement(context);
            }

            Vector2 point = AiSteering.LeadPoint(context.Car.Position, context.PerceivedTargetPosition, context.PerceivedTargetVelocity);
            drive = AiSteering.Drive(context, point, Mathf.Lerp(0.6f, 1f, context.Tuning.Aggression));
            return AiStateId.Approach;
        }

        public void Exit(AiBrainContext context)
        {
        }

        private AiStateId ChooseEngagement(AiBrainContext context)
        {
            bool granted = context.Coordinator.TryAcquire(context.Car.Id, context.TargetId);
            return granted ? AiStateId.Attack : AiStateId.Disengage;
        }
    }
}
