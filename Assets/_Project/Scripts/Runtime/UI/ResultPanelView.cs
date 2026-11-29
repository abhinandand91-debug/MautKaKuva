using System;
using System.Collections;
using MautKaKuva.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.UI
{
    public sealed class ResultPanelView : MonoBehaviour
    {
        private const float StarDelay = 0.4f;
        private const float StarPopSeconds = 0.3f;

        [SerializeField] private GameObject root;
        [SerializeField] private Text titleText;
        [SerializeField] private Text killsText;
        [SerializeField] private Text timeText;
        [SerializeField] private Text livesText;
        [SerializeField] private Text coinsText;
        [SerializeField] private Image[] stars;
        [SerializeField] private Color litColor = new Color(1f, 0.82f, 0.2f);
        [SerializeField] private Color dimColor = new Color(0.25f, 0.25f, 0.28f);
        [SerializeField] private Button continueButton;

        public event Action ContinueClicked;

        private void Awake()
        {
            continueButton.onClick.AddListener(OnContinue);
        }

        public void Show(ResultStats stats, int coins)
        {
            titleText.text = stats.Won ? "LEVEL COMPLETE" : "YOU LOST";
            killsText.text = "KILLS   " + stats.Kills;
            timeText.text = "TIME   " + FormatTime(stats.Seconds);
            livesText.text = "LIVES   " + stats.LivesLeft + " / " + stats.MaxLives;
            coinsText.text = "COINS   +" + coins;
            root.SetActive(true);
            StopAllCoroutines();
            StartCoroutine(PopStars(stats.Stars));
        }

        public void Hide()
        {
            StopAllCoroutines();
            root.SetActive(false);
        }

        public static string FormatTime(float seconds)
        {
            int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return (total / 60) + ":" + (total % 60).ToString("D2");
        }

        private IEnumerator PopStars(int earned)
        {
            for (int i = 0; i < stars.Length; i++)
            {
                stars[i].color = dimColor;
                stars[i].rectTransform.localScale = Vector3.one;
            }

            for (int i = 0; i < earned && i < stars.Length; i++)
            {
                yield return new WaitForSecondsRealtime(StarDelay);
                yield return PopStar(stars[i]);
            }
        }

        private IEnumerator PopStar(Image star)
        {
            star.color = litColor;
            float age = 0f;

            while (age < StarPopSeconds)
            {
                age += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(age / StarPopSeconds);
                star.rectTransform.localScale = Vector3.one * (1f + Mathf.Sin(t * Mathf.PI) * 0.5f);
                yield return null;
            }

            star.rectTransform.localScale = Vector3.one;
        }

        private void OnContinue()
        {
            ContinueClicked?.Invoke();
        }
    }
}
