namespace MautKaKuva.Ai
{
    public sealed class RecoverState : IAiState
    {
        private float duration;
        private float steerSign;

        public void Enter(AiBrainContext context)
        {
            duration = context.Range(0.8f, 1.1f);
            steerSign = context.Sign();
        }

        public AiStateId Tick(AiBrainContext context, float deltaTime, ref AiDrive drive)
        {
            if (context.StateTime > duration)
            {
                return AiStateId.Approach;
            }

            drive.Throttle = -0.8f;
            drive.Steer = steerSign * 0.8f;
            return AiStateId.Recover;
        }

        public void Exit(AiBrainContext context)
        {
        }
    }
}
