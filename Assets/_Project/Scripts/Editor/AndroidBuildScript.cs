using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class AndroidBuildScript
    {
        private const string OutputPath = "Builds/Android/MautKaKuva.apk";

        public static void BuildApk()
        {
            AndroidSetup.Apply();
            BuildPlayerOptions options = new BuildPlayerOptions();
            options.scenes = new[] { ProjectPaths.GameplayScene };
            options.locationPathName = OutputPath;
            options.target = BuildTarget.Android;
            options.options = BuildOptions.None;
            BuildReport report = BuildPipeline.BuildPlayer(options);
            LogResult(report.summary);
        }

        private static void LogResult(BuildSummary summary)
        {
            Debug.Log("Android build " + summary.result + " size " + summary.totalSize);

            if (summary.result != BuildResult.Succeeded)
            {
                EditorApplication.Exit(1);
            }
        }
    }
}
