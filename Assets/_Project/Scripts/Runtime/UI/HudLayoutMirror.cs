using MautKaKuva.Controls;
using UnityEngine;

namespace MautKaKuva.UI
{
    public sealed class HudLayoutMirror : MonoBehaviour
    {
        [SerializeField] private RectTransform[] rects;
        [SerializeField] private JoystickView joystick;

        private IControlPreferences preferences;
        private bool mirrored;

        private void OnDestroy()
        {
            if (preferences != null)
            {
                preferences.Changed -= Apply;
            }
        }

        public void Bind(IControlPreferences value)
        {
            preferences = value;
            preferences.Changed += Apply;
            Apply();
        }

        private void Apply()
        {
            if (preferences.LeftHanded == mirrored)
            {
                return;
            }

            mirrored = preferences.LeftHanded;

            for (int i = 0; i < rects.Length; i++)
            {
                Flip(rects[i]);
            }

            joystick.SetMirrored(mirrored);
        }

        private void Flip(RectTransform rect)
        {
            Vector2 min = rect.anchorMin;
            Vector2 max = rect.anchorMax;
            rect.anchorMin = new Vector2(1f - min.x, min.y);
            rect.anchorMax = new Vector2(1f - max.x, max.y);
            rect.pivot = new Vector2(1f - rect.pivot.x, rect.pivot.y);
            rect.anchoredPosition = new Vector2(-rect.anchoredPosition.x, rect.anchoredPosition.y);
        }
    }
}
