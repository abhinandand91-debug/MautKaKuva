using UnityEngine;

namespace MautKaKuva.Data
{
    [CreateAssetMenu(menuName = "MautKaKuva/Control Bindings", fileName = "ControlBindings")]
    public sealed class ControlBindingsData : ScriptableObject
    {
        [Header("Keyboard")]
        [SerializeField] private KeyCode[] left = { KeyCode.A, KeyCode.LeftArrow };
        [SerializeField] private KeyCode[] right = { KeyCode.D, KeyCode.RightArrow };
        [SerializeField] private KeyCode[] up = { KeyCode.W, KeyCode.UpArrow };
        [SerializeField] private KeyCode[] down = { KeyCode.S, KeyCode.DownArrow };
        [SerializeField] private KeyCode[] keyboardSlot0 = { KeyCode.Space, KeyCode.J };
        [SerializeField] private KeyCode[] keyboardSlot1 = { KeyCode.LeftShift, KeyCode.K };

        [Header("Gamepad")]
        [SerializeField] private KeyCode[] gamepadSlot0 = { KeyCode.JoystickButton0, KeyCode.JoystickButton5 };
        [SerializeField] private KeyCode[] gamepadSlot1 = { KeyCode.JoystickButton1, KeyCode.JoystickButton4 };
        [SerializeField] private string gamepadStickX = "MKK_PadStickX";
        [SerializeField] private string gamepadStickY = "MKK_PadStickY";

        public KeyCode[] Left => left;
        public KeyCode[] Right => right;
        public KeyCode[] Up => up;
        public KeyCode[] Down => down;
        public KeyCode[] KeyboardSlot0 => keyboardSlot0;
        public KeyCode[] KeyboardSlot1 => keyboardSlot1;
        public KeyCode[] GamepadSlot0 => gamepadSlot0;
        public KeyCode[] GamepadSlot1 => gamepadSlot1;
        public string GamepadStickX => gamepadStickX;
        public string GamepadStickY => gamepadStickY;
    }
}
