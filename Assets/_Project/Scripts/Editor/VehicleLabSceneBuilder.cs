using MautKaKuva.Controls;
using MautKaKuva.Flow.Lab;
using MautKaKuva.Presentation;
using MautKaKuva.UI;
using MautKaKuva.UI.Toolkit;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace MautKaKuva.EditorTools
{
    public static class VehicleLabSceneBuilder
    {
        public static void Build()
        {
            AssetUtil.EnsureFolder(ProjectPaths.Scenes);
            ControlAssetsBuilder.Build();
            ArtTextures.EnsureBaked();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SceneBuilder.CreateLight();
            Camera camera = SceneBuilder.CreateCamera();
            ArenaBuilder.Build();
            Canvas staticCanvas = UiFactory.CreateCanvas("StaticCanvas", 0, true);
            Canvas dynamicCanvas = UiFactory.CreateCanvas("DynamicCanvas", 1, false);
            HudBuilder hud = new HudBuilder(staticCanvas.transform, dynamicCanvas.transform);
            hud.Build();
            PanelBuilder.BuildPause(staticCanvas.transform);
            HideCameraButton();
            SceneBuilder.CreateEventSystem();
            CameraRig rig = CreateCameraRig();
            SceneBuilder.CreateControls(hud);
            MatchPresenter presenter = CreatePresenter();
            LabPanelView panel = CreateLabUi();
            CreateBootstrap(panel);
            EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), ProjectPaths.VehicleLabScene);
            SceneRegistry.Apply();
        }

        private static void HideCameraButton()
        {
            foreach (UnityEngine.UI.Button button in Object.FindObjectsByType<UnityEngine.UI.Button>(FindObjectsSortMode.None))
            {
                if (button.name == "CameraButton")
                {
                    button.gameObject.SetActive(false);
                }
            }
        }

        private static CameraRig CreateCameraRig()
        {
            GameObject go = new GameObject("CameraRig");
            CameraRig rig = go.AddComponent<CameraRig>();
            ReferenceWiring.WireCameraRig(rig);
            return rig;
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

        private static LabPanelView CreateLabUi()
        {
            GameObject go = new GameObject("LabUI");
            UIDocument document = go.AddComponent<UIDocument>();
            document.panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(ProjectPaths.UiToolkit + "/MenuPanelSettings.asset");
            LabPanelView panel = go.AddComponent<LabPanelView>();
            SerializedObject so = SerializedUtil.Open(panel);
            SerializedUtil.SetReference(so, "document", document);
            SerializedUtil.SetReference(so, "styleSheet", AssetDatabase.LoadAssetAtPath<StyleSheet>(ProjectPaths.UiToolkit + "/LabUI.uss"));
            SerializedUtil.Apply(so);
            return panel;
        }

        private static void CreateBootstrap(LabPanelView panel)
        {
            GameObject go = new GameObject("VehicleLabBootstrap");
            VehicleLabBootstrap bootstrap = go.AddComponent<VehicleLabBootstrap>();
            SerializedObject so = SerializedUtil.Open(bootstrap);
            SerializedUtil.SetReference(so, "database", AssetDatabase.LoadAssetAtPath<Data.GameDatabase>(ProjectPaths.Database));
            SerializedUtil.SetReference(so, "presenter", Object.FindFirstObjectByType<MatchPresenter>());
            SerializedUtil.SetReference(so, "cameraRig", Object.FindFirstObjectByType<CameraRig>());
            SerializedUtil.SetReference(so, "controls", Object.FindFirstObjectByType<ControlsHub>());
            SerializedUtil.SetReference(so, "haptics", Object.FindFirstObjectByType<HapticsPlayer>());
            SerializedUtil.SetReference(so, "hud", Object.FindFirstObjectByType<HudView>());
            SerializedUtil.SetReference(so, "hudStatic", Object.FindFirstObjectByType<HudStaticView>());
            SerializedUtil.SetReference(so, "minimap", Object.FindFirstObjectByType<MinimapView>());
            SerializedUtil.SetReference(so, "panel", panel);
            SerializedUtil.Apply(so);
        }
    }
}
