using MautKaKuva.Flow;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MautKaKuva.UI
{
    public sealed class PauseController : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Button pauseButton;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button menuButton;

        private void Awake()
        {
            root.SetActive(false);
            pauseButton.onClick.AddListener(Pause);
            resumeButton.onClick.AddListener(Resume);
            restartButton.onClick.AddListener(Restart);
            menuButton.onClick.AddListener(LeaveToMenu);
        }

        private void OnDisable()
        {
            PauseState.Reset();
            Time.timeScale = 1f;
        }

        private void Update()
        {
            pauseButton.gameObject.SetActive(PauseState.MatchActive && !PauseState.IsPaused);

            if (!PauseState.MatchActive && PauseState.IsPaused)
            {
                Resume();
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                HandleBack();
            }
        }

        private void HandleBack()
        {
            if (PauseState.IsPaused)
            {
                Resume();
                return;
            }

            if (PauseState.MatchActive)
            {
                Pause();
                return;
            }

            LeaveToMenu();
        }

        public void Pause()
        {
            PauseState.IsPaused = true;
            Time.timeScale = 0f;
            root.SetActive(true);
        }

        public void Resume()
        {
            PauseState.IsPaused = false;
            Time.timeScale = 1f;
            root.SetActive(false);
        }

        private void Restart()
        {
            SceneLoader.Load(SceneManager.GetActiveScene().name);
        }

        private void LeaveToMenu()
        {
            SceneLoader.Load(SceneNames.Menu);
        }
    }
}
