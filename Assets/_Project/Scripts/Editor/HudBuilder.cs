using MautKaKuva.Controls;
using MautKaKuva.Data;
using MautKaKuva.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.EditorTools
{
    public sealed class HudBuilder
    {
        private static readonly Vector2 Slot0Position = new Vector2(-430f, 230f);
        private static readonly Vector2 Slot1Position = new Vector2(-180f, 230f);
        private static readonly Vector2 SlotSize = new Vector2(220f, 220f);

        private readonly Transform staticParent;
        private readonly Transform dynamicParent;
        private RectTransform visualSpace;
        private RectTransform ring;
        private RectTransform knob;
        private CanvasGroup visualGroup;

        public JoystickView Joystick { get; private set; }
        public HoldButtonView Slot0 { get; private set; }
        public HoldButtonView Slot1 { get; private set; }
        public HudView Hud { get; private set; }
        public HudStaticView HudStatic { get; private set; }
        public Button CameraButton { get; private set; }

        public HudBuilder(Transform staticParent, Transform dynamicParent)
        {
            this.staticParent = staticParent;
            this.dynamicParent = dynamicParent;
        }

        public void Build()
        {
            BuildDynamic();
            BuildStatic();
        }

        private void BuildDynamic()
        {
            RectTransform host = UiFactory.CreateRect("HudDynamic", dynamicParent);
            UiFactory.Stretch(host);
            RectTransform root = UiFactory.CreateRect("Root", host);
            UiFactory.Stretch(root);

            Image fill = CreateHealthFill(root);
            Text healthText = CreateLabel(root, "HealthText", "200%", 30, UiAnchor.TopLeft, new Vector2(40f, -40f), new Vector2(540f, 44f), TextAnchor.MiddleCenter);
            Text kills = CreateLabel(root, "KillsText", "KILLS 0 / 1", 34, UiAnchor.TopCenter, new Vector2(26f, -103f), new Vector2(320f, 50f), TextAnchor.MiddleCenter);
            Text lives = CreateLabel(root, "LivesText", "LIVES 3", 34, UiAnchor.TopRight, new Vector2(-48f, -31f), new Vector2(220f, 50f), TextAnchor.MiddleRight);
            Text slot0 = CreateLabel(root, "Slot0Text", string.Empty, 32, UiAnchor.BottomRight, Slot0Position + new Vector2(0f, 120f), new Vector2(220f, 44f), TextAnchor.MiddleCenter);
            Text slot1 = CreateLabel(root, "Slot1Text", string.Empty, 32, UiAnchor.BottomRight, Slot1Position + new Vector2(0f, 120f), new Vector2(220f, 44f), TextAnchor.MiddleCenter);
            slot0.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            slot1.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            BuildJoystickVisual(root);

            Hud = host.gameObject.AddComponent<HudView>();
            WireHud(root.gameObject, fill, healthText, kills, lives, new Object[] { slot0, slot1 });
        }

        private void WireHud(GameObject root, Image fill, Text healthText, Text kills, Text lives, Object[] slotTexts)
        {
            UnityEditor.SerializedObject so = SerializedUtil.Open(Hud);
            SerializedUtil.SetReference(so, "root", root);
            SerializedUtil.SetReference(so, "healthFill", fill);
            SerializedUtil.SetReference(so, "healthText", healthText);
            SerializedUtil.SetReference(so, "killsText", kills);
            SerializedUtil.SetReference(so, "livesText", lives);
            SerializedUtil.SetReferences(so, "slotTexts", slotTexts);
            SerializedUtil.Apply(so);
        }

        private Image CreateHealthFill(Transform parent)
        {
            RectTransform rect = UiFactory.CreateRect("HealthFill", parent);
            UiFactory.Place(rect, UiAnchor.TopLeft, new Vector2(40f, -40f), new Vector2(540f, 44f));
            Image image = UiFactory.AddSpriteImage(rect, UiSpriteFactory.Load(ProjectPaths.SolidSprite), new Color(0.2f, 0.85f, 0.35f), false);
            image.type = Image.Type.Filled;
            image.fillMethod = Image.FillMethod.Horizontal;
            image.fillAmount = 1f;
            return image;
        }

        private void BuildJoystickVisual(Transform parent)
        {
            visualSpace = UiFactory.CreateRect("JoystickVisual", parent);
            UiFactory.Stretch(visualSpace);
            visualGroup = visualSpace.gameObject.AddComponent<CanvasGroup>();
            visualGroup.interactable = false;
            visualGroup.blocksRaycasts = false;
            ring = CreateCircle(visualSpace, "JoystickRing", UiSpriteFactory.Ring(), new Vector2(340f, 340f), new Color(1f, 1f, 1f, 0.85f));
            RectTransform fill = CreateCircle(ring, "Fill", UiSpriteFactory.Circle(), new Vector2(330f, 330f), new Color(1f, 1f, 1f, 0.12f));
            UiFactory.Stretch(fill);
            knob = CreateCircle(visualSpace, "JoystickKnob", UiSpriteFactory.Circle(), new Vector2(120f, 120f), new Color(1f, 1f, 1f, 0.9f));
        }

        private RectTransform CreateCircle(Transform parent, string name, Sprite sprite, Vector2 size, Color color)
        {
            RectTransform rect = UiFactory.CreateRect(name, parent);
            rect.sizeDelta = size;
            UiFactory.AddSpriteImage(rect, sprite, color, false);
            return rect;
        }

        private Text CreateLabel(Transform parent, string name, string content, int size, UiAnchor anchor, Vector2 position, Vector2 dimensions, TextAnchor alignment)
        {
            Text text = UiFactory.AddText(parent, name, content, size, alignment);
            UiFactory.Place(text.rectTransform, anchor, position, dimensions);
            return text;
        }

        private void BuildStatic()
        {
            RectTransform host = UiFactory.CreateRect("HudStatic", staticParent);
            UiFactory.Stretch(host);
            RectTransform root = UiFactory.CreateRect("Root", host);
            UiFactory.Stretch(root);

            BuildHealthFrame(root);
            Text level = CreateLabel(root, "LevelLabel", "LEVEL 1", 38, UiAnchor.TopCenter, new Vector2(0f, -30f), new Vector2(560f, 52f), TextAnchor.MiddleCenter);
            BuildJoystick(root);
            Text label0 = BuildSlot(root, "Slot0", Slot0Position, out HoldButtonView hold0);
            Text label1 = BuildSlot(root, "Slot1", Slot1Position, out HoldButtonView hold1);
            Slot0 = hold0;
            Slot1 = hold1;
            CameraButton = UiFactory.AddButton(root, "CameraButton", "CAMERA", 28, UiTheme.SteelLight);
            UiFactory.Place((RectTransform)CameraButton.transform, UiAnchor.TopRight, new Vector2(-30f, -102f), new Vector2(220f, 64f));

            HudStatic = host.gameObject.AddComponent<HudStaticView>();
            WireStatic(root.gameObject, level, new Object[] { label0, label1 });
        }

        private void WireStatic(GameObject root, Text level, Object[] slotLabels)
        {
            UnityEditor.SerializedObject so = SerializedUtil.Open(HudStatic);
            SerializedUtil.SetReference(so, "root", root);
            SerializedUtil.SetReference(so, "levelLabel", level);
            SerializedUtil.SetReferences(so, "slotLabels", slotLabels);
            SerializedUtil.Apply(so);
        }

        private void BuildHealthFrame(Transform parent)
        {
            RectTransform frame = UiFactory.CreateRect("HealthFrame", parent);
            UiFactory.Place(frame, UiAnchor.TopLeft, new Vector2(30f, -30f), new Vector2(560f, 64f));
            UiFactory.AddSlicedImage(frame, UiSpriteFactory.Load(ProjectPaths.BarFrameSprite), Color.white, false);
            CreateLabel(parent, "HealthCaption", "HEALTH", 22, UiAnchor.TopLeft, new Vector2(38f, -100f), new Vector2(300f, 30f), TextAnchor.MiddleLeft);
            BuildPill(parent, "LevelPill", UiAnchor.TopCenter, new Vector2(0f, -24f), new Vector2(560f, 64f));
            BuildPill(parent, "KillsPill", UiAnchor.TopCenter, new Vector2(0f, -96f), new Vector2(420f, 64f));
            BuildPill(parent, "LivesPill", UiAnchor.TopRight, new Vector2(-30f, -24f), new Vector2(300f, 64f));
            BuildIcon(parent, "KillsIcon", UiSpriteFactory.Load(ProjectPaths.CrosshairSprite), UiAnchor.TopCenter, new Vector2(-168f, -106f), UiTheme.Orange);
            BuildIcon(parent, "LivesIcon", UiSpriteFactory.Load(ProjectPaths.HeartSprite), UiAnchor.TopRight, new Vector2(-272f, -34f), UiTheme.Danger);
        }

        private void BuildPill(Transform parent, string name, UiAnchor anchor, Vector2 position, Vector2 size)
        {
            RectTransform rect = UiFactory.CreateRect(name, parent);
            UiFactory.Place(rect, anchor, position, size);
            UiFactory.AddSlicedImage(rect, UiSpriteFactory.Load(ProjectPaths.PanelSprite), UiTheme.Steel, false);
            rect.SetAsFirstSibling();
        }

        private void BuildIcon(Transform parent, string name, Sprite sprite, UiAnchor anchor, Vector2 position, Color color)
        {
            RectTransform rect = UiFactory.CreateRect(name, parent);
            UiFactory.Place(rect, anchor, position, new Vector2(44f, 44f));
            UiFactory.AddSpriteImage(rect, sprite, color, false);
        }

        private void BuildJoystick(Transform parent)
        {
            RectTransform zone = UiFactory.CreateRect("JoystickZone", parent);
            UiFactory.Place(zone, UiAnchor.BottomLeft, Vector2.zero, new Vector2(900f, 760f));
            UiFactory.AddImage(zone, Color.clear, true);
            Joystick = zone.gameObject.AddComponent<JoystickView>();
            UnityEditor.SerializedObject so = SerializedUtil.Open(Joystick);
            SerializedUtil.SetReference(so, "settings", AssetDatabase.LoadAssetAtPath<ControlSettingsData>(ProjectPaths.ControlSettings));
            SerializedUtil.SetReference(so, "zone", zone);
            SerializedUtil.SetReference(so, "visualSpace", visualSpace);
            SerializedUtil.SetReference(so, "ring", ring);
            SerializedUtil.SetReference(so, "knob", knob);
            SerializedUtil.SetReference(so, "visualGroup", visualGroup);
            SerializedUtil.Apply(so);
        }

        private Text BuildSlot(Transform parent, string name, Vector2 position, out HoldButtonView hold)
        {
            RectTransform shadow = UiFactory.CreateRect(name + "Shadow", parent);
            UiFactory.Place(shadow, UiAnchor.BottomRight, position + new Vector2(0f, -10f), SlotSize);
            shadow.pivot = new Vector2(0.5f, 0.5f);
            UiFactory.AddSpriteImage(shadow, UiSpriteFactory.Circle(), new Color(0f, 0f, 0f, 0.4f), false);
            RectTransform rect = UiFactory.CreateRect(name, parent);
            UiFactory.Place(rect, UiAnchor.BottomRight, position, SlotSize);
            rect.pivot = new Vector2(0.5f, 0.5f);
            UiFactory.AddImage(rect, Color.clear, true);
            CanvasGroup group = rect.gameObject.AddComponent<CanvasGroup>();
            RectTransform faceRect = UiFactory.CreateRect("Face", rect);
            UiFactory.Stretch(faceRect);
            Image face = UiFactory.AddSpriteImage(faceRect, UiSpriteFactory.Circle(), new Color(1f, 0.58f, 0.14f, 0.9f), false);
            RectTransform rimRect = UiFactory.CreateRect("Rim", faceRect);
            UiFactory.Stretch(rimRect);
            UiFactory.AddSpriteImage(rimRect, UiSpriteFactory.Ring(), UiTheme.Cream, false);
            hold = rect.gameObject.AddComponent<HoldButtonView>();
            WireHoldButton(hold, face, group, faceRect);
            Text label = UiFactory.AddText(faceRect, "Label", "-", 28, TextAnchor.MiddleCenter);
            UiFactory.Stretch(label.rectTransform);
            return label;
        }

        private void WireHoldButton(HoldButtonView hold, Image face, CanvasGroup group, RectTransform visual)
        {
            UnityEditor.SerializedObject so = SerializedUtil.Open(hold);
            SerializedUtil.SetReference(so, "face", face);
            SerializedUtil.SetReference(so, "group", group);
            SerializedUtil.SetReference(so, "visual", visual);
            SerializedUtil.Apply(so);
        }
    }
}
