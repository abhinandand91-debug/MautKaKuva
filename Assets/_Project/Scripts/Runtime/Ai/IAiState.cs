namespace MautKaKuva.Ai
{
    public interface IAiState
    {
        void Enter(AiBrainContext context);

        AiStateId Tick(AiBrainContext context, float deltaTime, ref AiDrive drive);

        void Exit(AiBrainContext context);
    }
}
