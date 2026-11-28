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

        private static void ConfigureImport(string path)
        {
            TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
        }
    }
}
