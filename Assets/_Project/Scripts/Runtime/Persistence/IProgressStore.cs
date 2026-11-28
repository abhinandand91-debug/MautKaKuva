namespace MautKaKuva.Persistence
{
    public interface IProgressStore
    {
        int HighestUnlockedLevel { get; }

        void UnlockLevel(int levelNumber);
    }
}
