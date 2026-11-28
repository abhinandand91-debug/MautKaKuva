using UnityEditor;

namespace MautKaKuva.EditorTools
{
    public static class MautKaKuvaMenu
    {
        [MenuItem("MautKaKuva/Build Everything")]
        public static void BuildEverything()
        {
            CsvAssetImporter.ImportAll();
            DatabaseBuilder.Build();
            ControlAssetsBuilder.Build();
            PrefabBuilder.BuildAll();
            SceneBuilder.Build();
            AndroidSetup.Apply();
            AssetDatabase.SaveAssets();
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
