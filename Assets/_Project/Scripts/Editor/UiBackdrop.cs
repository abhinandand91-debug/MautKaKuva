using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.EditorTools
{
    public static class UiBackdrop
    {
        private const float StripeHeight = 48f;

        public static void Build(Transform parent)
        {
            RectTransform ground = UiFactory.CreateRect("Backdrop", parent);
            UiFactory.Stretch(ground);
            RawImage raw = ground.gameObject.AddComponent<RawImage>();
            raw.texture = AssetDatabase.LoadAssetAtPath<Texture2D>(ProjectPaths.GroundTexture);
            raw.uvRect = new Rect(0f, 0f, 5f, 2.8f);
            raw.color = new Color(0.5f, 0.42f, 0.34f);
            raw.raycastTarget = false;
            AddShade(parent);
            AddStripe(parent, "StripeTop", UiAnchor.TopCenter);
            AddStripe(parent, "StripeBottom", UiAnchor.BottomCenter);
        }

        private static void AddShade(Transform parent)
        {
            RectTransform shade = UiFactory.CreateRect("Shade", parent);
            UiFactory.Stretch(shade);
            Image image = UiFactory.AddSpriteImage(shade, UiSpriteFactory.Load(ProjectPaths.SolidSprite), new Color(0.05f, 0.03f, 0.02f, 0.55f), false);
            image.raycastTarget = false;
        }

        private static void AddStripe(Transform parent, string name, UiAnchor anchor)
        {
            RectTransform rect = UiFactory.CreateRect(name, parent);
            UiFactory.Place(rect, anchor, Vector2.zero, new Vector2(0f, StripeHeight));
            rect.anchorMin = new Vector2(0f, rect.anchorMin.y);
            rect.anchorMax = new Vector2(1f, rect.anchorMax.y);
            rect.offsetMin = new Vector2(0f, rect.offsetMin.y);
            rect.offsetMax = new Vector2(0f, rect.offsetMax.y);
            Image image = UiFactory.AddSpriteImage(rect, UiSpriteFactory.Load(ProjectPaths.HazardStripeSprite), Color.white, false);
            image.type = Image.Type.Tiled;
            image.raycastTarget = false;
        }
    }
}
