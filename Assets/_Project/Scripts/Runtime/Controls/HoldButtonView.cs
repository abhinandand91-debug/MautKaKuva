using MautKaKuva.Utils;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MautKaKuva.Controls
{
    public sealed class HoldButtonView : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        private const float PressedScale = 0.9f;
        private const float AnimationSharpness = 24f;
        private const float SettleDistance = 0.001f;

        [SerializeField] private HapticsPlayer haptics;
        [SerializeField] private Image face;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private RectTransform visual;
        [SerializeField] private Color idleColor = new Color(0.9f, 0.45f, 0.1f, 0.8f);
        [SerializeField] private Color pressedColor = new Color(1f, 0.75f, 0.35f, 1f);
        [SerializeField] private float hiddenAlpha = 0.25f;

        private float press;
        private float shown = 1f;
        private float shownTarget = 1f;

        public bool IsHeld { get; private set; }

        private void Update()
        {
            AnimatePress(Time.unscaledDeltaTime);
            AnimateShown(Time.unscaledDeltaTime);
        }

        private void OnDisable()
        {
            IsHeld = false;
        }

        public void SetHintVisible(bool visible)
        {
            shownTarget = visible ? 1f : hiddenAlpha;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            IsHeld = true;
            haptics.Pulse(HapticKind.Light);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            IsHeld = false;
        }

        private void AnimatePress(float deltaTime)
        {
            float target = IsHeld ? 1f : 0f;

            if (press == target)
            {
                return;
            }

            press = MathUtil.ExpApproach(press, target, AnimationSharpness, deltaTime);

            if (Mathf.Abs(press - target) < SettleDistance)
            {
                press = target;
            }

            float scale = Mathf.Lerp(1f, PressedScale, press);
            visual.localScale = new Vector3(scale, scale, 1f);
            face.color = Color.Lerp(idleColor, pressedColor, press);
        }

        private void AnimateShown(float deltaTime)
        {
            if (shown == shownTarget)
            {
                return;
            }

            shown = MathUtil.ExpApproach(shown, shownTarget, AnimationSharpness, deltaTime);

            if (Mathf.Abs(shown - shownTarget) < SettleDistance)
            {
                shown = shownTarget;
            }

            group.alpha = shown;
        }
    }
}
