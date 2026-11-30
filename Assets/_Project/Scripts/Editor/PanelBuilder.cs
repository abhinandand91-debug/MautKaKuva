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

        public static VehiclePanelView BuildVehicles(Transform parent)
        {
            RectTransform host = UiFactory.CreateRect("VehiclePanel", parent);
            UiFactory.Stretch(host);
            RectTransform root = CreateDimmedRoot(host);
            RectTransform panel = CreatePanel(root, new Vector2(1760f, 920f));
            AddCentered(panel, "TitleText", "VEHICLES", 64, UiAnchor.TopCenter, new Vector2(0f, -28f), new Vector2(800f, 80f));
            Text coins = AddCentered(panel, "CoinsText", "COINS 0", 40, UiAnchor.TopRight, new Vector2(-190f, -40f), new Vector2(360f, 60f));
            VehiclePreview preview = VehiclePreviewBuilder.Build();
            BuildPreviewScreen(panel, preview);
            Text name = AddCentered(panel, "NameText", "VEHICLE", 56, UiAnchor.Center, new Vector2(-150f, 300f), new Vector2(700f, 70f));
            Text description = AddCentered(panel, "DescriptionText", string.Empty, 28, UiAnchor.Center, new Vector2(-150f, -190f), new Vector2(660f, 110f));
            description.horizontalOverflow = HorizontalWrapMode.Wrap;
            description.fontStyle = FontStyle.Normal;
            BuildVehicleList(panel, out Button[] listButtons, out Text[] listLabels, out Image[] listChips, out GameObject[] listMarks);
            Image[] statFills = BuildStatBars(panel);
            BuildUpgradeRows(panel, out Button[] upgradeButtons, out Text[] upgradeLabels, out Text[] upgradeCosts);
            Button action = AddButton(panel, "ActionButton", "SELECT", UiAnchor.Center, new Vector2(-150f, -340f), new Vector2(460f, 90f));
            Button close = AddSmallButton(panel, "CloseButton", "BACK", UiAnchor.Center, new Vector2(520f, -355f), new Vector2(300f, 80f));

            VehiclePanelView view = host.gameObject.AddComponent<VehiclePanelView>();
            SerializedObject so = SerializedUtil.Open(view);
            SerializedUtil.SetReference(so, "root", root.gameObject);
            SerializedUtil.SetReference(so, "preview", preview);
            SerializedUtil.SetReferences(so, "vehicleButtons", listButtons);
            SerializedUtil.SetReferences(so, "vehicleLabels", listLabels);
            SerializedUtil.SetReferences(so, "vehicleChips", listChips);
            SerializedUtil.SetReferences(so, "vehicleMarks", listMarks);
            SerializedUtil.SetReference(so, "nameText", name);
            SerializedUtil.SetReference(so, "descriptionText", description);
            SerializedUtil.SetReference(so, "coinsText", coins);
            SerializedUtil.SetReferences(so, "statFills", statFills);
            SerializedUtil.SetReferences(so, "upgradeButtons", upgradeButtons);
            SerializedUtil.SetReferences(so, "upgradeLabels", upgradeLabels);
            SerializedUtil.SetReferences(so, "upgradeCosts", upgradeCosts);
            SerializedUtil.SetReference(so, "actionButton", action);
            SerializedUtil.SetReference(so, "actionLabel", action.GetComponentInChildren<Text>());
            SerializedUtil.SetReference(so, "closeButton", close);
            SerializedUtil.Apply(so);
            return view;
        }

        private static RawImage BuildPreviewScreen(Transform panel, VehiclePreview preview)
        {
            RectTransform frame = UiFactory.CreateRect("PreviewFrame", panel);
            UiFactory.Place(frame, UiAnchor.Center, new Vector2(-150f, 60f), new Vector2(660f, 400f));
            frame.pivot = new Vector2(0.5f, 0.5f);
            UiFactory.AddSlicedImage(frame, UiSpriteFactory.Load(ProjectPaths.BarFrameSprite), Color.white, false);
            RectTransform screenRect = UiFactory.CreateRect("PreviewScreen", frame);
            UiFactory.Stretch(screenRect);
            screenRect.offsetMin = new Vector2(10f, 10f);
            screenRect.offsetMax = new Vector2(-10f, -10f);
            RawImage raw = screenRect.gameObject.AddComponent<RawImage>();
            raw.texture = VehiclePreviewBuilder.Texture;
            raw.raycastTarget = false;
            return raw;
        }

        private static void BuildVehicleList(Transform panel, out Button[] buttons, out Text[] labels, out Image[] chips, out GameObject[] marks)
        {
            int count = 5;
            buttons = new Button[count];
            labels = new Text[count];
            chips = new Image[count];
            marks = new GameObject[count];

            for (int i = 0; i < count; i++)
            {
                buttons[i] = AddSmallButton(panel, "Vehicle" + i, string.Empty, UiAnchor.Center, new Vector2(-690f, 250f - i * 112f), new Vector2(340f, 100f));
                RectTransform rect = (RectTransform)buttons[i].transform;
                rect.pivot = new Vector2(0.5f, 0.5f);
                labels[i] = buttons[i].GetComponentInChildren<Text>();
                labels[i].fontSize = 28;
                labels[i].alignment = TextAnchor.MiddleCenter;
                RectTransform chip = UiFactory.CreateRect("Chip", rect);
                UiFactory.Place(chip, UiAnchor.Center, Vector2.zero, new Vector2(14f, 80f));
                chip.anchorMin = chip.anchorMax = new Vector2(0f, 0.5f);
                chip.pivot = new Vector2(0f, 0.5f);
                chip.anchoredPosition = new Vector2(14f, 0f);
                chips[i] = UiFactory.AddSpriteImage(chip, UiSpriteFactory.Load(ProjectPaths.SolidSprite), Color.white, false);
                RectTransform mark = UiFactory.CreateRect("Selected", rect);
                UiFactory.Place(mark, UiAnchor.Center, Vector2.zero, new Vector2(12f, 90f));
                mark.anchorMin = mark.anchorMax = new Vector2(1f, 0.5f);
                mark.pivot = new Vector2(1f, 0.5f);
                mark.anchoredPosition = new Vector2(-8f, 0f);
                Image ring = UiFactory.AddSpriteImage(mark, UiSpriteFactory.Load(ProjectPaths.SolidSprite), UiTheme.Orange, false);
                marks[i] = mark.gameObject;
            }
        }

        private static Image[] BuildStatBars(Transform panel)
        {
            string[] names = { "SPEED", "ACCEL", "HANDLING", "ARMOR", "WEIGHT" };
            Image[] fills = new Image[names.Length];

            for (int i = 0; i < names.Length; i++)
            {
                float y = 300f - i * 56f;
                Text label = AddCentered(panel, "StatLabel" + i, names[i], 30, UiAnchor.Center, new Vector2(390f, y), new Vector2(240f, 44f));
                label.alignment = TextAnchor.MiddleLeft;
                RectTransform frame = UiFactory.CreateRect("StatFrame" + i, panel);
                UiFactory.Place(frame, UiAnchor.Center, new Vector2(670f, y), new Vector2(300f, 34f));
                frame.pivot = new Vector2(0.5f, 0.5f);
                UiFactory.AddSlicedImage(frame, UiSpriteFactory.Load(ProjectPaths.BarFrameSprite), Color.white, false);
                RectTransform fill = UiFactory.CreateRect("Fill", frame);
                UiFactory.Stretch(fill);
                fill.offsetMin = new Vector2(6f, 6f);
                fill.offsetMax = new Vector2(-6f, -6f);
                fills[i] = UiFactory.AddSpriteImage(fill, UiSpriteFactory.Load(ProjectPaths.SolidSprite), UiTheme.Orange, false);
                fills[i].type = Image.Type.Filled;
                fills[i].fillMethod = Image.FillMethod.Horizontal;
            }

            return fills;
        }

        private static void BuildUpgradeRows(Transform panel, out Button[] buttons, out Text[] labels, out Text[] costs)
        {
            AddCentered(panel, "UpgradeHeading", "UPGRADES", 36, UiAnchor.Center, new Vector2(570f, 0f), new Vector2(400f, 50f));
            buttons = new Button[4];
            labels = new Text[4];
            costs = new Text[4];

            for (int i = 0; i < 4; i++)
            {
                float y = -60f - i * 76f;
                labels[i] = AddCentered(panel, "UpgradeLabel" + i, string.Empty, 28, UiAnchor.Center, new Vector2(420f, y), new Vector2(330f, 50f));
                labels[i].alignment = TextAnchor.MiddleLeft;
                buttons[i] = AddSmallButton(panel, "Upgrade" + i, string.Empty, UiAnchor.Center, new Vector2(760f, y), new Vector2(170f, 64f));
                ((RectTransform)buttons[i].transform).pivot = new Vector2(0.5f, 0.5f);
                costs[i] = buttons[i].GetComponentInChildren<Text>();
                costs[i].fontSize = 28;
            }
        }

        public static GaragePanelView BuildGarage(Transform parent)
        {
            RectTransform host = UiFactory.CreateRect("GaragePanel", parent);
            UiFactory.Stretch(host);
            RectTransform root = CreateDimmedRoot(host);
            RectTransform panel = CreatePanel(root, new Vector2(1400f, 1000f));
            AddCentered(panel, "TitleText", "GARAGE", 64, UiAnchor.TopCenter, new Vector2(0f, -36f), new Vector2(800f, 84f));
            Image body = BuildGaragePreview(panel, out Image sticker);
            Sprite[] stickers = LoadStickerSprites();
            Button[] colorButtons = BuildColorGrid(panel, out GameObject[] colorMarks);
            Button[] stickerButtons = BuildStickerRow(panel, stickers, out GameObject[] stickerMarks);
            Button close = AddButton(panel, "GarageDoneButton", "DONE", UiAnchor.BottomCenter, new Vector2(0f, 36f), new Vector2(340f, 90f));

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

        internal static Sprite[] LoadStickerSprites()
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
            UiFactory.Place(backdrop, UiAnchor.Center, new Vector2(-420f, 120f), new Vector2(420f, 420f));
            backdrop.pivot = new Vector2(0.5f, 0.5f);
            UiFactory.AddSpriteImage(backdrop, UiSpriteFactory.Circle(), new Color(0.1f, 0.11f, 0.14f, 1f), false);
            RectTransform bodyRect = UiFactory.CreateRect("PreviewBody", panel);
            UiFactory.Place(bodyRect, UiAnchor.Center, new Vector2(-420f, 120f), new Vector2(320f, 320f));
            bodyRect.pivot = new Vector2(0.5f, 0.5f);
            Image body = UiFactory.AddSpriteImage(bodyRect, UiSpriteFactory.Circle(), Color.white, false);
            RectTransform stickerRect = UiFactory.CreateRect("PreviewSticker", panel);
            UiFactory.Place(stickerRect, UiAnchor.Center, new Vector2(-420f, 120f), new Vector2(200f, 200f));
            stickerRect.pivot = new Vector2(0.5f, 0.5f);
            sticker = UiFactory.AddSpriteImage(stickerRect, null, Color.white, false);
            return body;
        }

        private static Button[] BuildColorGrid(Transform panel, out GameObject[] marks)
        {
            Color[] colors = MautKaKuva.Persistence.CarPalette.Colors;
            Button[] buttons = new Button[colors.Length];
            marks = new GameObject[colors.Length];
            AddCentered(panel, "ColorCaption", "PAINT", 34, UiAnchor.Center, new Vector2(255f, 330f), new Vector2(400f, 44f));

            for (int i = 0; i < colors.Length; i++)
            {
                Vector2 position = new Vector2(60f + (i % 4) * 130f, 240f - (i / 4) * 120f);
                buttons[i] = BuildSwatch(panel, "Color" + i, position, colors[i], out marks[i]);
            }

            return buttons;
        }

        private static Button[] BuildStickerRow(Transform panel, Sprite[] stickers, out GameObject[] marks)
        {
            int count = MautKaKuva.Persistence.CarPalette.StickerCount;
            Button[] buttons = new Button[count];
            marks = new GameObject[count];
            AddCentered(panel, "StickerCaption", "STICKER", 34, UiAnchor.Center, new Vector2(255f, 30f), new Vector2(400f, 44f));

            for (int i = 0; i < count; i++)
            {
                Vector2 position = new Vector2(-10f + i * 120f, -50f);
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
            Text coins = AddStatRow(panel, "CoinsText", new Vector2(290f, -150f));
            Button next = AddButton(panel, "ContinueButton", "CONTINUE", UiAnchor.BottomCenter, new Vector2(0f, 50f), new Vector2(380f, 90f));

            ResultPanelView view = host.gameObject.AddComponent<ResultPanelView>();
            SerializedObject so = SerializedUtil.Open(view);
            SerializedUtil.SetReference(so, "root", root.gameObject);
            SerializedUtil.SetReference(so, "titleText", title);
            SerializedUtil.SetReference(so, "killsText", kills);
            SerializedUtil.SetReference(so, "timeText", time);
            SerializedUtil.SetReference(so, "livesText", lives);
            SerializedUtil.SetReference(so, "coinsText", coins);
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

        public static TeamBattleResultPanelView BuildTeamBattleResult(Transform parent)
        {
            RectTransform host = UiFactory.CreateRect("TeamBattleResultPanel", parent);
            UiFactory.Stretch(host);
            RectTransform root = CreateDimmedRoot(host);
            RectTransform panel = CreatePanel(root, new Vector2(1100f, 600f));
            Text title = AddCentered(panel, "TitleText", "VICTORY", 96, UiAnchor.TopCenter, new Vector2(0f, -60f), new Vector2(1000f, 120f));
            Text score = AddCentered(panel, "ScoreText", "BLUE 0 - 0 RED", 56, UiAnchor.Center, new Vector2(0f, 30f), new Vector2(1000f, 80f));
            Text stats = AddCentered(panel, "StatsText", string.Empty, 38, UiAnchor.Center, new Vector2(0f, -50f), new Vector2(1000f, 60f));
            Button rematch = AddButton(panel, "RematchButton", "REMATCH", UiAnchor.BottomCenter, new Vector2(-250f, 50f), new Vector2(420f, 90f));
            Button menu = AddButton(panel, "MenuButton", "MENU", UiAnchor.BottomCenter, new Vector2(250f, 50f), new Vector2(420f, 90f));
            TeamBattleResultPanelView view = host.gameObject.AddComponent<TeamBattleResultPanelView>();
            SerializedObject so = SerializedUtil.Open(view);
            SerializedUtil.SetReference(so, "root", root.gameObject);
            SerializedUtil.SetReference(so, "titleText", title);
            SerializedUtil.SetReference(so, "scoreText", score);
            SerializedUtil.SetReference(so, "statsText", stats);
            SerializedUtil.SetReference(so, "rematchButton", rematch);
            SerializedUtil.SetReference(so, "menuButton", menu);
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

        public static void BuildPause(Transform parent)
        {
            Button pause = UiFactory.AddButton(parent, "PauseButton", "II", 44, UiTheme.SteelLight);
            UiFactory.Place((RectTransform)pause.transform, UiAnchor.TopRight, new Vector2(-30f, -30f), new Vector2(110f, 96f));
            RectTransform host = UiFactory.CreateRect("PausePanel", parent);
            UiFactory.Stretch(host);
            RectTransform root = CreateDimmedRoot(host);
            RectTransform panel = CreatePanel(root, new Vector2(700f, 700f));
            AddCentered(panel, "TitleText", "PAUSED", 64, UiAnchor.TopCenter, new Vector2(0f, -40f), new Vector2(600f, 84f));
            Button resume = AddButton(panel, "ResumeButton", "RESUME", UiAnchor.TopCenter, new Vector2(0f, -170f), new Vector2(480f, 110f));
            Button restart = AddSmallButton(panel, "RestartButton", "RESTART", UiAnchor.TopCenter, new Vector2(0f, -320f), new Vector2(480f, 100f));
            Button menu = AddSmallButton(panel, "PauseMenuButton", "EXIT TO MENU", UiAnchor.TopCenter, new Vector2(0f, -450f), new Vector2(480f, 100f));
            PauseController controller = host.gameObject.AddComponent<PauseController>();
            SerializedObject so = SerializedUtil.Open(controller);
            SerializedUtil.SetReference(so, "root", root.gameObject);
            SerializedUtil.SetReference(so, "pauseButton", pause);
            SerializedUtil.SetReference(so, "resumeButton", resume);
            SerializedUtil.SetReference(so, "restartButton", restart);
            SerializedUtil.SetReference(so, "menuButton", menu);
            SerializedUtil.Apply(so);
        }

        public static QuitPanelView BuildQuit(Transform parent)
        {
            RectTransform host = UiFactory.CreateRect("QuitPanel", parent);
            UiFactory.Stretch(host);
            RectTransform root = CreateDimmedRoot(host);
            RectTransform panel = CreatePanel(root, new Vector2(760f, 420f));
            AddCentered(panel, "TitleText", "EXIT GAME?", 60, UiAnchor.TopCenter, new Vector2(0f, -50f), new Vector2(660f, 84f));
            Button yes = AddButton(panel, "QuitYesButton", "EXIT", UiAnchor.BottomCenter, new Vector2(-180f, 50f), new Vector2(300f, 110f));
            Button no = AddButton(panel, "QuitNoButton", "STAY", UiAnchor.BottomCenter, new Vector2(180f, 50f), new Vector2(300f, 110f));
            QuitPanelView view = host.gameObject.AddComponent<QuitPanelView>();
            SerializedObject so = SerializedUtil.Open(view);
            SerializedUtil.SetReference(so, "root", root.gameObject);
            SerializedUtil.SetReference(so, "yesButton", yes);
            SerializedUtil.SetReference(so, "noButton", no);
            SerializedUtil.Apply(so);
            return view;
        }

        public static SettingsPanelView BuildSettings(Transform parent)
        {
            RectTransform host = UiFactory.CreateRect("SettingsPanel", parent);
            UiFactory.Stretch(host);
            RectTransform root = CreateDimmedRoot(host);
            RectTransform panel = CreatePanel(root, new Vector2(900f, 960f));
            AddCentered(panel, "TitleText", "SETTINGS", 60, UiAnchor.TopCenter, new Vector2(0f, -40f), new Vector2(700f, 80f));
            Text[] labels = new Text[6];
            Button[] buttons = new Button[6];
            string[] names = { "Steering", "Assist", "Aim", "LeftHanded", "Haptics", "Graphics" };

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
            SerializedUtil.SetReference(so, "graphicsButton", buttons[5]);
            SerializedUtil.SetReference(so, "closeButton", close);
            SerializedUtil.SetReference(so, "steeringLabel", labels[0]);
            SerializedUtil.SetReference(so, "assistLabel", labels[1]);
            SerializedUtil.SetReference(so, "aimLabel", labels[2]);
            SerializedUtil.SetReference(so, "leftHandedLabel", labels[3]);
            SerializedUtil.SetReference(so, "hapticsLabel", labels[4]);
            SerializedUtil.SetReference(so, "graphicsLabel", labels[5]);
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
