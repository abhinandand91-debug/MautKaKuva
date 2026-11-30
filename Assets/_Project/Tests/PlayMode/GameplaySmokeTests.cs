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

        private static IEnumerator ShowTurnArrow()
        {
            MatchPresenter presenter = Object.FindFirstObjectByType<MatchPresenter>();
            System.Reflection.FieldInfo field = typeof(MatchPresenter).GetField("context", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            MautKaKuva.Simulation.MatchContext context = (MautKaKuva.Simulation.MatchContext)field.GetValue(presenter);
            MautKaKuva.Simulation.CarState player = context.Player;

            for (int i = 0; i < 40; i++)
            {
                player.Velocity = MautKaKuva.Utils.AngleUtil.Forward(player.Heading) * 8f;
                player.Speed = 8f;
                player.AppliedSteer = 0.7f;
                yield return new WaitForFixedUpdate();
            }

            Shot("2b_turn_arrow");
            player.Input = new MautKaKuva.Simulation.CarInput();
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
            Assert.AreEqual("MenuToolkit", SceneManager.GetActiveScene().name);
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
            yield return ShowTurnArrow();

            Assert.IsNull(FindButton("CameraButton"), "camera button is hidden while the camera is locked");
            yield return new WaitForSeconds(0.8f);
            Shot("3_locked_chase");

            yield return ShowFeelEffects();
            yield return ShowFrozenEnemy();

            MatchPresenter presenter = Object.FindFirstObjectByType<MatchPresenter>();
            Assert.IsNotNull(presenter.PlayerView);
        }

        [UnityTest]
        public IEnumerator PauseFreezesTheMatchAndMenuButtonLeaves()
        {
            SceneManager.LoadScene("Football");
            yield return null;
            yield return null;
            FindButton("StartButton").onClick.Invoke();
            yield return new WaitForSeconds(1.2f);
            Button pause = FindButton("PauseButton");
            Assert.IsNotNull(pause, "pause button shows during a match");

            pause.onClick.Invoke();
            yield return null;
            Assert.AreEqual(0f, Time.timeScale);
            Shot("11_paused");

            FindButton("ResumeButton").onClick.Invoke();
            yield return null;
            Assert.AreEqual(1f, Time.timeScale);

            FindButton("PauseButton").onClick.Invoke();
            yield return null;
            FindButton("PauseMenuButton").onClick.Invoke();
            yield return new WaitForSeconds(1f);
            Assert.AreEqual("MenuToolkit", SceneManager.GetActiveScene().name);
            Assert.AreEqual(1f, Time.timeScale);
        }

        [UnityTest]
        public IEnumerator MenuHasAnExitButtonThatAsksFirst()
        {
            SceneManager.LoadScene("Menu");
            yield return null;
            yield return null;
            FindButton("QuitButton").onClick.Invoke();
            yield return null;
            Assert.IsNotNull(FindButton("QuitNoButton"));
            Shot("12_quit_confirm");
            FindButton("QuitNoButton").onClick.Invoke();
            yield return null;
            Assert.IsNull(FindButton("QuitNoButton"));
        }

        private static IEnumerator ShotUiToolkit(string name)
        {
            string folder = System.Environment.GetEnvironmentVariable("MKK_SHOT_DIR");

            if (string.IsNullOrEmpty(folder))
            {
                yield break;
            }

            UnityEngine.UIElements.UIDocument document = Object.FindFirstObjectByType<UnityEngine.UIElements.UIDocument>();
            RenderTexture target = new RenderTexture(1920, 1080, 24);
            UnityEngine.UIElements.PanelSettings settings = document.panelSettings;
            RenderTexture previous = settings.targetTexture;
            settings.targetTexture = target;
            yield return null;
            yield return null;
            SaveTexture(target, Path.Combine(folder, name + ".png"));
            settings.targetTexture = previous;
            target.Release();
        }

        private static UnityEngine.UIElements.Button UiButton(string name)
        {
            UnityEngine.UIElements.UIDocument document = Object.FindFirstObjectByType<UnityEngine.UIElements.UIDocument>();
            return UnityEngine.UIElements.UQueryExtensions.Q<UnityEngine.UIElements.Button>(document.rootVisualElement, name);
        }

        private static void ClickUi(UnityEngine.UIElements.Button button)
        {
            using (UnityEngine.UIElements.NavigationSubmitEvent submit = UnityEngine.UIElements.NavigationSubmitEvent.GetPooled())
            {
                submit.target = button;
                button.SendEvent(submit);
            }
        }

        [UnityTest]
        public IEnumerator ToolkitMenuShowsCardsGarageAndSettings()
        {
            PlayerPrefs.DeleteKey("mkk.look.color");
            SceneManager.LoadScene("MenuToolkit");
            yield return new WaitForSeconds(1f);
            Assert.IsNotNull(UiButton("card-death"));
            yield return ShotUiToolkit("u1_menu");

            ClickUi(UiButton("btn-garage"));
            yield return new WaitForSeconds(1f);
            Assert.AreEqual("Garage", SceneManager.GetActiveScene().name, "the Garage button opens the showroom scene");
            SceneManager.LoadScene("MenuToolkit");
            yield return new WaitForSeconds(1f);

            ClickUi(UiButton("btn-settings"));
            yield return new WaitForSeconds(0.3f);
            yield return ShotUiToolkit("u3_settings");
            ClickUi(UiButton("settings-done"));
            yield return new WaitForSeconds(0.2f);

            ClickUi(UiButton("btn-exit"));
            yield return new WaitForSeconds(0.3f);
            yield return ShotUiToolkit("u4_quit");
            ClickUi(UiButton("quit-no"));
        }

        private static UnityEngine.UIElements.Button UiButtonByText(string text)
        {
            UnityEngine.UIElements.UIDocument document = Object.FindFirstObjectByType<UnityEngine.UIElements.UIDocument>();
            System.Collections.Generic.List<UnityEngine.UIElements.Button> all = UnityEngine.UIElements.UQueryExtensions.Query<UnityEngine.UIElements.Button>(document.rootVisualElement).ToList();

            foreach (UnityEngine.UIElements.Button button in all)
            {
                if (button.text == text)
                {
                    return button;
                }
            }

            return null;
        }

        private static string UiText()
        {
            UnityEngine.UIElements.UIDocument document = Object.FindFirstObjectByType<UnityEngine.UIElements.UIDocument>();
            string all = string.Empty;

            foreach (UnityEngine.UIElements.Label label in UnityEngine.UIElements.UQueryExtensions.Query<UnityEngine.UIElements.Label>(document.rootVisualElement).ToList())
            {
                all += label.text + "|";
            }

            return all;
        }

        [UnityTest]
        public IEnumerator VehicleLabAssemblesVehiclesAndShowsLiveStats()
        {
            SceneManager.LoadScene("VehicleLab");
            yield return new WaitForSeconds(1.5f);
            Assert.IsNotNull(Object.FindFirstObjectByType<MatchPresenter>().PlayerView);
            yield return ShotUiToolkit("l1_ui");
            string before = UiText();

            ClickUi(UiButtonByText(">"));
            yield return null;
            ClickUi(UiButtonByText(">"));
            yield return null;
            ClickUi(UiButtonByText("FULL ASSEMBLY"));
            yield return null;
            ClickUi(UiButtonByText("+ DUMMY"));
            yield return null;
            ClickUi(UiButtonByText("+ DUMMY"));
            yield return new WaitForSeconds(1.2f);
            Shot("l2_scene");
            yield return ShotUiToolkit("l3_ui");
            string after = UiText();

            Assert.AreNotEqual(before, after);
            StringAssert.Contains("5 / 5", after);
            Assert.IsNotNull(Object.FindFirstObjectByType<MatchPresenter>().PlayerView);
            ClickUi(UiButtonByText("DISASSEMBLE"));
            yield return null;
            StringAssert.Contains("0 / 5", UiText());
        }

        [UnityTest]
        public IEnumerator PresenterDrivesTheVisibleTurretTowardTheLockedTarget()
        {
            SceneManager.LoadScene("VehicleLab");
            yield return new WaitForSeconds(1.5f);
            ClickUi(UiButtonByText("+ DUMMY"));
            yield return new WaitForSeconds(1.5f);
            MatchPresenter presenter = Object.FindFirstObjectByType<MatchPresenter>();
            System.Reflection.FieldInfo field = typeof(MatchPresenter).GetField("context", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            MautKaKuva.Simulation.MatchContext context = (MautKaKuva.Simulation.MatchContext)field.GetValue(presenter);
            MautKaKuva.Simulation.CarState player = context.Player;
            MautKaKuva.Simulation.CarState dummy = null;

            foreach (MautKaKuva.Simulation.CarState car in context.Cars)
            {
                if (car.Team == MautKaKuva.Simulation.CarTeam.Enemy)
                {
                    dummy = car;
                }
            }

            Assert.IsNotNull(dummy);
            Assert.IsTrue(presenter.TargetLock.Active, "auto-lock picks the dummy ahead");
            float heading = player.Heading;
            dummy.Position = player.Position + MautKaKuva.Utils.AngleUtil.Forward(heading + 35f) * 20f;
            dummy.PreviousPosition = dummy.Position;
            yield return new WaitForSeconds(1.2f);

            Assert.AreEqual(35f, presenter.PlayerView.TurretYaw, 4f, "visible turret follows the locked target");
            Assert.AreEqual(player.TurretYaw, presenter.PlayerView.TurretYaw, 1.5f, "visible turret follows the simulated yaw (interpolated)");
            Assert.Greater(player.TurretYaw, 25f);
            Assert.AreEqual(heading, player.Heading, 0.5f, "turret aim never turns the vehicle");

            dummy.Phase = MautKaKuva.Simulation.CarPhase.Frozen;
            yield return new WaitForSeconds(1.2f);

            Assert.IsFalse(presenter.TargetLock.Active, "frozen target is released");
            Assert.AreEqual(0f, presenter.PlayerView.TurretYaw, 3f, "turret returns to idle");
        }

        private static System.Collections.Generic.List<UnityEngine.UIElements.Button> UiButtonsWithClass(string className)
        {
            UnityEngine.UIElements.UIDocument document = Object.FindFirstObjectByType<UnityEngine.UIElements.UIDocument>();
            System.Collections.Generic.List<UnityEngine.UIElements.Button> found = new System.Collections.Generic.List<UnityEngine.UIElements.Button>();

            foreach (UnityEngine.UIElements.Button button in UnityEngine.UIElements.UQueryExtensions.Query<UnityEngine.UIElements.Button>(document.rootVisualElement).ToList())
            {
                if (button.ClassListContains(className))
                {
                    found.Add(button);
                }
            }

            return found;
        }

        private static string UiLabel(string name)
        {
            UnityEngine.UIElements.UIDocument document = Object.FindFirstObjectByType<UnityEngine.UIElements.UIDocument>();
            return UnityEngine.UIElements.UQueryExtensions.Q<UnityEngine.UIElements.Label>(document.rootVisualElement, name).text;
        }

        [UnityTest]
        public IEnumerator GarageShowroomBuysSelectsAndUpgradesAVehicle()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.SetInt("mkk.coins", 100000);
            SceneManager.LoadScene("Garage");
            yield return new WaitForSeconds(1.5f);
            Shot("g1_3d");
            yield return ShotUiToolkit("g1_ui");
            System.Collections.Generic.List<UnityEngine.UIElements.Button> vehicles = UiButtonsWithClass("g-vehicle");
            Assert.AreEqual(5, vehicles.Count);

            ClickUi(vehicles[3]);
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual("MONSTER TRUCK", UiLabel("g-name"));
            UnityEngine.UIElements.Button action = UiButton("g-action");
            StringAssert.Contains("BUY", action.text);
            int coinsBefore = new MautKaKuva.Vehicles.PlayerPrefsVehicleInventory().Coins;

            ClickUi(action);
            yield return new WaitForSeconds(0.2f);
            Assert.Less(new MautKaKuva.Vehicles.PlayerPrefsVehicleInventory().Coins, coinsBefore);
            Assert.AreEqual("SELECT", action.text);

            ClickUi(action);
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual("SELECTED", action.text);

            ClickUi(UiButtonsWithClass("g-upgrade-button")[0]);
            yield return new WaitForSeconds(0.2f);
            StringAssert.Contains("1 / 5", UiText());

            ClickUi(UiButtonsWithClass("g-swatch")[2]);
            yield return new WaitForSeconds(0.5f);
            Assert.IsTrue(UiButtonsWithClass("g-swatch")[2].ClassListContains("g-swatch-selected"));
            Shot("g2_3d");
            yield return ShotUiToolkit("g2_ui");
        }
    }
}
