using System;
using MautKaKuva.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.UI
{
    public sealed class ModeCardView : MonoBehaviour
    {
        private const float EnterSeconds = 0.45f;
        private const float SlideDistance = 120f;

        [SerializeField] private Button button;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private RectTransform content;
        [SerializeField] private GameObject lockedOverlay;
        [SerializeField] private float enterDelay;

        private float age;

        public event Action Clicked;

        private void Awake()
        {
            button.onClick.AddListener(OnClick);
            Apply(0f);
        }

        private void Update()
        {
            age += Time.unscaledDeltaTime;
            float t = MathUtil.Fraction(age - enterDelay, EnterSeconds);
            Apply(t);

            if (t >= 1f)
            {
                enabled = false;
            }
        }

        public void SetLocked(bool locked)
        {
            lockedOverlay.SetActive(locked);
            button.interactable = !locked;
        }

        private void Apply(float t)
        {
            float eased = 1f - (1f - t) * (1f - t);
            group.alpha = eased;
            content.anchoredPosition = new Vector2(0f, -SlideDistance * (1f - eased));
        }

        private void OnClick()
        {
            Clicked?.Invoke();
        }
    }
}
