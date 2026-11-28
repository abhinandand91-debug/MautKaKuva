using UnityEngine;
using UnityEngine.EventSystems;

namespace MautKaKuva.Controls
{
    public sealed class HoldButtonView : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public bool IsHeld { get; private set; }

        public void OnPointerDown(PointerEventData eventData)
        {
            IsHeld = true;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            IsHeld = false;
        }

        private void OnDisable()
        {
            IsHeld = false;
        }
    }
}
