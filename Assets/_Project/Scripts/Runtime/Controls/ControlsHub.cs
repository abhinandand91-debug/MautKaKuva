using UnityEngine;

namespace MautKaKuva.Controls
{
    public sealed class ControlsHub : MonoBehaviour, IPlayerControls
    {
        [SerializeField] private ControlSource[] sources;

        public Vector2 Move => StrongestMove();

        public bool Slot0Held => AnySlotHeld(0);

        public bool Slot1Held => AnySlotHeld(1);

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

            return Vector2.ClampMagnitude(best, 1f);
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
