using System.Collections.Generic;
using System.IO;
using UnityEditor;

namespace MautKaKuva.EditorTools
{
    public static class SceneRegistry
    {
        public static void Apply()
        {
            string[] ordered =
            {
                ProjectPaths.BootScene,
                ProjectPaths.MenuScene,
                ProjectPaths.GameplayScene,
                ProjectPaths.FootballScene,
                ProjectPaths.TeamBattleScene
            };

            List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>();

            foreach (string path in ordered)
            {
                if (File.Exists(path))
                {
                    scenes.Add(new EditorBuildSettingsScene(path, true));
                }
            }

            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
