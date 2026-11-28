using UnityEngine;

namespace MautKaKuva.Controls
{
    public sealed class TouchControlSource : ControlSource
    {
        [SerializeField] private JoystickView joystick;
        [SerializeField] private HoldButtonView slot0Button;
        [SerializeField] private HoldButtonView slot1Button;

        public override Vector2 Move => joystick.Value;

        public override bool Slot0Held => slot0Button.IsHeld;

        public override bool Slot1Held => slot1Button.IsHeld;
    }
}
