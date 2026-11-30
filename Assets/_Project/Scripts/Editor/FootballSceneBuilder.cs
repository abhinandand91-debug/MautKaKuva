using MautKaKuva.Data;
using MautKaKuva.Flow;
using MautKaKuva.Presentation;
using MautKaKuva.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class FootballSceneBuilder
    {
        private static readonly Color OrangeTeam = new Color(1f, 0.55f, 0.1f);

        public static void Build()
        {
            AssetUtil.EnsureFolder(ProjectPaths.Scenes);
            ControlAssetsBuilder.Build();
            ArtTextures.EnsureBaked();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CameraProfileData[] cameras = DatabaseBuilder.CreateFootballCameras();
            SceneBuilder.CreateLight();
            SceneBuilder.CreateCamera();
            FootballArenaBuilder.Build();
            BuildUi(out HudBuilder hud);
            SceneBuilder.CreateEventSystem();
            CreateCameraRig(cameras);
            SceneBuilder.CreateControls(hud);
            CreatePresenters();
            CreateBootstrap();
            EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), ProjectPaths.FootballScene);
            SceneRegistry.Apply();
        }

        private static void BuildUi(out HudBuilder hud)
        {
            Canvas staticCanvas = UiFactory.CreateCanvas("StaticCanvas", 0, true);
            Canvas dynamicCanvas = UiFactory.CreateCanvas("DynamicCanvas", 1, false);
            hud = new HudBuilder(staticCanvas.transform, dynamicCanvas.transform, false);
            hud.Build();
            FootballHudBuilder.Build(hud);
            PanelBuilder.BuildFootballSetup(staticCanvas.transform);
            PanelBuilder.BuildFootballResult(staticCanvas.transform);
            PanelBuilder.BuildSettings(staticCanvas.transform);
            PanelBuilder.BuildPause(staticCanvas.transform);
        }

        private static void CreateCameraRig(CameraProfileData[] cameras)
        {
            GameObject go = new GameObject("CameraRig");
            CameraRig rig = go.AddComponent<CameraRig>();
            ReferenceWiring.WireFootballCameraRig(rig, cameras);
        }

        private static void CreatePresenters()
        {
            GameObject carHost = new GameObject("MatchPresenter");
            GameObject carViews = new GameObject("Views");
            carViews.transform.SetParent(carHost.transform, false);
            MatchPresenter cars = carHost.AddComponent<MatchPresenter>();
            ReferenceWiring.WirePresenter(cars, carViews.transform);
            SerializedObject so = SerializedUtil.Open(cars);
            SerializedUtil.SetColor(so, "enemyColor", OrangeTeam);
            SerializedUtil.Apply(so);

            GameObject ballHost = new GameObject("FootballPresenter");
            GameObject ballViews = new GameObject("Views");
            ballViews.transform.SetParent(ballHost.transform, false);
            FootballPresenter ball = ballHost.AddComponent<FootballPresenter>();
            ReferenceWiring.WireFootballPresenter(ball, ballViews.transform);
        }

        private static void CreateBootstrap()
        {
            GameObject go = new GameObject("FootballBootstrap");
            FootballBootstrap bootstrap = go.AddComponent<FootballBootstrap>();
            ReferenceWiring.WireFootballBootstrap(bootstrap);
        }
    }
}
