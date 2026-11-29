using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.Ai
{
    public sealed class TowState : IAiState
    {
        private const float MaxSeconds = 16f;
        private const float DeliverSpeed = 0.9f;
        private const float ReachSpeed = 0.75f;

        public void Enter(AiBrainContext context)
        {
            context.HasTowed = false;
        }

        public AiStateId Tick(AiBrainContext context, float deltaTime, ref AiDrive drive)
        {
            if (context.StateTime > MaxSeconds)
            {
                return AiStateId.Approach;
            }

            if (context.Car.IsTowing)
            {
                context.HasTowed = true;
                return Deliver(context, ref drive);
            }

            if (context.HasTowed)
            {
                return AiStateId.Approach;
            }

            return Reach(context, ref drive);
        }

        public void Exit(AiBrainContext context)
        {
            context.TowCandidateId = -1;
        }

        private AiStateId Deliver(AiBrainContext context, ref AiDrive drive)
        {
            PadState pad = AiPerception.NearestPad(context.Match, context.Car.Position);

            if (pad == null)
            {
                return AiStateId.Wander;
            }

            drive = AiSteering.Drive(context, pad.Position, DeliverSpeed);
            return AiStateId.Tow;
        }

        private AiStateId Reach(AiBrainContext context, ref AiDrive drive)
        {
            CarState frozen = context.Match.FindCar(context.TowCandidateId);

            if (frozen == null || frozen.Phase != CarPhase.Frozen || frozen.IsTowed)
            {
                return AiStateId.Approach;
            }

            drive = AiSteering.Drive(context, frozen.Position, ReachSpeed);
            return AiStateId.Tow;
        }
    }
}
