using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MautKaKuva.Flow
{
    public sealed class BootLoader : MonoBehaviour
    {
        private const float BarSpeed = 0.9f;
        private const float TipSeconds = 2.2f;
        private const float SpinnerDegreesPerSecond = 220f;
        private const float FadeSeconds = 0.35f;

        [SerializeField] private Image barFill;
        [SerializeField] private Text percentText;
        [SerializeField] private Text tipText;
        [SerializeField] private CanvasGroup fade;
        [SerializeField] private RectTransform spinner;
        [SerializeField] private string nextScene = SceneNames.Menu;
        [SerializeField] private float minSeconds = 2.6f;
        [SerializeField] private string[] tips;

        private IEnumerator Start()
        {
            MautKaKuva.Quality.GraphicsQuality.Apply();
            AsyncOperation operation = SceneManager.LoadSceneAsync(nextScene);
            operation.allowSceneActivation = false;
            yield return RunBar(operation);
            yield return FadeOut();
            operation.allowSceneActivation = true;
        }

        private IEnumerator RunBar(AsyncOperation operation)
        {
            float elapsed = 0f;
            float shown = 0f;
            float tipTimer = TipSeconds;
            int tipIndex = Random.Range(0, tips.Length);
            ShowTip(tipIndex);

            while (!LoadProgress.IsFinished(shown, operation.progress))
            {
                elapsed += Time.unscaledDeltaTime;
                float target = LoadProgress.Target(operation.progress, elapsed, minSeconds);
                shown = Mathf.MoveTowards(shown, target, BarSpeed * Time.unscaledDeltaTime);
                ShowProgress(shown);
                tipTimer -= Time.unscaledDeltaTime;

                if (tipTimer <= 0f)
                {
                    tipTimer = TipSeconds;
                    tipIndex = (tipIndex + 1) % tips.Length;
                    ShowTip(tipIndex);
                }

                yield return null;
            }

            ShowProgress(1f);
        }

        private IEnumerator FadeOut()
        {
            float time = 0f;

            while (time < FadeSeconds)
            {
                time += Time.unscaledDeltaTime;
                fade.alpha = 1f - Mathf.Clamp01(time / FadeSeconds);
                yield return null;
            }
        }

        private void ShowProgress(float value)
        {
            barFill.fillAmount = value;
            percentText.text = Mathf.RoundToInt(value * 100f) + "%";
            spinner.Rotate(0f, 0f, -SpinnerDegreesPerSecond * Time.unscaledDeltaTime);
        }

        private void ShowTip(int index)
        {
            tipText.text = "TIP: " + tips[index];
        }
    }
}
