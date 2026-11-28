using System;
using MautKaKuva.Data;
using UnityEngine;

namespace MautKaKuva.Controls
{
    public sealed class ControlsHub : MonoBehaviour, IPlayerControls
    {
        [SerializeField] private ControlSettingsData settings;
        [SerializeField] private ControlSource[] sources;

        private readonly StickSmoother smoother = new StickSmoother();

        public event Action<InputDeviceKind> ActiveDeviceChanged;

        public InputDeviceKind ActiveDevice { get; private set; }

        public Vector2 Move => smoother.Value;

        public bool Slot0Held => AnySlotHeld(0);

        public bool Slot1Held => AnySlotHeld(1);

        private void Awake()
        {
            ActiveDevice = DefaultDevice();
        }

        private void Start()
        {
            ActiveDeviceChanged?.Invoke(ActiveDevice);
        }

        private void Update()
        {
            UpdateActiveDevice();
            smoother.Step(StrongestMove(), Time.unscaledDeltaTime, settings.AttackTime, settings.ReleaseTime);
        }

        private InputDeviceKind DefaultDevice()
        {
            if (Application.isMobilePlatform)
            {
                return InputDeviceKind.Touch;
            }

            return InputDeviceKind.Keyboard;
        }

        private void UpdateActiveDevice()
        {
            if (IsDeviceActive(ActiveDevice))
            {
                return;
            }

            for (int i = 0; i < sources.Length; i++)
            {
                if (sources[i].IsActive)
                {
                    SetActiveDevice(sources[i].Device);
                    return;
                }
            }
        }

        private bool IsDeviceActive(InputDeviceKind device)
        {
            for (int i = 0; i < sources.Length; i++)
            {
                if (sources[i].Device == device && sources[i].IsActive)
                {
                    return true;
                }
            }

            return false;
        }

        private void SetActiveDevice(InputDeviceKind device)
        {
            if (device == ActiveDevice)
            {
                return;
            }

            ActiveDevice = device;
            ActiveDeviceChanged?.Invoke(device);
        }

        private Vector2 StrongestMove()
        {
            Vector2 best = Vector2.zero;

            for (int i = 0; i < sources.Length; i++)
            {
                Vector2 move = sources[i].Move;

                if (move.sqrMagnitude > best.sqrMagnitude)
                {
                    best = move;
                }
            }

            return new Vector2(Mathf.Clamp(best.x, -1f, 1f), Mathf.Clamp(best.y, -1f, 1f));
        }

        private bool AnySlotHeld(int slot)
        {
            for (int i = 0; i < sources.Length; i++)
            {
                if (IsHeld(sources[i], slot))
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsHeld(ControlSource source, int slot)
        {
            if (slot == 0)
            {
                return source.Slot0Held;
            }

            return source.Slot1Held;
        }
    }
}
