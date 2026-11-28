using MautKaKuva.Data;
using UnityEngine;

namespace MautKaKuva.Controls
{
    public sealed class KeyboardControlSource : ControlSource
    {
        [SerializeField] private ControlBindingsData bindings;

        public override InputDeviceKind Device => InputDeviceKind.Keyboard;

        public override bool IsActive => Move != Vector2.zero || Slot0Held || Slot1Held;

        public override Vector2 Move => new Vector2(Axis(bindings.Right, bindings.Left), Axis(bindings.Up, bindings.Down));

        public override bool Slot0Held => LegacyInput.AnyHeld(bindings.KeyboardSlot0);

        public override bool Slot1Held => LegacyInput.AnyHeld(bindings.KeyboardSlot1);

        private float Axis(KeyCode[] positive, KeyCode[] negative)
        {
            float value = 0f;

            if (LegacyInput.AnyHeld(positive))
            {
                value += 1f;
            }

            if (LegacyInput.AnyHeld(negative))
            {
                value -= 1f;
            }

            return value;
        }
    }
}
