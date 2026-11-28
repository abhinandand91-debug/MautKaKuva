using System;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.UI
{
    public sealed class ResultPanelView : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Text titleText;
        [SerializeField] private Text detailText;
        [SerializeField] private Button continueButton;

        public event Action ContinueClicked;

        private void Awake()
        {
            continueButton.onClick.AddListener(OnContinue);
        }

        public void Show(bool won, int kills)
        {
            titleText.text = won ? "LEVEL COMPLETE" : "YOU LOST";
            detailText.text = "Kills: " + kills;
            root.SetActive(true);
        }

        public void Hide()
        {
            root.SetActive(false);
        }

        private void OnContinue()
        {
            ContinueClicked?.Invoke();
        }
    }
}
