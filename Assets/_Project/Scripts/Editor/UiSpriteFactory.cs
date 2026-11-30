using System.IO;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class UiSpriteFactory
    {
        private const int Size = 256;
        private const float RingThickness = 10f;

        public static void EnsureSprites()
        {
            AssetUtil.EnsureFolder(ProjectPaths.UiArt);
            WriteIfMissing(ProjectPaths.CircleSprite, false);
            WriteIfMissing(ProjectPaths.RingSprite, true);
            FixImportMode(ProjectPaths.CircleSprite);
            FixImportMode(ProjectPaths.RingSprite);
            BakeThemeSprites();
        }

        public static Sprite Load(string path)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static void BakeThemeSprites()
        {
            ShapeBaker.Bake(ProjectPaths.PanelSprite, 128, p => UiShapes.Panel(p, 64f, 22f, 4f, 0.95f, 0.62f, true), 28f);
            ShapeBaker.Bake(ProjectPaths.ButtonSprite, 128, p => UiShapes.Panel(p, 64f, 26f, 5f, 1f, 0.68f, false), 30f);
            ShapeBaker.Bake(ProjectPaths.CardSprite, 128, p => UiShapes.Panel(p, 64f, 14f, 3f, 0.95f, 0.8f, false), 18f);
            ShapeBaker.Bake(ProjectPaths.BarFrameSprite, 128, p => UiShapes.Panel(p, 64f, 22f, 4f, 0.2f, 0.1f, false), 28f);
            ShapeBaker.Bake(ProjectPaths.SolidSprite, 8, p => Color.white, 0f);
            ShapeBaker.Bake(ProjectPaths.HazardStripeSprite, 48, UiShapes.HazardStripe, 0f, true);
            ShapeBaker.Bake(ProjectPaths.DeathEmblemSprite, 256, p => UiShapes.Outlined(UiShapes.DeathEmblem(p, 0f), UiShapes.DeathEmblem(p, 4f)), 0f);
            ShapeBaker.Bake(ProjectPaths.BallEmblemSprite, 256, UiShapes.BallEmblem, 0f);
            ShapeBaker.Bake(ProjectPaths.HeartSprite, 128, p => UiShapes.Outlined(UiShapes.Heart(p, 0.9f), UiShapes.Heart(p, 1.05f)), 0f);
            StickerArt.Bake();
            ShapeBaker.Bake(ProjectPaths.StarSprite, 128, p => UiShapes.Outlined(UiShapes.Star(p, 0f), UiShapes.Star(p, 4f)), 0f);
            ShapeBaker.Bake(ProjectPaths.TurnArrowSprite, 128, p => UiShapes.Outlined(UiShapes.Arrow(p, 0f), UiShapes.Arrow(p, 4f)), 0f);
            BakeIcon("Bolt", UiShapes.Bolt);
            BakeIcon("Shield", UiShapes.ShieldIcon);
            BakeIcon("Blade", UiShapes.Blade);
            BakeIcon("Bullet", UiShapes.Bullet);
            BakeIcon("Dash", UiShapes.Dash);
            BakeIcon("Snowflake", UiShapes.Snowflake);
            BakeIcon("Flame", UiShapes.Flame);
            BakeIcon("Bomb", UiShapes.Bomb);
            BakeIcon("Plus", UiShapes.Plus);
            ShapeBaker.Bake(ProjectPaths.CrosshairSprite, 128, p => UiShapes.Outlined(UiShapes.Crosshair(p, 0f), UiShapes.Crosshair(p, 3.5f)), 0f);
        }

        private static void BakeIcon(string name, System.Func<Vector2, float, bool> shape)
        {
            ShapeBaker.Bake(ProjectPaths.IconPath(name), 128, p => UiShapes.Outlined(shape(p, 0f), shape(p, 4f)), 0f);
        }

        public static Sprite Circle()
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(ProjectPaths.CircleSprite);
        }

        public static Sprite Ring()
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(ProjectPaths.RingSprite);
        }

        private static void WriteIfMissing(string path, bool ring)
        {
            if (File.Exists(path))
            {
                return;
            }

            File.WriteAllBytes(path, CreateTexture(ring).EncodeToPNG());
            AssetDatabase.ImportAsset(path);
            ConfigureImport(path);
        }

        private static Texture2D CreateTexture(bool ring)
        {
            Texture2D texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[Size * Size];

            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    pixels[y * Size + x] = new Color(1f, 1f, 1f, Coverage(x, y, ring));
                }
            }

            texture.SetPixels(pixels);
            return texture;
        }

        private static float Coverage(int x, int y, bool ring)
        {
            float half = Size * 0.5f;
            float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(half, half));
            float outer = Mathf.Clamp01(half - 1f - distance);

            if (!ring)
            {
                return outer;
            }

            float inner = Mathf.Clamp01(distance - (half - 1f - RingThickness));
            return Mathf.Min(outer, inner);
        }

        private static void FixImportMode(string path)
        {
            TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);

            if (importer.spriteImportMode == SpriteImportMode.Single)
            {
                return;
            }

            ConfigureImport(path);
        }

        private static void ConfigureImport(string path)
        {
            TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
        }
    }
}
