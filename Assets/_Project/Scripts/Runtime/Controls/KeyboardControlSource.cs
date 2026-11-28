using UnityEngine;

namespace MautKaKuva.Controls
{
    public sealed class KeyboardControlSource : ControlSource
    {
        public override Vector2 Move => new Vector2(Axis(KeyCode.D, KeyCode.RightArrow, KeyCode.A, KeyCode.LeftArrow), Axis(KeyCode.W, KeyCode.UpArrow, KeyCode.S, KeyCode.DownArrow));

        public override bool Slot0Held => IsDown(KeyCode.Space);

        public override bool Slot1Held => IsDown(KeyCode.LeftShift);

        private float Axis(KeyCode positiveA, KeyCode positiveB, KeyCode negativeA, KeyCode negativeB)
        {
            float value = 0f;

            if (IsDown(positiveA) || IsDown(positiveB))
            {
                value += 1f;
            }

            if (IsDown(negativeA) || IsDown(negativeB))
            {
                value -= 1f;
            }

            return value;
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
