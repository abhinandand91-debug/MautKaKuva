using MautKaKuva.Flow;
using MautKaKuva.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.EditorTools
{
    public static class MenuSceneBuilder
    {
        private static readonly Vector2 CardSize = new Vector2(590f, 740f);

        public static void Build()
        {
            AssetUtil.EnsureFolder(ProjectPaths.Scenes);
            ControlAssetsBuilder.Build();
            ArtTextures.EnsureBaked();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SceneParts.CreateUiCamera();
            SceneParts.CreateEventSystem();
            SceneBuilder.CreateLight();
            Canvas canvas = UiFactory.CreateCanvas("MenuCanvas", 0, true);
            UiBackdrop.Build(canvas.transform);
            BuildHeader(canvas.transform);
            ModeCardView death = BuildCard(canvas.transform, "WellOfDeathCard", "WELL OF DEATH", "Ram, freeze and drag rival cars into the hazard pits. Survive the arena.", ProjectPaths.DeathEmblemSprite, UiTheme.Orange, -620f, 0f);
            ModeCardView football = BuildCard(canvas.transform, "FootballCard", "CAR FOOTBALL", "Boost, dash and smash the ball into the goal. 2 vs 2 matches, 3 minutes.", ProjectPaths.BallEmblemSprite, UiTheme.Cyan, 620f, 0.24f);
            ModeCardView team = BuildCard(canvas.transform, "TeamBattleCard", "TEAM BATTLE", "4 vs 4. Shoot to freeze, hook and tow rivals into the destruction zones. Last squad wins.", ProjectPaths.CrosshairSprite, UiTheme.Danger, 0f, 0.12f);
            Button settings = BuildSettingsButton(canvas.transform);
            Button vehicles = BuildVehiclesButton(canvas.transform);
            Text coins = BuildCoinsLabel(canvas.transform);
            SettingsPanelView panel = PanelBuilder.BuildSettings(canvas.transform);
            VehiclePanelView vehiclePanel = PanelBuilder.BuildVehicles(canvas.transform);
            Button quit = BuildQuitButton(canvas.transform);
            QuitPanelView quitPanel = PanelBuilder.BuildQuit(canvas.transform);
            AddBootstrap(canvas.gameObject, death, football, team, settings, panel, vehicles, vehiclePanel, coins, quit, quitPanel);
            EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), ProjectPaths.MenuScene);
        }

        private static void BuildHeader(Transform parent)
        {
            Text title = UiFactory.AddText(parent, "Header", "SELECT GAME", 84, TextAnchor.MiddleCenter);
            UiFactory.Place(title.rectTransform, UiAnchor.TopCenter, new Vector2(0f, -80f), new Vector2(1200f, 110f));
            title.rectTransform.pivot = new Vector2(0.5f, 1f);
            title.GetComponent<Outline>().effectDistance = new Vector2(4f, -4f);
        }

        private static ModeCardView BuildCard(Transform parent, string name, string title, string description, string emblemPath, Color accent, float x, float delay)
        {
            RectTransform holder = UiFactory.CreateRect(name, parent);
            UiFactory.Place(holder, UiAnchor.Center, new Vector2(x, -70f), CardSize);
            holder.pivot = new Vector2(0.5f, 0.5f);
            CanvasGroup group = holder.gameObject.AddComponent<CanvasGroup>();
            RectTransform content = UiFactory.CreateRect("Content", holder);
            UiFactory.Stretch(content);
            Image panel = UiFactory.AddSlicedImage(content, UiSpriteFactory.Load(ProjectPaths.PanelSprite), UiTheme.Steel, true);
            Button button = content.gameObject.AddComponent<Button>();
            button.targetGraphic = panel;
            AddAccentBar(content, accent);
            AddEmblem(content, emblemPath, accent);
            AddCardText(content, title, description);
            AddPlayPill(content, accent);
            GameObject locked = AddLockedOverlay(content);
            return WireCard(holder.gameObject, button, group, content, locked, delay);
        }

        private static void AddAccentBar(Transform content, Color accent)
        {
            RectTransform bar = UiFactory.CreateRect("Accent", content);
            UiFactory.Place(bar, UiAnchor.TopCenter, new Vector2(0f, -22f), new Vector2(CardSize.x - 80f, 12f));
            bar.pivot = new Vector2(0.5f, 1f);
            UiFactory.AddSpriteImage(bar, UiSpriteFactory.Load(ProjectPaths.SolidSprite), accent, false);
        }

        private static void AddEmblem(Transform content, string emblemPath, Color accent)
        {
            RectTransform rect = UiFactory.CreateRect("Emblem", content);
            UiFactory.Place(rect, UiAnchor.TopCenter, new Vector2(0f, -70f), new Vector2(320f, 320f));
            rect.pivot = new Vector2(0.5f, 1f);
            UiFactory.AddSpriteImage(rect, UiSpriteFactory.Load(emblemPath), accent == UiTheme.Cyan ? Color.white : accent, false);
        }

        private static void AddCardText(Transform content, string title, string description)
        {
            Text heading = UiFactory.AddText(content, "Title", title, 54, TextAnchor.MiddleCenter);
            UiFactory.Place(heading.rectTransform, UiAnchor.TopCenter, new Vector2(0f, -410f), new Vector2(CardSize.x - 40f, 80f));
            heading.rectTransform.pivot = new Vector2(0.5f, 1f);
            Text body = UiFactory.AddText(content, "Description", description, 30, TextAnchor.UpperCenter);
            body.horizontalOverflow = HorizontalWrapMode.Wrap;
            body.fontStyle = FontStyle.Normal;
            UiFactory.Place(body.rectTransform, UiAnchor.TopCenter, new Vector2(0f, -495f), new Vector2(CardSize.x - 90f, 150f));
            body.rectTransform.pivot = new Vector2(0.5f, 1f);
        }

        private static void AddPlayPill(Transform content, Color accent)
        {
            RectTransform pill = UiFactory.CreateRect("Play", content);
            UiFactory.Place(pill, UiAnchor.BottomCenter, new Vector2(0f, 36f), new Vector2(CardSize.x - 180f, 90f));
            pill.pivot = new Vector2(0.5f, 0f);
            UiFactory.AddSlicedImage(pill, UiSpriteFactory.Load(ProjectPaths.ButtonSprite), accent, false);
            Text label = UiFactory.AddText(pill, "Label", "PLAY", 46, TextAnchor.MiddleCenter);
            UiFactory.Stretch(label.rectTransform);
        }

        private static GameObject AddLockedOverlay(Transform content)
        {
            RectTransform overlay = UiFactory.CreateRect("Locked", content);
            UiFactory.Stretch(overlay);
            UiFactory.AddSlicedImage(overlay, UiSpriteFactory.Load(ProjectPaths.PanelSprite), new Color(0f, 0f, 0f, 0.7f), true);
            Text label = UiFactory.AddText(overlay, "Label", "COMING SOON", 60, TextAnchor.MiddleCenter);
            UiFactory.Stretch(label.rectTransform);
            overlay.gameObject.SetActive(false);
            return overlay.gameObject;
        }

        private static ModeCardView WireCard(GameObject host, Button button, CanvasGroup group, RectTransform content, GameObject locked, float delay)
        {
            ModeCardView view = host.AddComponent<ModeCardView>();
            SerializedObject so = SerializedUtil.Open(view);
            SerializedUtil.SetReference(so, "button", button);
            SerializedUtil.SetReference(so, "group", group);
            SerializedUtil.SetReference(so, "content", content);
            SerializedUtil.SetReference(so, "lockedOverlay", locked);
            SerializedUtil.SetFloat(so, "enterDelay", delay);
            SerializedUtil.Apply(so);
            return view;
        }

        private static Button BuildVehiclesButton(Transform parent)
        {
            Button button = UiFactory.AddButton(parent, "VehiclesButton", "VEHICLES", 34, UiTheme.Orange);
            UiFactory.Place((RectTransform)button.transform, UiAnchor.TopLeft, new Vector2(40f, -70f), new Vector2(300f, 84f));
            return button;
        }

        private static Text BuildCoinsLabel(Transform parent)
        {
            Text label = UiFactory.AddText(parent, "CoinsLabel", "COINS  0", 36, TextAnchor.MiddleLeft);
            UiFactory.Place(label.rectTransform, UiAnchor.TopLeft, new Vector2(50f, -165f), new Vector2(400f, 50f));
            label.rectTransform.pivot = new Vector2(0f, 1f);
            label.color = UiTheme.Cream;
            return label;
        }

        private static Button BuildQuitButton(Transform parent)
        {
            Button button = UiFactory.AddButton(parent, "QuitButton", "EXIT", 34, UiTheme.SteelLight);
            UiFactory.Place((RectTransform)button.transform, UiAnchor.TopLeft, new Vector2(40f, -70f), new Vector2(220f, 84f));
            return button;
        }

        private static Button BuildSettingsButton(Transform parent)
        {
            Button button = UiFactory.AddButton(parent, "SettingsButton", "SETTINGS", 34, UiTheme.SteelLight);
            UiFactory.Place((RectTransform)button.transform, UiAnchor.TopRight, new Vector2(-40f, -70f), new Vector2(300f, 84f));
            return button;
        }

        private static void AddBootstrap(GameObject host, ModeCardView death, ModeCardView football, ModeCardView team, Button settings, SettingsPanelView panel, Button vehicles, VehiclePanelView vehiclePanel, Text coins, Button quit, QuitPanelView quitPanel)
        {
            MenuBootstrap bootstrap = host.AddComponent<MenuBootstrap>();
            SerializedObject so = SerializedUtil.Open(bootstrap);
            SerializedUtil.SetReference(so, "deathCard", death);
            SerializedUtil.SetReference(so, "footballCard", football);
            SerializedUtil.SetReference(so, "teamCard", team);
            SerializedUtil.SetReference(so, "settingsButton", settings);
            SerializedUtil.SetReference(so, "settingsPanel", panel);
            SerializedUtil.SetReference(so, "vehiclesButton", vehicles);
            SerializedUtil.SetReference(so, "vehiclePanel", vehiclePanel);
            SerializedUtil.SetReference(so, "coinsLabel", coins);
            SerializedUtil.SetReference(so, "quitButton", quit);
            SerializedUtil.SetReference(so, "quitPanel", quitPanel);
            SerializedUtil.SetReference(so, "database", AssetDatabase.LoadAssetAtPath<Data.GameDatabase>(ProjectPaths.Database));
            SerializedUtil.Apply(so);
        }
    }
}
