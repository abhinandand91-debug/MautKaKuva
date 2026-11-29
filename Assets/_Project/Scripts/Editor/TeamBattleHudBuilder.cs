using MautKaKuva.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.EditorTools
{
    public static class TeamBattleHudBuilder
    {
        private const int SquadSize = 4;
        private const float RowHeight = 40f;
        private const float RowGap = 8f;
        private const float RowWidth = 330f;
        private const float SquadTop = -138f;

        private static readonly Color BlueColor = new Color(0.25f, 0.5f, 1f);
        private static readonly Color RedColor = new Color(0.9f, 0.25f, 0.2f);

        private static readonly string[] CampaignNames =
        {
            "KillsText", "LivesText", "LevelLabel", "LevelPill", "KillsPill", "LivesPill", "KillsIcon", "LivesIcon", "HintPill"
        };

        private static readonly string[] HiddenNames = { "Slot1", "Slot1Shadow", "Slot1Text", "Slot1Cooldown" };

        public static TeamBattleHudView Build(HudBuilder hud)
        {
            RemoveCampaignParts(hud.StaticRoot);
            RemoveCampaignParts(hud.DynamicRoot);
            HideParts(hud.StaticRoot);
            HideParts(hud.DynamicRoot);
            hud.SlotLabels[0].text = "FIRE";
            BuildStaticFrames(hud.StaticRoot);
            Text blue = ScoreText(hud.DynamicRoot, "BlueScore", -250f, true);
            Text red = ScoreText(hud.DynamicRoot, "RedScore", 250f, false);
            Text clock = Label(hud.DynamicRoot, "Clock", "7:00", 56, UiAnchor.TopCenter, new Vector2(0f, -34f), new Vector2(260f, 70f));
            Text overtime = Label(hud.DynamicRoot, "Overtime", "OVERTIME", 28, UiAnchor.TopCenter, new Vector2(0f, -112f), new Vector2(300f, 40f));
            overtime.color = UiTheme.Orange;
            overtime.enabled = false;
            Text countdown = Label(hud.DynamicRoot, "Countdown", string.Empty, 260, UiAnchor.Center, new Vector2(0f, 120f), new Vector2(700f, 300f));
            Text banner = Label(hud.DynamicRoot, "Banner", string.Empty, 90, UiAnchor.Center, new Vector2(0f, 240f), new Vector2(1500f, 130f));
            Text status = Label(hud.DynamicRoot, "Status", string.Empty, 54, UiAnchor.Center, new Vector2(0f, -190f), new Vector2(1300f, 80f));
            status.GetComponent<Outline>().effectDistance = new Vector2(4f, -4f);
            BuildStress(hud.DynamicRoot, out GameObject stressRoot, out Image stressFill);
            Text[] names = new Text[SquadSize];
            Image[] fills = new Image[SquadSize];
            Text[] states = new Text[SquadSize];
            BuildSquad(hud.StaticRoot, hud.DynamicRoot, names, fills, states);
            return AddView(hud, blue, red, clock, overtime, countdown, banner, status, stressRoot, stressFill, names, fills, states);
        }

        private static void RemoveCampaignParts(Transform root)
        {
            foreach (string name in CampaignNames)
            {
                Transform part = Find(root, name);

                if (part != null)
                {
                    Object.DestroyImmediate(part.gameObject);
                }
            }
        }

        private static void HideParts(Transform root)
        {
            foreach (string name in HiddenNames)
            {
                Transform part = Find(root, name);

                if (part != null)
                {
                    part.gameObject.SetActive(false);
                }
            }
        }

        private static Transform Find(Transform root, string name)
        {
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == name)
                {
                    return child;
                }
            }

            return null;
        }

        private static void BuildStaticFrames(Transform root)
        {
            Pill(root, "BluePill", -250f, 220f, BlueColor * 0.55f);
            Pill(root, "RedPill", 250f, 220f, RedColor * 0.55f);
            Pill(root, "ClockPill", 0f, 280f, UiTheme.Steel);
            AddTeamLabel(root, "BLUE", -250f - 40f);
            AddTeamLabel(root, "RED", 250f - 30f);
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

        private static Text ScoreText(Transform root, string name, float x, bool blue)
        {
            Text text = Label(root, name, "0", 64, UiAnchor.TopCenter, new Vector2(x, -30f), new Vector2(200f, 76f));
            text.color = blue ? new Color(0.75f, 0.88f, 1f) : new Color(1f, 0.8f, 0.75f);
            return text;
        }

        private static void BuildStress(Transform root, out GameObject stressRoot, out Image fill)
        {
            RectTransform frame = UiFactory.CreateRect("StressFrame", root);
            UiFactory.Place(frame, UiAnchor.BottomCenter, new Vector2(0f, 150f), new Vector2(520f, 46f));
            UiFactory.AddSlicedImage(frame, UiSpriteFactory.Load(ProjectPaths.BarFrameSprite), Color.white, false);
            RectTransform fillRect = UiFactory.CreateRect("StressFill", frame);
            UiFactory.Stretch(fillRect);
            fillRect.offsetMin = new Vector2(8f, 8f);
            fillRect.offsetMax = new Vector2(-8f, -8f);
            fill = UiFactory.AddSpriteImage(fillRect, UiSpriteFactory.Load(ProjectPaths.SolidSprite), UiTheme.Orange, false);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            Text caption = Label(frame, "StressCaption", "TETHER STRESS", 22, UiAnchor.TopCenter, new Vector2(0f, 30f), new Vector2(400f, 28f));
            caption.color = UiTheme.Cream;
            stressRoot = frame.gameObject;
            stressRoot.SetActive(false);
        }

        private static void BuildSquad(Transform staticRoot, Transform dynamicRoot, Text[] names, Image[] fills, Text[] states)
        {
            for (int i = 0; i < SquadSize; i++)
            {
                float y = SquadTop - i * (RowHeight + RowGap);
                RectTransform back = UiFactory.CreateRect("SquadBack" + i, staticRoot);
                UiFactory.Place(back, UiAnchor.TopLeft, new Vector2(30f, y), new Vector2(RowWidth, RowHeight));
                back.pivot = new Vector2(0f, 1f);
                UiFactory.AddSlicedImage(back, UiSpriteFactory.Load(ProjectPaths.BarFrameSprite), Color.white, false);
                RectTransform fillRect = UiFactory.CreateRect("SquadFill" + i, dynamicRoot);
                UiFactory.Place(fillRect, UiAnchor.TopLeft, new Vector2(36f, y - 5f), new Vector2(RowWidth - 12f, RowHeight - 10f));
                fillRect.pivot = new Vector2(0f, 1f);
                fills[i] = UiFactory.AddSpriteImage(fillRect, UiSpriteFactory.Load(ProjectPaths.SolidSprite), Color.green, false);
                fills[i].type = Image.Type.Filled;
                fills[i].fillMethod = Image.FillMethod.Horizontal;
                names[i] = RowText(dynamicRoot, "SquadName" + i, TextAnchor.MiddleLeft, 44f, y);
                states[i] = RowText(dynamicRoot, "SquadState" + i, TextAnchor.MiddleRight, RowWidth - 20f, y);
            }
        }

        private static Text RowText(Transform root, string name, TextAnchor alignment, float x, float y)
        {
            Text text = UiFactory.AddText(root, name, string.Empty, 24, alignment);
            UiFactory.Place(text.rectTransform, UiAnchor.TopLeft, new Vector2(alignment == TextAnchor.MiddleLeft ? 44f : 40f, y), new Vector2(RowWidth - 24f, RowHeight));
            text.rectTransform.pivot = new Vector2(0f, 1f);
            return text;
        }

        private static Text Label(Transform parent, string name, string content, int size, UiAnchor anchor, Vector2 position, Vector2 dimensions)
        {
            Text text = UiFactory.AddText(parent, name, content, size, TextAnchor.MiddleCenter);
            UiFactory.Place(text.rectTransform, anchor, position, dimensions);
            text.rectTransform.pivot = new Vector2(0.5f, text.rectTransform.pivot.y);

            if (size >= 80)
            {
                text.GetComponent<Outline>().effectDistance = new Vector2(6f, -6f);
            }

            return text;
        }

        private static TeamBattleHudView AddView(HudBuilder hud, Text blue, Text red, Text clock, Text overtime, Text countdown, Text banner, Text status,
            GameObject stressRoot, Image stressFill, Text[] names, Image[] fills, Text[] states)
        {
            TeamBattleHudView view = hud.DynamicRoot.parent.gameObject.AddComponent<TeamBattleHudView>();
            SerializedObject so = SerializedUtil.Open(view);
            SerializedUtil.SetReference(so, "root", hud.DynamicRoot.gameObject);
            SerializedUtil.SetReference(so, "staticRoot", hud.StaticRoot.gameObject);
            SerializedUtil.SetReference(so, "blueScore", blue);
            SerializedUtil.SetReference(so, "redScore", red);
            SerializedUtil.SetReference(so, "clock", clock);
            SerializedUtil.SetReference(so, "overtime", overtime);
            SerializedUtil.SetReference(so, "countdown", countdown);
            SerializedUtil.SetReference(so, "banner", banner);
            SerializedUtil.SetReference(so, "status", status);
            SerializedUtil.SetReference(so, "healthFill", hud.HealthFill);
            SerializedUtil.SetReference(so, "healthText", hud.HealthText);
            SerializedUtil.SetReference(so, "stressRoot", stressRoot);
            SerializedUtil.SetReference(so, "stressFill", stressFill);
            SerializedUtil.SetReferences(so, "squadNames", names);
            SerializedUtil.SetReferences(so, "squadFills", fills);
            SerializedUtil.SetReferences(so, "squadStates", states);
            SerializedUtil.SetReferences(so, "slotTexts", new Object[] { hud.SlotTexts[0] });
            SerializedUtil.Apply(so);
            return view;
        }
    }
}
