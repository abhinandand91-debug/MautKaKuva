namespace MautKaKuva.Controls
{
    public interface IHapticDevice
    {
        void Vibrate(HapticKind kind, float strength);
    }
}
