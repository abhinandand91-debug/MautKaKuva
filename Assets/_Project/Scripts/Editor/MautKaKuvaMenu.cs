using UnityEditor;

namespace MautKaKuva.EditorTools
{
    public static class MautKaKuvaMenu
    {
        [MenuItem("MautKaKuva/Build Everything")]
        public static void BuildEverything()
        {
            UrpSetup.Apply();
            UrpMaterials.ConvertAll();
            LookPass.Prepare();
            CsvAssetImporter.ImportAll();
            DatabaseBuilder.Build();
            CombatFxBuilder.Build();
            ControlAssetsBuilder.Build();
            PrefabBuilder.BuildAll();
            BootSceneBuilder.Build();
            MenuSceneBuilder.Build();
            ToolkitMenuBuilder.Build();
            FootballSceneBuilder.Build();
            TeamBattleSceneBuilder.Build();
            VehicleLabSceneBuilder.Build();
            GarageSceneBuilder.Build();
            SceneBuilder.Build();
            AndroidSetup.Apply();
            AssetDatabase.SaveAssets();
        }

        [MenuItem("MautKaKuva/Wheel Check")]
        public static void WheelCheckRun()
        {
            EditorTools.WheelCheck.Run();
        }

        [MenuItem("MautKaKuva/Death Car Gallery")]
        public static void DeathCarGallery()
        {
            EditorTools.DeathCarGallery.Run();
        }

        [MenuItem("MautKaKuva/Report Death Cars")]
        public static void ReportDeathCars()
        {
            DeathCarReport.Run();
        }

        [MenuItem("MautKaKuva/Audit Material Shaders")]
        public static void AuditMaterials()
        {
            UrpMaterials.Audit();
        }

        [MenuItem("MautKaKuva/Data/Import CSV")]
        public static void ImportCsv()
        {
            CsvAssetImporter.ImportAll();
            DatabaseBuilder.Build();
        }

        [MenuItem("MautKaKuva/Data/Export CSV")]
        public static void ExportCsv()
        {
            CsvAssetExporter.ExportAll();
        }

        [MenuItem("MautKaKuva/Rebuild Prefabs")]
        public static void RebuildPrefabs()
        {
            PrefabBuilder.BuildAll();
        }

        [MenuItem("MautKaKuva/Rebuild Boot And Menu Scenes")]
        public static void RebuildMenuScenes()
        {
            BootSceneBuilder.Build();
            MenuSceneBuilder.Build();
            SceneRegistry.Apply();
        }

        [MenuItem("MautKaKuva/Rebuild Team Battle Scene")]
        public static void RebuildTeamBattleScene()
        {
            TeamBattleSceneBuilder.Build();
        }

        [MenuItem("MautKaKuva/Rebuild Football Scene")]
        public static void RebuildFootballScene()
        {
            FootballSceneBuilder.Build();
        }

        [MenuItem("MautKaKuva/Rebuild Gameplay Scene")]
        public static void RebuildScene()
        {
            SceneBuilder.Build();
        }

        [MenuItem("MautKaKuva/Android/Apply Settings")]
        public static void ApplyAndroid()
        {
            AndroidSetup.Apply();
        }

        [MenuItem("MautKaKuva/Android/Build APK")]
        public static void BuildApk()
        {
            AndroidBuildScript.BuildApk();
        }
    }
}
