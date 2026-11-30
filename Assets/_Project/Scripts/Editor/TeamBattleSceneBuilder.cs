using MautKaKuva.Controls;
using MautKaKuva.Flow;
using MautKaKuva.Presentation;
using MautKaKuva.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class TeamBattleSceneBuilder
    {
        public static void Build()
        {
            AssetUtil.EnsureFolder(ProjectPaths.Scenes);
            ControlAssetsBuilder.Build();
            ArtTextures.EnsureBaked();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SceneBuilder.CreateLight();
            SceneBuilder.CreateCamera();
            Data.TeamBattleData data = AssetDatabase.LoadAssetAtPath<Data.TeamBattleData>(ProjectPaths.TeamBattle);
            ArenaBuilder.Build(data.ArenaRadius);
            BuildUi(out HudBuilder hud);
            SceneBuilder.CreateEventSystem();
            CreateCameraRig();
            SceneBuilder.CreateControls(hud);
            CreatePresenter();
            CreateBootstrap();
            EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), ProjectPaths.TeamBattleScene);
            SceneRegistry.Apply();
        }

        private static void BuildUi(out HudBuilder hud)
        {
            Canvas staticCanvas = UiFactory.CreateCanvas("StaticCanvas", 0, true);
            Canvas dynamicCanvas = UiFactory.CreateCanvas("DynamicCanvas", 1, false);
            hud = new HudBuilder(staticCanvas.transform, dynamicCanvas.transform, true, true);
            hud.Build();
            TeamBattleHudBuilder.Build(hud);
            PanelBuilder.BuildTeamBattleResult(staticCanvas.transform);
            PanelBuilder.BuildSettings(staticCanvas.transform);
            PanelBuilder.BuildPause(staticCanvas.transform);
        }

        private static void CreateCameraRig()
        {
            GameObject go = new GameObject("CameraRig");
            CameraRig rig = go.AddComponent<CameraRig>();
            ReferenceWiring.WireCameraRig(rig);
        }

        private static void CreatePresenter()
        {
            GameObject go = new GameObject("MatchPresenter");
            GameObject views = new GameObject("Views");
            views.transform.SetParent(go.transform, false);
            MatchPresenter presenter = go.AddComponent<MatchPresenter>();
            ReferenceWiring.WirePresenter(presenter, views.transform);
        }

        private static void CreateBootstrap()
        {
            GameObject go = new GameObject("TeamBattleBootstrap");
            TeamBattleBootstrap bootstrap = go.AddComponent<TeamBattleBootstrap>();
            ReferenceWiring.WireTeamBattleBootstrap(bootstrap);
        }
    }
}
