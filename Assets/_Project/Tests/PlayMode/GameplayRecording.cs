using System.Collections;
using System.IO;
using System.Reflection;
using MautKaKuva.Ai;
using MautKaKuva.Presentation;
using MautKaKuva.Simulation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace MautKaKuva.Tests
{
    public sealed class GameplayRecording
    {
        private const int Width = 1280;
        private const int Height = 720;
        private const int Fps = 30;
        private const BindingFlags Any = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;

        private string folder;
        private int frame;

        private static object Field(object owner, string name)
        {
            return owner.GetType().GetField(name, Any).GetValue(owner);
        }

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

        private IEnumerator Record(float seconds)
        {
            int count = Mathf.RoundToInt(seconds * Fps);

            for (int i = 0; i < count; i++)
            {
                yield return null;
                SaveFrame();
            }
        }

        private void SaveFrame()
        {
            Camera camera = Camera.main;
            Canvas[] canvases = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            RenderTexture target = RenderTexture.GetTemporary(Width, Height, 24);
            SetCanvasMode(canvases, camera, RenderMode.ScreenSpaceCamera);
            camera.targetTexture = target;
            camera.Render();
            camera.targetTexture = null;
            SetCanvasMode(canvases, camera, RenderMode.ScreenSpaceOverlay);
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = target;
            Texture2D texture = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
            texture.Apply();
            File.WriteAllBytes(Path.Combine(folder, "f" + frame.ToString("D5") + ".jpg"), texture.EncodeToJPG(92));
            frame++;
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(target);
            Object.Destroy(texture);
        }

        private static void SetCanvasMode(Canvas[] canvases, Camera camera, RenderMode mode)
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

        private static InputSystem FindInput(MatchSimulation match)
        {
            ISimulationSystem[] systems = (ISimulationSystem[])Field(match, "systems");
            return (InputSystem)systems[0];
        }

        private static MatchSimulation FootballMatch()
        {
            object bootstrap = Object.FindFirstObjectByType<MautKaKuva.Flow.FootballBootstrap>();
            object states = Field(bootstrap, "states");
            object playing = states.GetType().GetProperty("Playing").GetValue(states);
            object session = Field(playing, "session");
            return (MatchSimulation)session.GetType().GetProperty("Match").GetValue(session);
        }

        private static void Autopilot(MatchSimulation match)
        {
            InputSystem input = FindInput(match);
            input.Register(match.Context.PlayerCarId, new FootballAiInputSource(new System.Random(7), AiTuning.FromDifficulty(0.7f)));
        }

        private bool Prepare()
        {
            folder = System.Environment.GetEnvironmentVariable("MKK_VIDEO_DIR");

            if (string.IsNullOrEmpty(folder))
            {
                Assert.Ignore("MKK_VIDEO_DIR not set");
                return false;
            }

            Directory.CreateDirectory(folder);
            frame = 0;
            return true;
        }

        [UnityTest]
        public IEnumerator RecordFootball()
        {
            if (!Prepare())
            {
                yield break;
            }

            Time.captureFramerate = Fps;
            SceneManager.LoadScene("Football");
            yield return null;
            yield return null;
            yield return Record(1.5f);
            FindButton("StartButton").onClick.Invoke();
            yield return null;
            Autopilot(FootballMatch());
            yield return Record(32f);
            Time.captureFramerate = 0;
            Assert.Greater(frame, 100);
        }

        [UnityTest]
        public IEnumerator RecordWellOfDeath()
        {
            if (!Prepare())
            {
                yield break;
            }

            Time.captureFramerate = Fps;
            SceneManager.LoadScene("Gameplay");
            yield return null;
            yield return null;
            yield return Record(1.5f);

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
            yield return Record(1f);
            FindButton("StartButton").onClick.Invoke();
            yield return null;
            object bootstrap = Object.FindFirstObjectByType<MautKaKuva.Flow.GameBootstrap>();
            object states = Field(bootstrap, "states");
            object playing = states.GetType().GetProperty("Playing").GetValue(states);
            object session = Field(playing, "session");
            MatchSimulation match = (MatchSimulation)session.GetType().GetProperty("Match").GetValue(session);
            FindInput(match).Register(match.Context.PlayerCarId, new EnemyAiInputSource(new System.Random(11), 0.8f));
            yield return Record(30f);
            Time.captureFramerate = 0;
            Assert.Greater(frame, 100);
        }
    }
}
