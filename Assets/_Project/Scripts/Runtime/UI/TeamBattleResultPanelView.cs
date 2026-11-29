using System;
using MautKaKuva.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.UI
{
    public sealed class TeamBattleResultPanelView : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Text titleText;
        [SerializeField] private Text scoreText;
        [SerializeField] private Text statsText;
        [SerializeField] private Button rematchButton;
        [SerializeField] private Button menuButton;

        public event Action RematchClicked;
        public event Action MenuClicked;

        private void Awake()
        {
            rematchButton.onClick.AddListener(() => RematchClicked?.Invoke());
            menuButton.onClick.AddListener(() => MenuClicked?.Invoke());
        }

        public void Show(MatchResult result, TeamBattleState state, int coins)
        {
            titleText.text = TitleFor(result);
            scoreText.text = "BLUE " + state.BlueScore + "   -   " + state.RedScore + " RED";
            statsText.text = "ELIMINATIONS   " + state.BlueEliminations + "  -  " + state.RedEliminations + "      COINS  +" + coins;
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
                    return "VICTORY";
                case MatchResult.Lost:
                    return "DEFEAT";
                default:
                    return "DRAW";
            }
        }
    }
}
