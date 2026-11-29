using MautKaKuva.Flow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.EditorTools
{
    public static class BootSceneBuilder
    {
        private static readonly string[] Tips =
        {
            "Freeze an enemy, ram it to hook it on, then drag it into a hazard pad.",
            "The freeze timer keeps running while you tow. Be quick.",
            "Slide through corners. Pull back on the stick to brake hard.",
            "Direction steering is in Settings if tank controls feel awkward.",
            "A hard hit while towing drops the car. Protect your hook.",
            "In Car Football, boost pads refill your boost. Grab them often.",
            "Dash to win a 50 50 ball. It costs a little boost.",
            "Tap the lock button to lock onto the nearest enemy. Tap again to switch target.",
            "The radar in the corner shows frozen cars in cyan and hazard pads in yellow.",
            "Try the Hood Cam from the camera button for a driver's view.",
            "Paint your car and add a sticker in the Garage."
        };

        private static readonly string[] ArenaNames = { "DESERT PIT", "NEON CITY", "FROZEN DOCK", "CANYON RIM" };

        public static void Build()
        {
            AssetUtil.EnsureFolder(ProjectPaths.Scenes);
            ControlAssetsBuilder.Build();
            ArtTextures.EnsureBaked();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SceneParts.CreateUiCamera();
            Canvas canvas = UiFactory.CreateCanvas("BootCanvas", 0, false);
            RectTransform root = UiFactory.CreateRect("Root", canvas.transform);
            UiFactory.Stretch(root);
            CanvasGroup fade = root.gameObject.AddComponent<CanvasGroup>();
            UiBackdrop.Build(root);
            BuildLogo(root);
            BuildArenas(root);
            BuildProgress(root, fade);
            EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), ProjectPaths.BootScene);
        }

        private static void BuildLogo(Transform root)
        {
            Text title = UiFactory.AddText(root, "Title", "MAUT KA KUVA", 170, TextAnchor.MiddleCenter);
            UiFactory.Place(title.rectTransform, UiAnchor.Center, new Vector2(0f, 190f), new Vector2(1700f, 220f));
            title.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            Heavy(title, 6f);
            Text tag = UiFactory.AddText(root, "Tagline", "DRIVE   FREEZE   DROP", 54, TextAnchor.MiddleCenter);
            tag.color = UiTheme.Orange;
            UiFactory.Place(tag.rectTransform, UiAnchor.Center, new Vector2(0f, 50f), new Vector2(1400f, 80f));
            tag.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            Text sub = UiFactory.AddText(root, "Games", "WELL OF DEATH   +   CAR FOOTBALL", 36, TextAnchor.MiddleCenter);
            UiFactory.Place(sub.rectTransform, UiAnchor.Center, new Vector2(0f, -30f), new Vector2(1400f, 60f));
            sub.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        }

        private static void BuildArenas(Transform root)
        {
            const float width = 330f;
            const float gap = 24f;
            float start = -(ArenaNames.Length * width + (ArenaNames.Length - 1) * gap) * 0.5f + width * 0.5f;

            for (int i = 0; i < ArenaNames.Length; i++)
            {
                bool open = i == 0;
                RectTransform chip = UiFactory.CreateRect("Arena" + i, root);
                UiFactory.Place(chip, UiAnchor.Center, new Vector2(start + i * (width + gap), -160f), new Vector2(width, 110f));
                chip.pivot = new Vector2(0.5f, 0.5f);
                Color tint = open ? new Color(1f, 0.72f, 0.3f, 1f) : new Color(0.35f, 0.37f, 0.42f, 0.9f);
                UiFactory.AddSlicedImage(chip, UiSpriteFactory.Load(ProjectPaths.CardSprite), tint, false);
                Text name = UiFactory.AddText(chip, "Name", ArenaNames[i], 34, TextAnchor.MiddleCenter);
                UiFactory.Place(name.rectTransform, UiAnchor.Center, new Vector2(0f, 16f), new Vector2(width - 20f, 46f));
                name.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                Text status = UiFactory.AddText(chip, "Status", open ? "OPEN" : "COMING SOON", 24, TextAnchor.MiddleCenter);
                UiFactory.Place(status.rectTransform, UiAnchor.Center, new Vector2(0f, -26f), new Vector2(width - 20f, 36f));
                status.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                status.color = open ? UiTheme.Cream : new Color(0.75f, 0.77f, 0.82f);
            }
        }

        private static void Heavy(Text text, float distance)
        {
            Outline outline = text.GetComponent<Outline>();
            outline.effectDistance = new Vector2(distance, -distance);
        }

        private static void BuildProgress(Transform root, CanvasGroup fade)
        {
            RectTransform frame = UiFactory.CreateRect("BarFrame", root);
            UiFactory.Place(frame, UiAnchor.BottomCenter, new Vector2(0f, 150f), new Vector2(1000f, 64f));
            UiFactory.AddSlicedImage(frame, UiSpriteFactory.Load(ProjectPaths.BarFrameSprite), Color.white, false);
            Image fill = BuildFill(root);
            Text percent = UiFactory.AddText(root, "Percent", "0%", 32, TextAnchor.MiddleCenter);
            UiFactory.Place(percent.rectTransform, UiAnchor.BottomCenter, new Vector2(0f, 152f), new Vector2(300f, 60f));
            Text tip = UiFactory.AddText(root, "Tip", string.Empty, 32, TextAnchor.MiddleCenter);
            UiFactory.Place(tip.rectTransform, UiAnchor.BottomCenter, new Vector2(0f, 240f), new Vector2(1600f, 60f));
            RectTransform spinner = BuildSpinner(root);
            Text version = UiFactory.AddText(root, "Version", "v" + PlayerSettings.bundleVersion, 26, TextAnchor.MiddleRight);
            UiFactory.Place(version.rectTransform, UiAnchor.BottomRight, new Vector2(-30f, 64f), new Vector2(300f, 40f));
            AddLoader(root.gameObject, fill, percent, tip, fade, spinner);
        }

        private static Image BuildFill(Transform root)
        {
            RectTransform rect = UiFactory.CreateRect("BarFill", root);
            UiFactory.Place(rect, UiAnchor.BottomCenter, new Vector2(0f, 158f), new Vector2(984f, 48f));
            Image fill = UiFactory.AddSpriteImage(rect, UiSpriteFactory.Load(ProjectPaths.SolidSprite), UiTheme.Orange, false);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillAmount = 0f;
            return fill;
        }

        private static RectTransform BuildSpinner(Transform root)
        {
            RectTransform ring = UiFactory.CreateRect("Spinner", root);
            UiFactory.Place(ring, UiAnchor.BottomCenter, new Vector2(-590f, 148f), new Vector2(76f, 76f));
            UiFactory.AddSpriteImage(ring, UiSpriteFactory.Ring(), UiTheme.Cream, false);
            RectTransform dot = UiFactory.CreateRect("Dot", ring);
            UiFactory.Place(dot, UiAnchor.TopCenter, new Vector2(0f, 6f), new Vector2(18f, 18f));
            UiFactory.AddSpriteImage(dot, UiSpriteFactory.Circle(), UiTheme.Orange, false);
            return ring;
        }

        private static void AddLoader(GameObject host, Image fill, Text percent, Text tip, CanvasGroup fade, RectTransform spinner)
        {
            BootLoader loader = host.AddComponent<BootLoader>();
            SerializedObject so = SerializedUtil.Open(loader);
            SerializedUtil.SetReference(so, "barFill", fill);
            SerializedUtil.SetReference(so, "percentText", percent);
            SerializedUtil.SetReference(so, "tipText", tip);
            SerializedUtil.SetReference(so, "fade", fade);
            SerializedUtil.SetReference(so, "spinner", spinner);
            SerializedProperty tips = so.FindProperty("tips");
            tips.arraySize = Tips.Length;

            for (int i = 0; i < Tips.Length; i++)
            {
                tips.GetArrayElementAtIndex(i).stringValue = Tips[i];
            }

            SerializedUtil.Apply(so);
        }
    }
}
