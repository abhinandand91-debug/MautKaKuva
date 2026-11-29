using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.Ai
{
    public sealed class WanderState : IAiState
    {
        private const float ReachDistance = 4f;
        private const float MaxSeconds = 6f;

        public void Enter(AiBrainContext context)
        {
            PickPoint(context);
        }

        public AiStateId Tick(AiBrainContext context, float deltaTime, ref AiDrive drive)
        {
            if (context.HasTarget)
            {
                return AiStateId.Approach;
            }

            bool arrived = (context.WanderPoint - context.Car.Position).magnitude < ReachDistance;

            if (arrived || context.StateTime > MaxSeconds)
            {
                PickPoint(context);
                context.StateTime = 0f;
            }

            drive = AiSteering.Drive(context, context.WanderPoint, 0.55f);
            return AiStateId.Wander;
        }

        public void Exit(AiBrainContext context)
        {
        }

        private void PickPoint(AiBrainContext context)
        {
            float radius = context.Match.Config.ArenaRadius * context.Range(0.3f, 0.7f);
            float angle = context.Range(0f, 360f);
            context.WanderPoint = ArenaLayout.OnRing(angle, radius);
        }
    }
}
