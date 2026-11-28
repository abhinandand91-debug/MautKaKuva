using UnityEngine;

namespace MautKaKuva.Controls
{
    public sealed class TouchOverlayView : MonoBehaviour
    {
        [SerializeField] private ControlsHub hub;
        [SerializeField] private JoystickView joystick;
        [SerializeField] private HoldButtonView[] buttons;

        private void OnEnable()
        {
            hub.ActiveDeviceChanged += OnDeviceChanged;
        }

        private void OnDisable()
        {
            hub.ActiveDeviceChanged -= OnDeviceChanged;
        }

        private void OnDeviceChanged(InputDeviceKind device)
        {
            bool touch = device == InputDeviceKind.Touch;
            joystick.SetHintVisible(touch);

            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].SetHintVisible(touch);
            }
        }
    }
}
