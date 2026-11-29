using System;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.UI
{
    public sealed class LockButtonView : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image icon;
        [SerializeField] private Color idleColor = new Color(1f, 1f, 1f, 0.75f);
        [SerializeField] private Color lockedColor = new Color(1f, 0.3f, 0.25f, 1f);

        public event Action Clicked;

        private void Awake()
        {
            button.onClick.AddListener(OnClick);
        }

        public void SetLocked(bool locked)
        {
            icon.color = locked ? lockedColor : idleColor;
        }

        private void OnClick()
        {
            Clicked?.Invoke();
        }
    }
}
