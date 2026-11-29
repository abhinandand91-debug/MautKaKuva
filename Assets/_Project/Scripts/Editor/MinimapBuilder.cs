using MautKaKuva.UI;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.EditorTools
{
    public static class MinimapBuilder
    {
        private const float Size = 230f;
        private const float DotSize = 14f;

        public static MinimapView Build(Transform parent, Vector2 position, UiAnchor anchor = UiAnchor.TopLeft)
        {
            RectTransform panel = UiFactory.CreateRect("Minimap", parent);
            UiFactory.Place(panel, anchor, position, new Vector2(Size, Size));
            UiFactory.AddSpriteImage(panel, UiSpriteFactory.Circle(), new Color(0.04f, 0.05f, 0.07f, 0.55f), false);
            RectTransform rim = UiFactory.CreateRect("Rim", panel);
            UiFactory.Stretch(rim);
            UiFactory.AddSpriteImage(rim, UiSpriteFactory.Ring(), UiTheme.Orange, false);
            RectTransform dotRoot = UiFactory.CreateRect("Dots", panel);
            dotRoot.anchorMin = dotRoot.anchorMax = new Vector2(0.5f, 0.5f);
            dotRoot.sizeDelta = Vector2.zero;
            RectTransform template = UiFactory.CreateRect("DotTemplate", dotRoot);
            template.anchorMin = template.anchorMax = new Vector2(0.5f, 0.5f);
            template.sizeDelta = new Vector2(DotSize, DotSize);
            Image dot = UiFactory.AddSpriteImage(template, UiSpriteFactory.Circle(), Color.white, false);
            template.gameObject.SetActive(false);
            MinimapView view = panel.gameObject.AddComponent<MinimapView>();
            UnityEditor.SerializedObject so = SerializedUtil.Open(view);
            SerializedUtil.SetReference(so, "dotRoot", dotRoot);
            SerializedUtil.SetReference(so, "dotTemplate", dot);
            SerializedUtil.SetFloat(so, "mapRadius", Size * 0.5f - 12f);
            SerializedUtil.Apply(so);
            return view;
        }
    }
}
