using MautKaKuva.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.EditorTools
{
    public static class FootballHudBuilder
    {
        private static readonly Color BlueColor = new Color(0.25f, 0.5f, 1f);
        private static readonly Color OrangeColor = new Color(1f, 0.58f, 0.14f);

        public static FootballHudView Build(HudBuilder hud)
        {
            hud.SlotLabels[0].text = string.Empty;
            hud.SlotLabels[1].text = string.Empty;
            SetIcon(hud.SlotIcons[0], "Bolt");
            SetIcon(hud.SlotIcons[1], "Dash");
            BuildStaticFrames(hud.StaticRoot);
            Text blue = ScoreText(hud.DynamicRoot, "BlueScore", -250f, BlueColor);
            Text orange = ScoreText(hud.DynamicRoot, "OrangeScore", 250f, OrangeColor);
            Text clock = Label(hud.DynamicRoot, "Clock", "3:00", 56, UiAnchor.TopCenter, new Vector2(0f, -34f), new Vector2(260f, 70f));
            Text overtime = Label(hud.DynamicRoot, "Overtime", "OVERTIME", 28, UiAnchor.TopCenter, new Vector2(0f, -112f), new Vector2(300f, 40f));
            overtime.color = UiTheme.Orange;
            overtime.enabled = false;
            Text countdown = Label(hud.DynamicRoot, "Countdown", string.Empty, 260, UiAnchor.Center, new Vector2(0f, 120f), new Vector2(700f, 300f));
            Text banner = Label(hud.DynamicRoot, "Banner", string.Empty, 120, UiAnchor.Center, new Vector2(0f, 260f), new Vector2(1500f, 160f));
            Image boostFill = BuildBoostFill(hud.DynamicRoot);
            Text boostText = Label(hud.DynamicRoot, "BoostText", "35", 32, UiAnchor.BottomCenter, new Vector2(0f, 40f), new Vector2(300f, 44f));
            return AddView(hud, blue, orange, clock, overtime, countdown, banner, boostText, boostFill);
        }

        private static void SetIcon(Image icon, string name)
        {
            icon.sprite = UiSpriteFactory.Load(ProjectPaths.IconPath(name));
            icon.enabled = true;
            icon.color = Color.white;
        }

        private static void BuildStaticFrames(Transform root)
        {
            Pill(root, "BluePill", -250f, 220f, BlueColor * 0.55f);
            Pill(root, "OrangePill", 250f, 220f, OrangeColor * 0.55f);
            Pill(root, "ClockPill", 0f, 280f, UiTheme.Steel);
            RectTransform bar = UiFactory.CreateRect("BoostFrame", root);
            UiFactory.Place(bar, UiAnchor.BottomCenter, new Vector2(0f, 30f), new Vector2(540f, 64f));
            UiFactory.AddSlicedImage(bar, UiSpriteFactory.Load(ProjectPaths.BarFrameSprite), Color.white, false);
            AddTeamLabel(root, "BLUE", -250f - 70f);
            AddTeamLabel(root, "ORANGE", 250f - 56f);
        }

        private static void Pill(Transform root, string name, float x, float width, Color color)
        {
            RectTransform rect = UiFactory.CreateRect(name, root);
            UiFactory.Place(rect, UiAnchor.TopCenter, new Vector2(x, -24f), new Vector2(width, 84f));
            rect.pivot = new Vector2(0.5f, 1f);
            UiFactory.AddSlicedImage(rect, UiSpriteFactory.Load(ProjectPaths.PanelSprite), color, false);
            rect.SetAsFirstSibling();
        }

        private static void AddTeamLabel(Transform root, string text, float x)
        {
            Text label = Label(root, text + "Label", text, 24, UiAnchor.TopCenter, new Vector2(x, -96f), new Vector2(140f, 30f));
            label.color = UiTheme.Cream;
        }

        private static Text ScoreText(Transform root, string name, float x, Color color)
        {
            Text text = Label(root, name, "0", 72, UiAnchor.TopCenter, new Vector2(x, -28f), new Vector2(200f, 80f));
            text.color = color == BlueColor ? new Color(0.75f, 0.88f, 1f) : new Color(1f, 0.9f, 0.7f);
            return text;
        }

        private static Image BuildBoostFill(Transform root)
        {
            RectTransform rect = UiFactory.CreateRect("BoostFill", root);
            UiFactory.Place(rect, UiAnchor.BottomCenter, new Vector2(0f, 38f), new Vector2(524f, 48f));
            Image fill = UiFactory.AddSpriteImage(rect, UiSpriteFactory.Load(ProjectPaths.SolidSprite), UiTheme.Orange, false);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillAmount = 0.35f;
            rect.SetAsFirstSibling();
            return fill;
        }

        private static Text Label(Transform parent, string name, string content, int size, UiAnchor anchor, Vector2 position, Vector2 dimensions)
        {
            Text text = UiFactory.AddText(parent, name, content, size, TextAnchor.MiddleCenter);
            UiFactory.Place(text.rectTransform, anchor, position, dimensions);
            text.rectTransform.pivot = new Vector2(0.5f, text.rectTransform.pivot.y);

            if (size >= 100)
            {
                text.GetComponent<Outline>().effectDistance = new Vector2(6f, -6f);
            }

            return text;
        }

        private static FootballHudView AddView(HudBuilder hud, Text blue, Text orange, Text clock, Text overtime, Text countdown, Text banner, Text boostText, Image boostFill)
        {
            FootballHudView view = hud.DynamicRoot.parent.gameObject.AddComponent<FootballHudView>();
            SerializedObject so = SerializedUtil.Open(view);
            SerializedUtil.SetReference(so, "root", hud.DynamicRoot.gameObject);
            SerializedUtil.SetReference(so, "staticRoot", hud.StaticRoot.gameObject);
            SerializedUtil.SetReference(so, "blueScore", blue);
            SerializedUtil.SetReference(so, "orangeScore", orange);
            SerializedUtil.SetReference(so, "clock", clock);
            SerializedUtil.SetReference(so, "overtime", overtime);
            SerializedUtil.SetReference(so, "countdown", countdown);
            SerializedUtil.SetReference(so, "banner", banner);
            SerializedUtil.SetReference(so, "boostText", boostText);
            SerializedUtil.SetReference(so, "boostFill", boostFill);
            SerializedUtil.SetReferences(so, "slotTexts", hud.SlotTexts);
            SerializedUtil.SetReferences(so, "slotCooldowns", hud.Cooldowns);
            SerializedUtil.Apply(so);
            return view;
        }
    }
}
