namespace MautKaKuva.UI
{
    public interface IHintDisplay
    {
        void Show(string text, float seconds);

        void Hide();
    }
}
