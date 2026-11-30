using UnityEngine;
using UnityEngine.SceneManagement;

namespace MautKaKuva.Flow
{
    public static class SceneLoader
    {
        public static bool Exists(string sceneName)
        {
            return Application.CanStreamedLevelBeLoaded(sceneName);
        }

        public static void Load(string sceneName)
        {
            PauseState.Reset();
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }
    }
}
