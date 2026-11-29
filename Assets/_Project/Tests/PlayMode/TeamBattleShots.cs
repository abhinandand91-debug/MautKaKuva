using System.Collections;
using System.IO;
using MautKaKuva.Presentation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace MautKaKuva.Tests
{
    public sealed class TeamBattleShots
    {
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
        public IEnumerator TeamBattleStartsAndPlays()
        {
            SceneManager.LoadScene("Menu");
            yield return new WaitForSeconds(1.5f);
            Shot("t1_menu");
            SceneManager.LoadScene("TeamBattle");
            yield return new WaitForSeconds(2f);
            Shot("t2_prep");
            yield return new WaitForSeconds(11.5f);
            Shot("t3_countdown");
            yield return new WaitForSeconds(15f);
            Shot("t4_fighting");
            yield return new WaitForSeconds(20f);
            Shot("t5_later");
            Assert.IsNotNull(Object.FindFirstObjectByType<MatchPresenter>());
        }
    }
}
