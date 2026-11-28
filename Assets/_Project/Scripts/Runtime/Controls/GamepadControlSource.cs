using MautKaKuva.Data;
using UnityEngine;

namespace MautKaKuva.Controls
{
    public sealed class GamepadControlSource : ControlSource
    {
        [SerializeField] private ControlSettingsData settings;
        [SerializeField] private ControlBindingsData bindings;

        public override InputDeviceKind Device => InputDeviceKind.Gamepad;

        public override bool IsActive => Move != Vector2.zero || Slot0Held || Slot1Held;

        public override Vector2 Move => StickShaper.Shape(ReadStick(), settings);

        public override bool Slot0Held => LegacyInput.AnyHeld(bindings.GamepadSlot0);

        public override bool Slot1Held => LegacyInput.AnyHeld(bindings.GamepadSlot1);

        private Vector2 ReadStick()
        {
            if (!LegacyInput.HasGamepad())
            {
                return Vector2.zero;
            }

            return new Vector2(LegacyInput.Axis(bindings.GamepadStickX), LegacyInput.Axis(bindings.GamepadStickY));
        }
    }
}
