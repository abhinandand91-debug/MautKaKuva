using System.Collections;
using System.IO;
using MautKaKuva.Controls;
using MautKaKuva.Presentation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace MautKaKuva.Tests
{
    public sealed class GameplaySmokeTests
    {
        private static Button FindButton(string name)
        {
            foreach (Button button in Object.FindObjectsByType<Button>(FindObjectsSortMode.None))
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
            SetCanvasMode(canvases, camera, RenderMode.ScreenSpaceCamera);
            camera.targetTexture = target;
            camera.Render();
            camera.targetTexture = null;
            SetCanvasMode(canvases, camera, RenderMode.ScreenSpaceOverlay);
            SaveTexture(target, Path.Combine(folder, name + ".png"));
            RenderTexture.ReleaseTemporary(target);
        }

        private static void SetCanvasMode(Canvas[] canvases, Camera camera, RenderMode mode)
        {
            foreach (Canvas canvas in canvases)
            {
                canvas.renderMode = mode;
                canvas.worldCamera = camera;
                canvas.planeDistance = 1f;
            }
        }

        private static void SaveTexture(RenderTexture source, string path)
        {
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = source;
            Texture2D texture = new Texture2D(source.width, source.height, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);
            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            RenderTexture.active = previous;
            Object.Destroy(texture);
        }

        private static void ForgetHints()
        {
            PlayerPrefs.DeleteKey("mkk.hint.frozen");
            PlayerPrefs.DeleteKey("mkk.hint.tow");
            PlayerPrefs.DeleteKey("mkk.hint.escaped");
        }

        private static IEnumerator ShowFeelEffects()
        {
            MatchPresenter presenter = Object.FindFirstObjectByType<MatchPresenter>();
            System.Reflection.FieldInfo field = typeof(MatchPresenter).GetField("context", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            MautKaKuva.Simulation.MatchContext context = (MautKaKuva.Simulation.MatchContext)field.GetValue(presenter);
            MautKaKuva.Simulation.CarState player = context.Player;
            context.Damage.Apply(player, 22f, -1);
            yield return new WaitForSeconds(0.25f);
            Shot("5_feel");
        }

        private static IEnumerator ShowFrozenEnemy()
        {
            CarView enemy = FindEnemyView();

            if (enemy == null)
            {
                yield break;
            }

            enemy.State.Health = 1f;
            yield return new WaitForSeconds(0.6f);
            Vector3 focus = enemy.transform.position;
            Camera.main.transform.position = focus + new Vector3(0f, 9f, -7f);
            Camera.main.transform.LookAt(focus);
            Shot("4_frozen");
        }

        private static CarView FindEnemyView()
        {
            foreach (CarView view in Object.FindObjectsByType<CarView>(FindObjectsSortMode.None))
            {
                if (view.State != null && view.State.Team == MautKaKuva.Simulation.CarTeam.Enemy)
                {
                    return view;
                }
            }

            return null;
        }

        [UnityTest]
        public IEnumerator BootThenMenuShowsScreens()
        {
            SceneManager.LoadScene("Boot");
            yield return new WaitForSeconds(1.4f);
            Shot("6_boot");
            yield return new WaitForSeconds(4.5f);
            Shot("7_menu");
            Assert.IsNotNull(FindButton("SettingsButton"));
        }

        [UnityTest]
        public IEnumerator FootballSceneSetupAndKickoff()
        {
            SceneManager.LoadScene("Football");
            yield return null;
            yield return null;
            Shot("8_football_setup");
            FindButton("StartButton").onClick.Invoke();
            yield return new WaitForSeconds(1.2f);
            Shot("9_football_countdown");
            yield return new WaitForSeconds(5f);
            Shot("10_football_play");
            Assert.IsNotNull(Object.FindFirstObjectByType<MatchPresenter>().PlayerView);
        }

        [UnityTest]
        public IEnumerator LoadoutThenPlayShowsCars()
        {
            ForgetHints();
            SceneManager.LoadScene("Gameplay");
            yield return null;
            yield return null;
            Shot("1_loadout");

            Button[] items = Object.FindObjectsByType<Button>(FindObjectsSortMode.None);
            int picked = 0;

            foreach (Button button in items)
            {
                if (button.transform.parent != null && button.transform.parent.name == "WeaponList" && picked < 2)
                {
                    button.onClick.Invoke();
                    picked++;
                }
            }

            yield return null;
            FindButton("StartButton").onClick.Invoke();
            yield return new WaitForSeconds(1.5f);
            Shot("2_play");

            FindButton("CameraButton").onClick.Invoke();
            yield return new WaitForSeconds(0.8f);
            Shot("3_topdown");

            yield return ShowFeelEffects();
            yield return ShowFrozenEnemy();

            MatchPresenter presenter = Object.FindFirstObjectByType<MatchPresenter>();
            Assert.IsNotNull(presenter.PlayerView);
        }
    }
}
