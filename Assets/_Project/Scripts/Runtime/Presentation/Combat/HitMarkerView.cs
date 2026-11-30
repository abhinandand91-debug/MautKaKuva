using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.Presentation
{
    public sealed class HitMarkerView : MonoBehaviour
    {
        private const float ShowSeconds = 0.14f;
        private const int TextureSize = 64;

        private Image image;
        private float remaining;
        private float duration = ShowSeconds;
        private Color shown;

        public bool Visible => remaining > 0f;

        public Color CurrentColor => shown;

        public static HitMarkerView Create(Transform parent)
        {
            GameObject canvasObject = new GameObject("CombatHud", typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(parent, false);
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;
            GameObject marker = new GameObject("HitMarker", typeof(RectTransform), typeof(Image));
            marker.transform.SetParent(canvasObject.transform, false);
            RectTransform rect = (RectTransform)marker.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.55f);
            rect.sizeDelta = new Vector2(84f, 84f);
            Image img = marker.GetComponent<Image>();
            img.raycastTarget = false;
            img.sprite = MakeSprite();
            img.color = Color.clear;
            HitMarkerView view = marker.AddComponent<HitMarkerView>();
            view.image = img;
            return view;
        }

        public void Show(HitFeedback kind)
        {
            shown = kind == HitFeedback.Damage ? new Color(1f, 0.95f, 0.85f, 1f) : (kind == HitFeedback.Freeze ? new Color(0.45f, 0.92f, 1f, 1f) : new Color(0.7f, 0.74f, 0.8f, 0.6f));
            duration = kind == HitFeedback.Blocked ? ShowSeconds * 0.7f : ShowSeconds;
            remaining = duration;
            image.color = shown;
            image.rectTransform.localScale = Vector3.one * 1.25f;
        }

        public void Hide()
        {
            remaining = 0f;
            image.color = Color.clear;
        }

        private void Update()
        {
            if (remaining <= 0f)
            {
                return;
            }

            remaining -= Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(remaining / duration);
            Color c = shown;
            c.a *= t;
            image.color = remaining > 0f ? c : Color.clear;
            image.rectTransform.localScale = Vector3.one * Mathf.Lerp(1f, 1.25f, t);
        }

        private static Sprite MakeSprite()
        {
            Texture2D texture = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[TextureSize * TextureSize];

            for (int y = 0; y < TextureSize; y++)
            {
                for (int x = 0; x < TextureSize; x++)
                {
                    float dx = x - TextureSize * 0.5f;
                    float dy = y - TextureSize * 0.5f;
                    bool diagonal = Mathf.Abs(Mathf.Abs(dx) - Mathf.Abs(dy)) < 3.2f && Mathf.Abs(dx) > 8f && Mathf.Abs(dx) < 28f;
                    pixels[y * TextureSize + x] = diagonal ? Color.white : Color.clear;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, TextureSize, TextureSize), new Vector2(0.5f, 0.5f));
        }
    }
}
