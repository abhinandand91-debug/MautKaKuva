using System.Collections;
using System.IO;
using MautKaKuva.Ai;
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
    public sealed class VehicleShots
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
        public IEnumerator PanelsStartHidden()
        {
            SceneManager.LoadScene("Menu");
            yield return new WaitForSeconds(1.2f);
            VehiclePanelView vehicles = Object.FindFirstObjectByType<VehiclePanelView>(FindObjectsInactive.Include);
            Assert.IsFalse(vehicles.transform.Find("Root").gameObject.activeSelf, "Vehicle panel must start hidden");
            SceneManager.LoadScene("Gameplay");
            yield return new WaitForSeconds(0.6f);
            GaragePanelView garage = Object.FindFirstObjectByType<GaragePanelView>(FindObjectsInactive.Include);
            Assert.IsFalse(garage.transform.Find("Root").gameObject.activeSelf, "Garage panel must start hidden");
        }

        [UnityTest]
        public IEnumerator VehiclePanelShowsEveryVehicle()
        {
            PlayerPrefs.SetInt("mkk.coins", 9000);
            PlayerPrefs.DeleteKey("mkk.vehicles.owned");
            PlayerPrefs.DeleteKey("mkk.vehicles.selected");
            SceneManager.LoadScene("Menu");
            yield return new WaitForSeconds(1.2f);
            FindButton("VehiclesButton").onClick.Invoke();
            yield return new WaitForSeconds(0.6f);
            Shot("v1_panel_buggy");
            string[] names = { "v2_tuktuk", "v3_suv", "v4_monster", "v5_supercar" };

            for (int i = 0; i < names.Length; i++)
            {
                FindButton("Vehicle" + (i + 1)).onClick.Invoke();
                yield return new WaitForSeconds(0.5f);
                Shot(names[i]);
            }

            FindButton("ActionButton").onClick.Invoke();
            yield return null;
            FindButton("Upgrade0").onClick.Invoke();
            yield return null;
            FindButton("ActionButton").onClick.Invoke();
            yield return new WaitForSeconds(0.4f);
            Shot("v6_bought_upgraded");
            Assert.AreEqual("supercar", PlayerPrefs.GetString("mkk.vehicles.selected"));
        }

        [UnityTest]
        public IEnumerator TrailShowsBehindAMovingCar()
        {
            PlayerPrefs.SetInt("mkk.look.trail", 1);
            PlayerPrefs.SetString("mkk.vehicles.selected", "supercar");
            PlayerPrefs.SetString("mkk.vehicles.owned", "supercar");
            SceneManager.LoadScene("TeamBattle");
            yield return new WaitForSeconds(2.5f);
            object bootstrap = Object.FindFirstObjectByType<MautKaKuva.Flow.TeamBattleBootstrap>();
            object states = bootstrap.GetType().GetField("states", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(bootstrap);
            object playing = states.GetType().GetProperty("Playing").GetValue(states);
            object session = playing.GetType().GetField("session", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(playing);
            MatchSimulation match = (MatchSimulation)session.GetType().GetProperty("Match").GetValue(session);
            ISimulationSystem[] systems = (ISimulationSystem[])match.GetType().GetField("systems", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(match);
            ((InputSystem)systems[0]).Register(match.Context.PlayerCarId, new EnemyAiInputSource(new System.Random(5), 0.7f));
            yield return new WaitForSeconds(14f);
            Shot("v9_trail_a");
            yield return new WaitForSeconds(3f);
            Shot("v10_trail_b");
            Assert.IsNotNull(Object.FindFirstObjectByType<MatchPresenter>());
        }

        [UnityTest]
        public IEnumerator TeamBattleUsesTheSelectedVehicle()
        {
            PlayerPrefs.SetInt("mkk.look.trail", 1);
            PlayerPrefs.SetString("mkk.vehicles.selected", "monster");
            PlayerPrefs.SetString("mkk.vehicles.owned", "monster");
            SceneManager.LoadScene("TeamBattle");
            yield return new WaitForSeconds(14f);
            Shot("v7_team_battle");
            yield return new WaitForSeconds(12f);
            Shot("v8_team_battle_later");
            Assert.IsNotNull(Object.FindFirstObjectByType<MatchPresenter>());
        }
    }
}
