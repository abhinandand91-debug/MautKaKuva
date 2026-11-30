using System;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.UI
{
    public sealed class QuitPanelView : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Button yesButton;
        [SerializeField] private Button noButton;

        public bool IsOpen => root.activeSelf;

        public event Action Confirmed;

        private void Awake()
        {
            root.SetActive(false);
            yesButton.onClick.AddListener(() => Confirmed?.Invoke());
            noButton.onClick.AddListener(Hide);
        }

        public void Show()
        {
            root.SetActive(true);
        }

        public void Hide()
        {
            root.SetActive(false);
        }
    }
}
