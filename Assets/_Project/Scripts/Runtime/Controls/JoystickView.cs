using UnityEngine;
using UnityEngine.EventSystems;

namespace MautKaKuva.Controls
{
    public sealed class JoystickView : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform baseRect;
        [SerializeField] private RectTransform knob;
        [SerializeField] private float radius = 110f;

        private Vector2 knobHome;

        public Vector2 Value { get; private set; }

        private void Awake()
        {
            knobHome = knob.anchoredPosition;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            UpdateValue(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            UpdateValue(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Value = Vector2.zero;
            knob.anchoredPosition = knobHome;
        }

        private void UpdateValue(PointerEventData eventData)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(baseRect, eventData.position, eventData.pressEventCamera, out Vector2 local);
            Value = Vector2.ClampMagnitude(local / radius, 1f);
            knob.anchoredPosition = knobHome + Value * radius;
        }
    }
}
