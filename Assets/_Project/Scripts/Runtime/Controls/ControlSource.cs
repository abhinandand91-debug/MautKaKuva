using UnityEngine;

namespace MautKaKuva.Controls
{
    public abstract class ControlSource : MonoBehaviour, IPlayerControls
    {
        public abstract InputDeviceKind Device { get; }

        public InputDeviceKind ActiveDevice => Device;

        public abstract bool IsActive { get; }

        public abstract Vector2 Move { get; }

        public abstract bool Slot0Held { get; }

        public abstract bool Slot1Held { get; }
    }
}
