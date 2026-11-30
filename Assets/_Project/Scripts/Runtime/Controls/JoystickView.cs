using MautKaKuva.Data;
using MautKaKuva.Utils;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MautKaKuva.Controls
{
    public sealed class JoystickView : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        private const int NoPointer = int.MinValue;
        private const float IdleKnobScale = 0.85f;

        [SerializeField] private ControlSettingsData settings;
        [SerializeField] private HapticsPlayer haptics;
        [SerializeField] private RectTransform zone;
        [SerializeField] private RectTransform visualSpace;
        [SerializeField] private RectTransform ring;
        [SerializeField] private RectTransform knob;
        [SerializeField] private CanvasGroup visualGroup;
        [SerializeField] private Vector2 restOffset = new Vector2(260f, 260f);

        private readonly Vector3[] corners = new Vector3[4];
        private int pointerId = NoPointer;
        private Vector2 ringCenter;
        private Vector2 knobOffset;
        private float alpha;
        private float knobScale = IdleKnobScale;
        private bool hintVisible = true;
        private bool placed;
        private bool mirrored;
        private Vector2 appliedRing;
        private Vector2 appliedKnob;
        private float appliedScale;
        private float appliedAlpha = -1f;

        public Vector2 Value { get; private set; }

        public bool IsEngaged => pointerId != NoPointer;

        private float IdleAlpha => hintVisible ? settings.IdleAlpha : 0f;

        private void OnDisable()
        {
            Release();
        }

        private void Update()
        {
            PlaceOnFirstFrame();
            AnimateVisuals(Time.unscaledDeltaTime);
            ApplyVisuals();
        }

        public void SetMirrored(bool value)
        {
            if (mirrored == value)
            {
                return;
            }

            mirrored = value;

            if (placed && !IsEngaged)
            {
                ringCenter = RestPosition();
            }
        }

        public void SetHintVisible(bool visible)
        {
            hintVisible = visible;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (IsEngaged)
            {
                return;
            }

            pointerId = eventData.pointerId;
            ringCenter = settings.FixedBase ? RestPosition() : ClampToZone(ToVisual(eventData));
            knobOffset = Vector2.zero;
            Value = Vector2.zero;
            haptics.Pulse(HapticKind.Tick);
            UpdateStick(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId != pointerId)
            {
                return;
            }

            UpdateStick(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != pointerId)
            {
                return;
            }

            Release();
        }

        private void Release()
        {
            pointerId = NoPointer;
            Value = Vector2.zero;
        }

        private void UpdateStick(PointerEventData eventData)
        {
            Vector2 finger = ToVisual(eventData);
            FollowFinger(finger);
            knobOffset = Vector2.ClampMagnitude(finger - ringCenter, settings.StickRadius);
            Value = knobOffset / settings.StickRadius;
        }

        private void FollowFinger(Vector2 finger)
        {
            if (!settings.RingFollowsFinger)
            {
                return;
            }

            Vector2 offset = finger - ringCenter;
            float excess = offset.magnitude - settings.StickRadius;

            if (excess > 0f)
            {
                ringCenter = ClampToZone(ringCenter + offset.normalized * excess);
            }
        }

        private void AnimateVisuals(float deltaTime)
        {
            AnimateAlpha(deltaTime);
            AnimateKnobScale(deltaTime);

            if (IsEngaged)
            {
                return;
            }

            knobOffset = Vector2.Lerp(knobOffset, Vector2.zero, 1f - Mathf.Exp(-settings.ReturnSharpness * deltaTime));
            ringCenter = Vector2.Lerp(ringCenter, RestPosition(), 1f - Mathf.Exp(-settings.ReturnSharpness * deltaTime));
        }

        private void AnimateAlpha(float deltaTime)
        {
            float target = IdleAlpha;

            if (IsEngaged)
            {
                target = settings.ActiveAlpha;
            }

            alpha = MathUtil.ExpApproach(alpha, target, settings.FadeSharpness, deltaTime);
        }

        private void AnimateKnobScale(float deltaTime)
        {
            float target = IdleKnobScale;

            if (IsEngaged)
            {
                target = 1f;
            }

            knobScale = MathUtil.ExpApproach(knobScale, target, settings.FadeSharpness, deltaTime);
        }

        private void PlaceOnFirstFrame()
        {
            if (placed)
            {
                return;
            }

            placed = true;
            ringCenter = RestPosition();
            alpha = IdleAlpha;
        }

        private void ApplyVisuals()
        {
            ApplyPositions();
            ApplyLook();
        }

        private void ApplyPositions()
        {
            Vector2 knobPosition = ringCenter + knobOffset;

            if (ringCenter == appliedRing && knobPosition == appliedKnob)
            {
                return;
            }

            appliedRing = ringCenter;
            appliedKnob = knobPosition;
            ring.anchoredPosition = ringCenter;
            knob.anchoredPosition = knobPosition;
        }

        private void ApplyLook()
        {
            if (knobScale != appliedScale)
            {
                appliedScale = knobScale;
                knob.localScale = new Vector3(knobScale, knobScale, 1f);
            }

            if (alpha != appliedAlpha)
            {
                appliedAlpha = alpha;
                visualGroup.alpha = alpha;
            }
        }

        private Vector2 RestPosition()
        {
            Rect rect = visualSpace.rect;

            if (mirrored)
            {
                return new Vector2(rect.xMax - restOffset.x, rect.yMin + restOffset.y);
            }

            return rect.min + restOffset;
        }

        private Vector2 ToVisual(PointerEventData eventData)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(visualSpace, eventData.position, eventData.pressEventCamera, out Vector2 local);
            return local;
        }

        private Vector2 ClampToZone(Vector2 point)
        {
            zone.GetWorldCorners(corners);
            Vector2 min = visualSpace.InverseTransformPoint(corners[0]);
            Vector2 max = visualSpace.InverseTransformPoint(corners[2]);
            float margin = ring.rect.width * 0.5f;
            float x = Mathf.Clamp(point.x, min.x + margin, max.x - margin);
            float y = Mathf.Clamp(point.y, min.y + margin, max.y - margin);
            return new Vector2(x, y);
        }
    }
}
