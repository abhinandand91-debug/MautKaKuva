using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.EditorTools
{
    public sealed class HealthBarParts
    {
        public GameObject Root;
        public Image Fill;
    }

    public static class HealthBarBuilder
    {
        private const float Width = 200f;
        private const float Height = 26f;
        private const float WorldScale = 0.0075f;
        private const float CarHeight = 2.5f;
        private const float FreezeMark = 0.2f;

        public static HealthBarParts Add(Transform car, float height = CarHeight)
        {
            GameObject root = new GameObject("HealthBar", typeof(RectTransform), typeof(Canvas));
            root.transform.SetParent(car, false);
            root.transform.localPosition = new Vector3(0f, height, 0f);
            root.transform.localScale = Vector3.one * WorldScale;
            ConfigureCanvas(root);
            Sprite solid = UiSpriteFactory.Load(ProjectPaths.SolidSprite);
            AddBar(root.transform, "Back", solid, Width + 8f, Height + 8f, new Color(0f, 0f, 0f, 0.7f));
            Image fill = AddBar(root.transform, "Fill", solid, Width, Height, new Color(0.9f, 0.25f, 0.2f));
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            AddFreezeMark(root.transform, solid);
            return new HealthBarParts { Root = root, Fill = fill };
        }

        private static void ConfigureCanvas(GameObject root)
        {
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 4;
            root.GetComponent<RectTransform>().sizeDelta = new Vector2(Width, Height);
        }

        private static Image AddBar(Transform parent, string name, Sprite sprite, float width, float height, Color color)
        {
            RectTransform rect = UiFactory.CreateRect(name, parent);
            rect.sizeDelta = new Vector2(width, height);
            return UiFactory.AddSpriteImage(rect, sprite, color, false);
        }

        private static void AddFreezeMark(Transform parent, Sprite solid)
        {
            RectTransform mark = UiFactory.CreateRect("FreezeMark", parent);
            mark.sizeDelta = new Vector2(4f, Height + 12f);
            mark.anchoredPosition = new Vector2(-Width * 0.5f + Width * FreezeMark, 0f);
            UiFactory.AddSpriteImage(mark, solid, new Color(0.6f, 0.95f, 1f), false);
        }
    }
}
