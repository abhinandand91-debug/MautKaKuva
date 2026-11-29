using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.EditorTools
{
    public sealed class FreezeTimerParts
    {
        public GameObject Root;
        public Image Fill;
        public Text Label;
    }

    public static class FreezeTimerBuilder
    {
        private const float CanvasSize = 200f;
        private const float WorldScale = 0.0062f;
        private const float Height = 2.9f;

        public static FreezeTimerParts Add(Transform car, float height = Height)
        {
            GameObject root = new GameObject("FreezeTimer", typeof(RectTransform), typeof(Canvas));
            root.transform.SetParent(car, false);
            root.transform.localPosition = new Vector3(0f, height, 0f);
            root.transform.localScale = Vector3.one * WorldScale;
            ConfigureCanvas(root);
            Sprite circle = UiSpriteFactory.Circle();
            AddDisc(root.transform, "Back", circle, CanvasSize, new Color(0f, 0f, 0f, 0.55f));
            Image fill = AddDisc(root.transform, "Fill", circle, CanvasSize, UiTheme.Cyan);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Radial360;
            fill.fillOrigin = (int)Image.Origin360.Top;
            fill.fillClockwise = false;
            AddDisc(root.transform, "Inner", circle, CanvasSize * 0.68f, new Color(0.08f, 0.1f, 0.14f, 0.92f));
            Text label = UiFactory.AddText(root.transform, "Seconds", "6", 84, TextAnchor.MiddleCenter);
            UiFactory.Stretch(label.rectTransform);
            root.SetActive(false);
            return new FreezeTimerParts { Root = root, Fill = fill, Label = label };
        }

        private static void ConfigureCanvas(GameObject root)
        {
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 5;
            RectTransform rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(CanvasSize, CanvasSize);
        }

        private static Image AddDisc(Transform parent, string name, Sprite sprite, float size, Color color)
        {
            RectTransform rect = UiFactory.CreateRect(name, parent);
            rect.sizeDelta = new Vector2(size, size);
            return UiFactory.AddSpriteImage(rect, sprite, color, false);
        }
    }
}
