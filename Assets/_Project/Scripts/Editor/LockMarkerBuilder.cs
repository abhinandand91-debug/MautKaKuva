using MautKaKuva.Presentation;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.EditorTools
{
    public static class LockMarkerBuilder
    {
        private const float Size = 160f;
        private const float WorldScale = 0.014f;
        private const float Height = 1.3f;

        public static LockMarker Add(Transform car)
        {
            GameObject root = new GameObject("LockMarker", typeof(RectTransform), typeof(Canvas));
            root.transform.SetParent(car, false);
            root.transform.localPosition = new Vector3(0f, Height, 0f);
            root.transform.localScale = Vector3.one * WorldScale;
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 6;
            root.GetComponent<RectTransform>().sizeDelta = new Vector2(Size, Size);
            RectTransform icon = UiFactory.CreateRect("Icon", root.transform);
            icon.sizeDelta = new Vector2(Size, Size);
            UiFactory.AddSpriteImage(icon, UiSpriteFactory.Load(ProjectPaths.CrosshairSprite), new Color(1f, 0.25f, 0.2f, 0.95f), false);
            LockMarker marker = root.AddComponent<LockMarker>();
            root.SetActive(false);
            return marker;
        }
    }
}
