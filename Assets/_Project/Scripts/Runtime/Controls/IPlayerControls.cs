using UnityEngine;

namespace MautKaKuva.Controls
{
    public interface IPlayerControls
    {
        InputDeviceKind ActiveDevice { get; }
        Vector2 Move { get; }
        bool Slot0Held { get; }
        bool Slot1Held { get; }
    }
}
