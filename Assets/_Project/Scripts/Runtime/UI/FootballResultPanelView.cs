using System;
using MautKaKuva.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.UI
{
    public sealed class FootballResultPanelView : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Text titleText;
        [SerializeField] private Text detailText;
        [SerializeField] private Button rematchButton;
        [SerializeField] private Button menuButton;

        public event Action RematchClicked;
        public event Action MenuClicked;

        private void Awake()
        {
            rematchButton.onClick.AddListener(() => RematchClicked?.Invoke());
            menuButton.onClick.AddListener(() => MenuClicked?.Invoke());
        }

        public void Show(MatchResult result, int blue, int orange)
        {
            titleText.text = TitleFor(result);
            detailText.text = "BLUE " + blue + "  -  " + orange + " ORANGE";
            root.SetActive(true);
        }

        public void Hide()
        {
            root.SetActive(false);
        }

        private static string TitleFor(MatchResult result)
        {
            switch (result)
            {
                case MatchResult.Won:
                    return "YOU WIN!";
                case MatchResult.Lost:
                    return "YOU LOSE";
                default:
                    return "DRAW";
            }
        }
    }
}
