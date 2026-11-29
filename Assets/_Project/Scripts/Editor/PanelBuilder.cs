using MautKaKuva.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.EditorTools
{
    public static class PanelBuilder
    {
        public const string WeaponItemPath = ProjectPaths.Prefabs + "/WeaponItemView.prefab";

        private static readonly Color DimColor = UiTheme.Dim;
        private static readonly Color PanelColor = UiTheme.Steel;
        private static readonly Color ButtonColor = UiTheme.Orange;

        public static WeaponItemView BuildWeaponItemPrefab()
        {
            AssetUtil.EnsureFolder(ProjectPaths.Prefabs);
            RectTransform rect = new GameObject("WeaponItemView", typeof(RectTransform)).GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(330f, 88f);
            Image image = UiFactory.AddSlicedImage(rect, UiSpriteFactory.Load(ProjectPaths.CardSprite), new Color(0.3f, 0.33f, 0.38f), true);
            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            Text label = UiFactory.AddText(rect, "Label", "Weapon", 24, TextAnchor.MiddleCenter);
            UiFactory.Stretch(label.rectTransform);
            WireItem(rect.gameObject, button, image, label);
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(rect.gameObject, WeaponItemPath);
            Object.DestroyImmediate(rect.gameObject);
            return saved.GetComponent<WeaponItemView>();
        }

        private static void WireItem(GameObject go, Button button, Image image, Text label)
        {
            WeaponItemView view = go.AddComponent<WeaponItemView>();
            SerializedObject so = SerializedUtil.Open(view);
            SerializedUtil.SetReference(so, "button", button);
            SerializedUtil.SetReference(so, "background", image);
            SerializedUtil.SetReference(so, "label", label);
            SerializedUtil.Apply(so);
        }

        public static LoadoutPanelView BuildLoadout(Transform parent, WeaponItemView itemPrefab)
        {
            RectTransform host = UiFactory.CreateRect("LoadoutPanel", parent);
            UiFactory.Stretch(host);
            RectTransform root = CreateDimmedRoot(host);
            RectTransform panel = CreatePanel(root, new Vector2(1500f, 920f));

            Text level = AddCentered(panel, "LevelText", "LEVEL 1", 52, UiAnchor.TopCenter, new Vector2(0f, -40f), new Vector2(800f, 70f));
            Button previous = AddButton(panel, "PreviousButton", "<", UiAnchor.TopCenter, new Vector2(-480f, -40f), new Vector2(110f, 70f));
            Button next = AddButton(panel, "NextButton", ">", UiAnchor.TopCenter, new Vector2(480f, -40f), new Vector2(110f, 70f));
            Transform list = CreateWeaponList(panel);
            Text budget = AddCentered(panel, "BudgetText", string.Empty, 34, UiAnchor.BottomCenter, new Vector2(0f, 150f), new Vector2(1200f, 50f));
            Button start = AddButton(panel, "StartButton", "START", UiAnchor.BottomCenter, new Vector2(0f, 40f), new Vector2(380f, 90f));
            Button settings = AddSmallButton(panel, "SettingsButton", "SETTINGS", UiAnchor.BottomCenter, new Vector2(-610f, 40f), new Vector2(220f, 80f));
            Button garage = AddSmallButton(panel, "GarageButton", "GARAGE", UiAnchor.BottomCenter, new Vector2(-360f, 40f), new Vector2(220f, 80f));
            Button menu = AddSmallButton(panel, "MenuButton", "MENU", UiAnchor.BottomCenter, new Vector2(610f, 40f), new Vector2(220f, 80f));

            LoadoutPanelView view = host.gameObject.AddComponent<LoadoutPanelView>();
            WireLoadout(view, root.gameObject, level, budget, start, previous, next, settings, menu, garage, list, itemPrefab);
            return view;
        }

        private static void WireLoadout(LoadoutPanelView view, GameObject root, Text level, Text budget, Button start, Button previous, Button next, Button settings, Button menu, Button garage, Transform list, WeaponItemView itemPrefab)
        {
            SerializedObject so = SerializedUtil.Open(view);
            SerializedUtil.SetReference(so, "root", root);
            SerializedUtil.SetReference(so, "levelText", level);
            SerializedUtil.SetReference(so, "budgetText", budget);
            SerializedUtil.SetReference(so, "startButton", start);
            SerializedUtil.SetReference(so, "previousButton", previous);
            SerializedUtil.SetReference(so, "nextButton", next);
            SerializedUtil.SetReference(so, "settingsButton", settings);
            SerializedUtil.SetReference(so, "menuButton", menu);
            SerializedUtil.SetReference(so, "garageButton", garage);
            SerializedUtil.SetReference(so, "listRoot", list);
            SerializedUtil.SetReference(so, "itemPrefab", itemPrefab);
            SerializedUtil.Apply(so);
        }

        public static GaragePanelView BuildGarage(Transform parent)
        {
            RectTransform host = UiFactory.CreateRect("GaragePanel", parent);
            UiFactory.Stretch(host);
            RectTransform root = CreateDimmedRoot(host);
            RectTransform panel = CreatePanel(root, new Vector2(1400f, 760f));
            AddCentered(panel, "TitleText", "GARAGE", 64, UiAnchor.TopCenter, new Vector2(0f, -36f), new Vector2(800f, 84f));
            Image body = BuildGaragePreview(panel, out Image sticker);
            Sprite[] stickers = LoadStickerSprites();
            Button[] colorButtons = BuildColorGrid(panel, out GameObject[] colorMarks);
            Button[] stickerButtons = BuildStickerRow(panel, stickers, out GameObject[] stickerMarks);
            Button close = AddButton(panel, "GarageDoneButton", "DONE", UiAnchor.BottomCenter, new Vector2(0f, 40f), new Vector2(340f, 90f));

            GaragePanelView view = host.gameObject.AddComponent<GaragePanelView>();
            SerializedObject so = SerializedUtil.Open(view);
            SerializedUtil.SetReference(so, "root", root.gameObject);
            SerializedUtil.SetReferences(so, "colorButtons", colorButtons);
            SerializedUtil.SetReferences(so, "stickerButtons", stickerButtons);
            SerializedUtil.SetReference(so, "previewBody", body);
            SerializedUtil.SetReference(so, "previewSticker", sticker);
            SerializedUtil.SetReferences(so, "stickerSprites", stickers);
            SerializedUtil.SetReference(so, "closeButton", close);
            SerializedUtil.SetReferences(so, "colorMarks", colorMarks);
            SerializedUtil.SetReferences(so, "stickerMarks", stickerMarks);
            SerializedUtil.Apply(so);
            return view;
        }

        private static Sprite[] LoadStickerSprites()
        {
            string[] paths = StickerArt.Paths;
            Sprite[] sprites = new Sprite[paths.Length];

            for (int i = 0; i < paths.Length; i++)
            {
                sprites[i] = UiSpriteFactory.Load(paths[i]);
            }

            return sprites;
        }

        private static Image BuildGaragePreview(Transform panel, out Image sticker)
        {
            RectTransform backdrop = UiFactory.CreateRect("PreviewBackdrop", panel);
            UiFactory.Place(backdrop, UiAnchor.Center, new Vector2(-420f, 40f), new Vector2(420f, 420f));
            backdrop.pivot = new Vector2(0.5f, 0.5f);
            UiFactory.AddSpriteImage(backdrop, UiSpriteFactory.Circle(), new Color(0.1f, 0.11f, 0.14f, 1f), false);
            RectTransform bodyRect = UiFactory.CreateRect("PreviewBody", panel);
            UiFactory.Place(bodyRect, UiAnchor.Center, new Vector2(-420f, 40f), new Vector2(320f, 320f));
            bodyRect.pivot = new Vector2(0.5f, 0.5f);
            Image body = UiFactory.AddSpriteImage(bodyRect, UiSpriteFactory.Circle(), Color.white, false);
            RectTransform stickerRect = UiFactory.CreateRect("PreviewSticker", panel);
            UiFactory.Place(stickerRect, UiAnchor.Center, new Vector2(-420f, 40f), new Vector2(200f, 200f));
            stickerRect.pivot = new Vector2(0.5f, 0.5f);
            sticker = UiFactory.AddSpriteImage(stickerRect, null, Color.white, false);
            return body;
        }

        private static Button[] BuildColorGrid(Transform panel, out GameObject[] marks)
        {
            Color[] colors = MautKaKuva.Persistence.CarPalette.Colors;
            Button[] buttons = new Button[colors.Length];
            marks = new GameObject[colors.Length];
            AddCentered(panel, "ColorCaption", "PAINT", 34, UiAnchor.Center, new Vector2(255f, 215f), new Vector2(400f, 44f));

            for (int i = 0; i < colors.Length; i++)
            {
                Vector2 position = new Vector2(60f + (i % 4) * 130f, 125f - (i / 4) * 130f);
                buttons[i] = BuildSwatch(panel, "Color" + i, position, colors[i], out marks[i]);
            }

            return buttons;
        }

        private static Button[] BuildStickerRow(Transform panel, Sprite[] stickers, out GameObject[] marks)
        {
            int count = MautKaKuva.Persistence.CarPalette.StickerCount;
            Button[] buttons = new Button[count];
            marks = new GameObject[count];
            AddCentered(panel, "StickerCaption", "STICKER", 34, UiAnchor.Center, new Vector2(255f, -100f), new Vector2(400f, 44f));

            for (int i = 0; i < count; i++)
            {
                Vector2 position = new Vector2(-10f + i * 120f, -190f);
                buttons[i] = BuildSwatch(panel, "Sticker" + i, position, new Color(0.3f, 0.33f, 0.38f), out marks[i]);

                if (i > 0)
                {
                    RectTransform icon = UiFactory.CreateRect("Icon", buttons[i].transform);
                    UiFactory.Stretch(icon);
                    icon.offsetMin = new Vector2(12f, 12f);
                    icon.offsetMax = new Vector2(-12f, -12f);
                    UiFactory.AddSpriteImage(icon, stickers[i - 1], Color.white, false);
                }
                else
                {
                    Text none = UiFactory.AddText(buttons[i].transform, "None", "NONE", 22, TextAnchor.MiddleCenter);
                    UiFactory.Stretch(none.rectTransform);
                }
            }

            return buttons;
        }

        private static Button BuildSwatch(Transform panel, string name, Vector2 position, Color color, out GameObject mark)
        {
            RectTransform rect = UiFactory.CreateRect(name, panel);
            UiFactory.Place(rect, UiAnchor.Center, position, new Vector2(100f, 100f));
            rect.pivot = new Vector2(0.5f, 0.5f);
            Image image = UiFactory.AddSlicedImage(rect, UiSpriteFactory.Load(ProjectPaths.CardSprite), color, true);
            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            RectTransform markRect = UiFactory.CreateRect("Selected", rect);
            UiFactory.Stretch(markRect);
            markRect.offsetMin = new Vector2(-8f, -8f);
            markRect.offsetMax = new Vector2(8f, 8f);
            UiFactory.AddSpriteImage(markRect, UiSpriteFactory.Ring(), Color.white, false);
            mark = markRect.gameObject;
            return button;
        }

        public static ResultPanelView BuildResult(Transform parent)
        {
            RectTransform host = UiFactory.CreateRect("ResultPanel", parent);
            UiFactory.Stretch(host);
            RectTransform root = CreateDimmedRoot(host);
            RectTransform panel = CreatePanel(root, new Vector2(1200f, 700f));
            Text title = AddCentered(panel, "TitleText", "LEVEL COMPLETE", 68, UiAnchor.TopCenter, new Vector2(0f, -60f), new Vector2(1000f, 90f));
            Image[] stars = BuildPodium(panel, new Vector2(-300f, -170f));
            Text kills = AddStatRow(panel, "KillsText", new Vector2(290f, 90f));
            Text time = AddStatRow(panel, "TimeText", new Vector2(290f, 10f));
            Text lives = AddStatRow(panel, "LivesText", new Vector2(290f, -70f));
            Button next = AddButton(panel, "ContinueButton", "CONTINUE", UiAnchor.BottomCenter, new Vector2(0f, 50f), new Vector2(380f, 90f));

            ResultPanelView view = host.gameObject.AddComponent<ResultPanelView>();
            SerializedObject so = SerializedUtil.Open(view);
            SerializedUtil.SetReference(so, "root", root.gameObject);
            SerializedUtil.SetReference(so, "titleText", title);
            SerializedUtil.SetReference(so, "killsText", kills);
            SerializedUtil.SetReference(so, "timeText", time);
            SerializedUtil.SetReference(so, "livesText", lives);
            SerializedUtil.SetReferences(so, "stars", stars);
            SerializedUtil.SetReference(so, "continueButton", next);
            SerializedUtil.Apply(so);
            return view;
        }

        private static Text AddStatRow(Transform panel, string name, Vector2 position)
        {
            Text text = AddCentered(panel, name, string.Empty, 46, UiAnchor.Center, position, new Vector2(520f, 70f));
            text.alignment = TextAnchor.MiddleLeft;
            return text;
        }

        private static Image[] BuildPodium(Transform panel, Vector2 center)
        {
            float[] heights = { 110f, 160f, 80f };
            float[] offsets = { -150f, 0f, 150f };
            Image[] stars = new Image[3];

            for (int i = 0; i < 3; i++)
            {
                RectTransform block = UiFactory.CreateRect("PodiumStep" + i, panel);
                UiFactory.Place(block, UiAnchor.Center, Vector2.zero, new Vector2(140f, heights[i]));
                block.pivot = new Vector2(0.5f, 0f);
                block.anchoredPosition = new Vector2(center.x + offsets[i], center.y);
                UiFactory.AddSlicedImage(block, UiSpriteFactory.Load(ProjectPaths.CardSprite), new Color(0.55f, 0.58f, 0.66f, 1f), false);
                RectTransform star = UiFactory.CreateRect("Star" + i, panel);
                UiFactory.Place(star, UiAnchor.Center, Vector2.zero, new Vector2(120f, 120f));
                star.pivot = new Vector2(0.5f, 0f);
                star.anchoredPosition = new Vector2(center.x + offsets[i], center.y + heights[i] + 8f);
                stars[i] = UiFactory.AddSpriteImage(star, UiSpriteFactory.Load(ProjectPaths.StarSprite), new Color(0.25f, 0.25f, 0.28f), false);
            }

            return stars;
        }

        public static FootballSetupPanelView BuildFootballSetup(Transform parent)
        {
            RectTransform host = UiFactory.CreateRect("FootballSetupPanel", parent);
            UiFactory.Stretch(host);
            RectTransform root = CreateDimmedRoot(host);
            RectTransform panel = CreatePanel(root, new Vector2(1000f, 780f));
            AddCentered(panel, "TitleText", "CAR FOOTBALL", 72, UiAnchor.TopCenter, new Vector2(0f, -40f), new Vector2(900f, 90f));
            Button team = AddSmallButton(panel, "TeamButton", "-", UiAnchor.TopCenter, new Vector2(0f, -170f), new Vector2(720f, 92f));
            Button time = AddSmallButton(panel, "TimeButton", "-", UiAnchor.TopCenter, new Vector2(0f, -290f), new Vector2(720f, 92f));
            Button difficulty = AddSmallButton(panel, "DifficultyButton", "-", UiAnchor.TopCenter, new Vector2(0f, -410f), new Vector2(720f, 92f));
            Button start = AddButton(panel, "StartButton", "KICK OFF", UiAnchor.BottomCenter, new Vector2(0f, 150f), new Vector2(420f, 100f));
            Button settings = AddSmallButton(panel, "SettingsButton", "SETTINGS", UiAnchor.BottomCenter, new Vector2(-250f, 40f), new Vector2(280f, 80f));
            Button menu = AddSmallButton(panel, "MenuButton", "MENU", UiAnchor.BottomCenter, new Vector2(250f, 40f), new Vector2(280f, 80f));
            FootballSetupPanelView view = host.gameObject.AddComponent<FootballSetupPanelView>();
            SerializedObject so = SerializedUtil.Open(view);
            SerializedUtil.SetReference(so, "root", root.gameObject);
            SerializedUtil.SetReference(so, "teamButton", team);
            SerializedUtil.SetReference(so, "timeButton", time);
            SerializedUtil.SetReference(so, "difficultyButton", difficulty);
            SerializedUtil.SetReference(so, "startButton", start);
            SerializedUtil.SetReference(so, "menuButton", menu);
            SerializedUtil.SetReference(so, "settingsButton", settings);
            SerializedUtil.SetReference(so, "teamLabel", team.GetComponentInChildren<Text>());
            SerializedUtil.SetReference(so, "timeLabel", time.GetComponentInChildren<Text>());
            SerializedUtil.SetReference(so, "difficultyLabel", difficulty.GetComponentInChildren<Text>());
            SerializedUtil.Apply(so);
            return view;
        }

        public static FootballResultPanelView BuildFootballResult(Transform parent)
        {
            RectTransform host = UiFactory.CreateRect("FootballResultPanel", parent);
            UiFactory.Stretch(host);
            RectTransform root = CreateDimmedRoot(host);
            RectTransform panel = CreatePanel(root, new Vector2(1000f, 540f));
            Text title = AddCentered(panel, "TitleText", "YOU WIN!", 90, UiAnchor.TopCenter, new Vector2(0f, -60f), new Vector2(900f, 110f));
            Text detail = AddCentered(panel, "DetailText", "BLUE 0 - 0 ORANGE", 52, UiAnchor.Center, new Vector2(0f, 10f), new Vector2(900f, 70f));
            Button rematch = AddButton(panel, "RematchButton", "REMATCH", UiAnchor.BottomCenter, new Vector2(-240f, 50f), new Vector2(420f, 90f));
            Button menu = AddButton(panel, "MenuButton", "MENU", UiAnchor.BottomCenter, new Vector2(240f, 50f), new Vector2(420f, 90f));
            FootballResultPanelView view = host.gameObject.AddComponent<FootballResultPanelView>();
            SerializedObject so = SerializedUtil.Open(view);
            SerializedUtil.SetReference(so, "root", root.gameObject);
            SerializedUtil.SetReference(so, "titleText", title);
            SerializedUtil.SetReference(so, "detailText", detail);
            SerializedUtil.SetReference(so, "rematchButton", rematch);
            SerializedUtil.SetReference(so, "menuButton", menu);
            SerializedUtil.Apply(so);
            return view;
        }

        public static SettingsPanelView BuildSettings(Transform parent)
        {
            RectTransform host = UiFactory.CreateRect("SettingsPanel", parent);
            UiFactory.Stretch(host);
            RectTransform root = CreateDimmedRoot(host);
            RectTransform panel = CreatePanel(root, new Vector2(900f, 820f));
            AddCentered(panel, "TitleText", "SETTINGS", 60, UiAnchor.TopCenter, new Vector2(0f, -40f), new Vector2(700f, 80f));
            Text[] labels = new Text[5];
            Button[] buttons = new Button[5];
            string[] names = { "Steering", "Assist", "Aim", "LeftHanded", "Haptics" };

            for (int i = 0; i < names.Length; i++)
            {
                buttons[i] = AddSmallButton(panel, names[i] + "Button", "-", UiAnchor.TopCenter, new Vector2(0f, -150f - i * 115f), new Vector2(700f, 90f));
                labels[i] = buttons[i].GetComponentInChildren<Text>();
            }

            Button close = AddButton(panel, "CloseButton", "DONE", UiAnchor.BottomCenter, new Vector2(0f, 40f), new Vector2(380f, 90f));
            SettingsPanelView view = host.gameObject.AddComponent<SettingsPanelView>();
            WireSettings(view, root.gameObject, buttons, labels, close);
            return view;
        }

        private static void WireSettings(SettingsPanelView view, GameObject root, Button[] buttons, Text[] labels, Button close)
        {
            SerializedObject so = SerializedUtil.Open(view);
            SerializedUtil.SetReference(so, "root", root);
            SerializedUtil.SetReference(so, "steeringButton", buttons[0]);
            SerializedUtil.SetReference(so, "assistButton", buttons[1]);
            SerializedUtil.SetReference(so, "aimButton", buttons[2]);
            SerializedUtil.SetReference(so, "leftHandedButton", buttons[3]);
            SerializedUtil.SetReference(so, "hapticsButton", buttons[4]);
            SerializedUtil.SetReference(so, "closeButton", close);
            SerializedUtil.SetReference(so, "steeringLabel", labels[0]);
            SerializedUtil.SetReference(so, "assistLabel", labels[1]);
            SerializedUtil.SetReference(so, "aimLabel", labels[2]);
            SerializedUtil.SetReference(so, "leftHandedLabel", labels[3]);
            SerializedUtil.SetReference(so, "hapticsLabel", labels[4]);
            SerializedUtil.Apply(so);
        }

        private static Button AddSmallButton(Transform parent, string name, string label, UiAnchor anchor, Vector2 position, Vector2 size)
        {
            Button button = UiFactory.AddButton(parent, name, label, 34, UiTheme.SteelLight);
            UiFactory.Place((RectTransform)button.transform, anchor, position, size);
            ((RectTransform)button.transform).pivot = new Vector2(0.5f, ((RectTransform)button.transform).pivot.y);
            return button;
        }

        private static RectTransform CreateDimmedRoot(Transform host)
        {
            RectTransform root = UiFactory.CreateRect("Root", host);
            UiFactory.Stretch(root);
            UiFactory.AddImage(root, DimColor, true);
            return root;
        }

        private static RectTransform CreatePanel(Transform root, Vector2 size)
        {
            RectTransform panel = UiFactory.CreateRect("Panel", root);
            UiFactory.Place(panel, UiAnchor.Center, Vector2.zero, size);
            UiFactory.AddSlicedImage(panel, UiSpriteFactory.Load(ProjectPaths.PanelSprite), PanelColor, false);
            return panel;
        }

        private static Text AddCentered(Transform parent, string name, string content, int size, UiAnchor anchor, Vector2 position, Vector2 dimensions)
        {
            Text text = UiFactory.AddText(parent, name, content, size, TextAnchor.MiddleCenter);
            UiFactory.Place(text.rectTransform, anchor, position, dimensions);
            text.rectTransform.pivot = new Vector2(0.5f, text.rectTransform.pivot.y);
            return text;
        }

        private static Button AddButton(Transform parent, string name, string label, UiAnchor anchor, Vector2 position, Vector2 size)
        {
            Button button = UiFactory.AddButton(parent, name, label, 40, ButtonColor);
            UiFactory.Place((RectTransform)button.transform, anchor, position, size);
            ((RectTransform)button.transform).pivot = new Vector2(0.5f, ((RectTransform)button.transform).pivot.y);
            return button;
        }

        private static Transform CreateWeaponList(Transform panel)
        {
            RectTransform list = UiFactory.CreateRect("WeaponList", panel);
            UiFactory.Place(list, UiAnchor.Center, new Vector2(0f, 20f), new Vector2(1400f, 580f));
            GridLayoutGroup grid = list.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(330f, 88f);
            grid.spacing = new Vector2(12f, 12f);
            grid.childAlignment = TextAnchor.UpperCenter;
            return list;
        }
    }
}
