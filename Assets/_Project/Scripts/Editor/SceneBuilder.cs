using MautKaKuva.Controls;
using MautKaKuva.Flow;
using MautKaKuva.Presentation;
using MautKaKuva.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace MautKaKuva.EditorTools
{
    public static class SceneBuilder
    {
        public static void Build()
        {
            AssetUtil.EnsureFolder(ProjectPaths.Scenes);
            ControlAssetsBuilder.Build();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateLight();
            Camera camera = CreateCamera();
            ArenaBuilder.Build();
            BuildUi(out HudBuilder hud, out LoadoutPanelView loadout, out ResultPanelView result);
            CreateEventSystem();
            CameraRig rig = CreateCameraRig(camera);
            ControlsHub controls = CreateControls(hud);
            MatchPresenter presenter = CreatePresenter();
            CreateBootstrap();
            Scene scene = SceneManager.GetActiveScene();
            EditorSceneManager.SaveScene(scene, ProjectPaths.GameplayScene);
            RegisterInBuildSettings();
        }

        public static void CreateLight()
        {
            GameObject go = new GameObject("Directional Light");
            Light light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1f;
            light.color = new Color(1f, 0.92f, 0.78f);
            light.shadows = LightShadows.Soft;
            light.shadowStrength = 0.6f;
            light.shadowBias = 0.05f;
            light.shadowNormalBias = 0.4f;
            PostProcessingBuilder.AddGlobalVolume();
            go.transform.rotation = Quaternion.Euler(52f, -32f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.52f, 0.47f, 0.42f);
            ConfigureFog();
            LookPass.ApplyLighting(light);
        }

        private static readonly Color HazeColor = new Color(0.86f, 0.74f, 0.58f);

        private static void ConfigureFog()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = HazeColor;
            RenderSettings.fogStartDistance = 60f;
            RenderSettings.fogEndDistance = 170f;
        }

        public static Camera CreateCamera()
        {
            GameObject go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            Camera camera = go.AddComponent<Camera>();
            go.AddComponent<AudioListener>();
            UnityEngine.Rendering.Universal.UniversalAdditionalCameraData cameraData = go.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
            cameraData.renderPostProcessing = true;
            cameraData.antialiasing = UnityEngine.Rendering.Universal.AntialiasingMode.None;
            camera.clearFlags = LookPass.Sky != null ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor;
            camera.backgroundColor = HazeColor;
            go.transform.position = new Vector3(0f, 48f, -28f);
            go.transform.LookAt(Vector3.zero);
            return camera;
        }

        private static void BuildUi(out HudBuilder hud, out LoadoutPanelView loadout, out ResultPanelView result)
        {
            Canvas staticCanvas = UiFactory.CreateCanvas("StaticCanvas", 0, true);
            Canvas dynamicCanvas = UiFactory.CreateCanvas("DynamicCanvas", 1, false);
            hud = new HudBuilder(staticCanvas.transform, dynamicCanvas.transform);
            hud.Build();
            WeaponItemView itemPrefab = PanelBuilder.BuildWeaponItemPrefab();
            loadout = PanelBuilder.BuildLoadout(staticCanvas.transform, itemPrefab);
            result = PanelBuilder.BuildResult(staticCanvas.transform);
            PanelBuilder.BuildGarage(staticCanvas.transform);
            PanelBuilder.BuildSettings(staticCanvas.transform);
            PanelBuilder.BuildPause(staticCanvas.transform);
        }

        public static void CreateEventSystem()
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule), typeof(MautKaKuva.UI.ClearUiSelection));
        }

        private static CameraRig CreateCameraRig(Camera camera)
        {
            GameObject go = new GameObject("CameraRig");
            CameraRig rig = go.AddComponent<CameraRig>();
            ReferenceWiring.WireCameraRig(rig);
            return rig;
        }

        public static ControlsHub CreateControls(HudBuilder hud)
        {
            GameObject go = new GameObject("Controls");
            HapticsPlayer haptics = go.AddComponent<HapticsPlayer>();
            TouchControlSource touch = go.AddComponent<TouchControlSource>();
            KeyboardControlSource keyboard = go.AddComponent<KeyboardControlSource>();
            GamepadControlSource gamepad = go.AddComponent<GamepadControlSource>();
            ControlsHub hub = go.AddComponent<ControlsHub>();
            TouchOverlayView overlay = go.AddComponent<TouchOverlayView>();
            ReferenceWiring.WireHaptics(haptics, hud);
            ReferenceWiring.WireTouchSource(touch, hud.Joystick, hud.Slot0, hud.Slot1);
            ReferenceWiring.WireKeyboardSource(keyboard);
            ReferenceWiring.WireGamepadSource(gamepad);
            ReferenceWiring.WireControlsHub(hub, new ControlSource[] { touch, keyboard, gamepad });
            ReferenceWiring.WireOverlay(overlay, hub, hud);
            return hub;
        }

        private static MatchPresenter CreatePresenter()
        {
            GameObject go = new GameObject("MatchPresenter");
            GameObject views = new GameObject("Views");
            views.transform.SetParent(go.transform, false);
            MatchPresenter presenter = go.AddComponent<MatchPresenter>();
            ReferenceWiring.WirePresenter(presenter, views.transform);
            return presenter;
        }

        private static void CreateBootstrap()
        {
            GameObject go = new GameObject("GameBootstrap");
            GameBootstrap bootstrap = go.AddComponent<GameBootstrap>();
            ReferenceWiring.WireBootstrap(bootstrap);
        }

        private static void RegisterInBuildSettings()
        {
            SceneRegistry.Apply();
        }
    }
}
