using MautKaKuva.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.UI
{
    public sealed class HintView : MonoBehaviour, IHintDisplay
    {
        private const float FadeIn = 0.2f;
        private const float FadeOut = 0.5f;

        [SerializeField] private CanvasGroup group;
        [SerializeField] private Text label;

        private float duration;
        private float age;
        private float appliedAlpha = -1f;

        private void Awake()
        {
            SetAlpha(0f);
            enabled = false;
        }

        public void Show(string text, float seconds)
        {
            label.text = text;
            duration = seconds;
            age = 0f;
            enabled = true;
        }

        public void Hide()
        {
            SetAlpha(0f);
            enabled = false;
        }

        private void Update()
        {
            age += Time.unscaledDeltaTime;

            if (age >= duration)
            {
                Hide();
                return;
            }

            SetAlpha(CurrentAlpha());
        }

        private float CurrentAlpha()
        {
            float fadeIn = MathUtil.Fraction(age, FadeIn);
            float fadeOut = MathUtil.Fraction(duration - age, FadeOut);
            return Mathf.Min(fadeIn, fadeOut);
        }

        private void SetAlpha(float alpha)
        {
            if (Mathf.Approximately(alpha, appliedAlpha))
            {
                return;
            }

            appliedAlpha = alpha;
            group.alpha = alpha;
        }
    }
}
