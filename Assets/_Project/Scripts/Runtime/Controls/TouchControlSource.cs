using MautKaKuva.Data;
using UnityEngine;

namespace MautKaKuva.Controls
{
    public sealed class TouchControlSource : ControlSource
    {
        [SerializeField] private ControlSettingsData settings;
        [SerializeField] private JoystickView joystick;
        [SerializeField] private HoldButtonView slot0Button;
        [SerializeField] private HoldButtonView slot1Button;

        public override InputDeviceKind Device => InputDeviceKind.Touch;

        public override bool IsActive => joystick.IsEngaged || Slot0Held || Slot1Held;

        public override Vector2 Move => StickShaper.Shape(joystick.Value, settings);

        public override bool Slot0Held => slot0Button.IsHeld;

        public override bool Slot1Held => slot1Button.IsHeld;
    }
}
