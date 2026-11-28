using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.EditorTools
{
    public enum UiAnchor
    {
        TopLeft,
        TopCenter,
        TopRight,
        Center,
        BottomLeft,
        BottomCenter,
        BottomRight
    }

    public static class UiFactory
    {
        public static RectTransform CreateRect(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        public static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        public static void Place(RectTransform rect, UiAnchor anchor, Vector2 position, Vector2 size)
        {
            Vector2 point = AnchorPoint(anchor);
            rect.anchorMin = point;
            rect.anchorMax = point;
            rect.pivot = point;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        public static Image AddImage(RectTransform rect, Color color, bool raycast)
        {
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            image.type = Image.Type.Sliced;
            image.color = color;
            image.raycastTarget = raycast;
            return image;
        }

        public static Image AddSlicedImage(RectTransform rect, Sprite sprite, Color color, bool raycast)
        {
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.type = Image.Type.Sliced;
            image.color = color;
            image.raycastTarget = raycast;
            return image;
        }

        public static Image AddSpriteImage(RectTransform rect, Sprite sprite, Color color, bool raycast)
        {
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.type = Image.Type.Simple;
            image.color = color;
            image.raycastTarget = raycast;
            return image;
        }

        public static Text AddText(Transform parent, string name, string content, int size, TextAnchor alignment)
        {
            RectTransform rect = CreateRect(name, parent);
            Text text = rect.gameObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = content;
            text.fontSize = size;
            text.alignment = alignment;
            text.color = UiTheme.Cream;
            text.fontStyle = FontStyle.Bold;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            AddOutline(text);
            return text;
        }

        private static void AddOutline(Text text)
        {
            Outline outline = text.gameObject.AddComponent<Outline>();
            outline.effectColor = UiTheme.TextOutline;
            outline.effectDistance = new Vector2(2f, -2f);
        }

        public static Button AddButton(Transform parent, string name, string label, int fontSize, Color color)
        {
            RectTransform rect = CreateRect(name, parent);
            Image image = AddSlicedImage(rect, UiSpriteFactory.Load(ProjectPaths.ButtonSprite), color, true);
            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            Text text = AddText(rect, "Label", label, fontSize, TextAnchor.MiddleCenter);
            Stretch(text.rectTransform);
            return button;
        }

        public static Canvas CreateCanvas(string name, int sortOrder, bool interactive)
        {
            GameObject go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler));
            Canvas canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortOrder;
            ConfigureScaler(go.GetComponent<CanvasScaler>());

            if (interactive)
            {
                go.AddComponent<GraphicRaycaster>();
            }

            return canvas;
        }

        private static void ConfigureScaler(CanvasScaler scaler)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
        }

        private static Vector2 AnchorPoint(UiAnchor anchor)
        {
            switch (anchor)
            {
                case UiAnchor.TopLeft:
                    return new Vector2(0f, 1f);
                case UiAnchor.TopCenter:
                    return new Vector2(0.5f, 1f);
                case UiAnchor.TopRight:
                    return new Vector2(1f, 1f);
                case UiAnchor.BottomLeft:
                    return new Vector2(0f, 0f);
                case UiAnchor.BottomCenter:
                    return new Vector2(0.5f, 0f);
                case UiAnchor.BottomRight:
                    return new Vector2(1f, 0f);
                default:
                    return new Vector2(0.5f, 0.5f);
            }
        }
    }
}
