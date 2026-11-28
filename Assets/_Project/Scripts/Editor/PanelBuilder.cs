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

            LoadoutPanelView view = host.gameObject.AddComponent<LoadoutPanelView>();
            WireLoadout(view, root.gameObject, level, budget, start, previous, next, list, itemPrefab);
            return view;
        }

        private static void WireLoadout(LoadoutPanelView view, GameObject root, Text level, Text budget, Button start, Button previous, Button next, Transform list, WeaponItemView itemPrefab)
        {
            SerializedObject so = SerializedUtil.Open(view);
            SerializedUtil.SetReference(so, "root", root);
            SerializedUtil.SetReference(so, "levelText", level);
            SerializedUtil.SetReference(so, "budgetText", budget);
            SerializedUtil.SetReference(so, "startButton", start);
            SerializedUtil.SetReference(so, "previousButton", previous);
            SerializedUtil.SetReference(so, "nextButton", next);
            SerializedUtil.SetReference(so, "listRoot", list);
            SerializedUtil.SetReference(so, "itemPrefab", itemPrefab);
            SerializedUtil.Apply(so);
        }

        public static ResultPanelView BuildResult(Transform parent)
        {
            RectTransform host = UiFactory.CreateRect("ResultPanel", parent);
            UiFactory.Stretch(host);
            RectTransform root = CreateDimmedRoot(host);
            RectTransform panel = CreatePanel(root, new Vector2(900f, 520f));
            Text title = AddCentered(panel, "TitleText", "LEVEL COMPLETE", 68, UiAnchor.TopCenter, new Vector2(0f, -70f), new Vector2(800f, 90f));
            Text detail = AddCentered(panel, "DetailText", "Kills: 0", 40, UiAnchor.Center, new Vector2(0f, 10f), new Vector2(800f, 60f));
            Button next = AddButton(panel, "ContinueButton", "CONTINUE", UiAnchor.BottomCenter, new Vector2(0f, 50f), new Vector2(380f, 90f));

            ResultPanelView view = host.gameObject.AddComponent<ResultPanelView>();
            SerializedObject so = SerializedUtil.Open(view);
            SerializedUtil.SetReference(so, "root", root.gameObject);
            SerializedUtil.SetReference(so, "titleText", title);
            SerializedUtil.SetReference(so, "detailText", detail);
            SerializedUtil.SetReference(so, "continueButton", next);
            SerializedUtil.Apply(so);
            return view;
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
