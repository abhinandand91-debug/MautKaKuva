namespace MautKaKuva.UI
{
    public interface IHintMemory
    {
        bool HasSeen(string hintId);

        void MarkSeen(string hintId);
    }
}
