using System.Collections;
using System.IO;
using MautKaKuva.Presentation;
using MautKaKuva.Simulation;
using MautKaKuva.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace MautKaKuva.Tests
{
    public sealed class FeatureShots
    {
        private static Button FindButton(string name)
        {
            foreach (Button button in Object.FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (button.name == name)
                {
                    return button;
                }
            }

            return null;
        }

        private static void Shot(string name)
        {
            string folder = System.Environment.GetEnvironmentVariable("MKK_SHOT_DIR");

            if (string.IsNullOrEmpty(folder))
            {
                return;
            }

            Camera camera = Camera.main;
            RenderTexture target = RenderTexture.GetTemporary(1280, 720, 24);
            Canvas[] canvases = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            SetMode(canvases, camera, RenderMode.ScreenSpaceCamera);
            camera.targetTexture = target;
            camera.Render();
            camera.targetTexture = null;
            SetMode(canvases, camera, RenderMode.ScreenSpaceOverlay);
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = target;
            Texture2D texture = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            texture.Apply();
            File.WriteAllBytes(Path.Combine(folder, name + ".png"), texture.EncodeToPNG());
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(target);
            Object.Destroy(texture);
        }

        private static void SetMode(Canvas[] canvases, Camera camera, RenderMode mode)
        {
            foreach (Canvas canvas in canvases)
            {
                if (canvas.renderMode == RenderMode.WorldSpace)
                {
                    continue;
                }

                canvas.renderMode = mode;
                canvas.worldCamera = camera;
                canvas.planeDistance = 1f;
            }
        }

        [UnityTest]
        public IEnumerator WellOfDeathFeatures()
        {
            PlayerPrefs.DeleteKey("mkk.look.color");
            PlayerPrefs.DeleteKey("mkk.look.sticker");
            SceneManager.LoadScene("Boot");
            yield return new WaitForSeconds(1.4f);
            Shot("f1_boot");
            SceneManager.LoadScene("Gameplay");
            yield return null;
            yield return null;
            FindButton("GarageButton").onClick.Invoke();
            yield return null;
            FindButton("Color3").onClick.Invoke();
            FindButton("Sticker2").onClick.Invoke();
            yield return null;
            Shot("f2_garage");
            FindButton("GarageDoneButton").onClick.Invoke();
            int picked = 0;

            foreach (Button button in Object.FindObjectsByType<Button>(FindObjectsSortMode.None))
            {
                if (button.transform.parent != null && button.transform.parent.name == "WeaponList" && picked < 2)
                {
                    button.onClick.Invoke();
                    picked++;
                }
            }

            yield return null;
            FindButton("StartButton").onClick.Invoke();
            yield return new WaitForSeconds(3f);
            Shot("f3_play_minimap");
            FindButton("LockButton").onClick.Invoke();
            yield return new WaitForSeconds(0.5f);
            Shot("f4_locked");
            FindButton("CameraButton").onClick.Invoke();
            yield return new WaitForSeconds(0.8f);
            Shot("f5_chase_close");
            FindButton("CameraButton").onClick.Invoke();
            yield return new WaitForSeconds(0.8f);
            Shot("f6_hood");
            ResultPanelView result = Object.FindFirstObjectByType<ResultPanelView>(FindObjectsInactive.Include);
            result.Show(new ResultStats(true, 3, 95f, 3, 3), 220);
            yield return new WaitForSecondsRealtime(1.6f);
            Shot("f7_result");
            Assert.IsNotNull(Object.FindFirstObjectByType<MatchPresenter>().PlayerView);
        }

        [UnityTest]
        public IEnumerator FootballMinimap()
        {
            SceneManager.LoadScene("Football");
            yield return null;
            yield return null;
            FindButton("StartButton").onClick.Invoke();
            yield return new WaitForSeconds(6f);
            Shot("f8_football_minimap");
            Assert.IsNotNull(Object.FindFirstObjectByType<MatchPresenter>().PlayerView);
        }
    }
}
