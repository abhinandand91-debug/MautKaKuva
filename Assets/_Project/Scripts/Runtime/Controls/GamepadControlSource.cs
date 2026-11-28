using UnityEngine;

namespace MautKaKuva.Controls
{
    public sealed class GamepadControlSource : ControlSource
    {
        [SerializeField] private float deadZone = 0.2f;

        public override Vector2 Move => ApplyDeadZone(ReadStick());

        public override bool Slot0Held => IsDown(KeyCode.JoystickButton0);

        public override bool Slot1Held => IsDown(KeyCode.JoystickButton1);

        private Vector2 ReadStick()
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#else
            return Vector2.zero;
#endif
        }

        private Vector2 ApplyDeadZone(Vector2 stick)
        {
            if (stick.magnitude < deadZone)
            {
                return Vector2.zero;
            }

            return Vector2.ClampMagnitude(stick, 1f);
        }

        private bool IsDown(KeyCode key)
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKey(key);
#else
            return false;
#endif
        }
    }
}
