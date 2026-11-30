using MautKaKuva.UI.Toolkit;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace MautKaKuva.EditorTools
{
    public static class ToolkitMenuBuilder
    {
        private const string PanelSettingsPath = ProjectPaths.UiToolkit + "/MenuPanelSettings.asset";
        private const string UxmlPath = ProjectPaths.UiToolkit + "/MenuUI.uxml";

        public static void Build()
        {
            AssetUtil.EnsureFolder(ProjectPaths.Scenes);
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SceneParts.CreateUiCamera();
            SceneParts.CreateEventSystem();
            GameObject host = new GameObject("MenuUI");
            UIDocument document = host.AddComponent<UIDocument>();
            document.panelSettings = LoadOrCreatePanelSettings();
            document.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(UxmlPath);
            MenuToolkitView view = host.AddComponent<MenuToolkitView>();
            WireView(view, document);
            EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), ProjectPaths.MenuToolkitScene);
            SceneRegistry.Apply();
        }

        private static PanelSettings LoadOrCreatePanelSettings()
        {
            PanelSettings settings = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelSettingsPath);

            if (settings == null)
            {
                settings = ScriptableObject.CreateInstance<PanelSettings>();
                AssetDatabase.CreateAsset(settings, PanelSettingsPath);
            }

            settings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            settings.referenceResolution = new Vector2Int(1920, 1080);
            settings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            settings.match = 0.5f;
            AssignTheme(settings);
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssets();
            return settings;
        }

        private static void AssignTheme(PanelSettings settings)
        {
            if (settings.themeStyleSheet != null)
            {
                return;
            }

            foreach (string guid in AssetDatabase.FindAssets("t:ThemeStyleSheet"))
            {
                settings.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(AssetDatabase.GUIDToAssetPath(guid));
                return;
            }
        }

        private static void WireView(MenuToolkitView view, UIDocument document)
        {
            SerializedObject so = SerializedUtil.Open(view);
            SerializedUtil.SetReference(so, "document", document);
            SerializedUtil.SetReference(so, "deathEmblem", UiSpriteFactory.Load(ProjectPaths.DeathEmblemSprite));
            SerializedUtil.SetReference(so, "teamEmblem", UiSpriteFactory.Load(ProjectPaths.CrosshairSprite));
            SerializedUtil.SetReference(so, "footballEmblem", UiSpriteFactory.Load(ProjectPaths.BallEmblemSprite));
            SerializedUtil.SetReferences(so, "stickerSprites", PanelBuilder.LoadStickerSprites());
            SerializedUtil.Apply(so);
        }
    }
}
