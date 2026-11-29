using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class ShapeBaker
    {
        private const int Samples = 3;

        public static void Bake(string path, int size, Func<Vector2, Color> shader, float border, bool repeat = false)
        {
            Texture2D texture = Render(size, shader);
            File.WriteAllBytes(path, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            Configure(path, border, repeat);
        }

        private static Texture2D Render(int size, Func<Vector2, Color> shader)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    pixels[y * size + x] = Pixel(size, x, y, shader);
                }
            }

            texture.SetPixels(pixels);
            return texture;
        }

        private static Color Pixel(int size, int x, int y, Func<Vector2, Color> shader)
        {
            Color sum = Color.clear;
            float alpha = 0f;
            float half = size * 0.5f;

            for (int sy = 0; sy < Samples; sy++)
            {
                for (int sx = 0; sx < Samples; sx++)
                {
                    Vector2 point = new Vector2(x + (sx + 0.5f) / Samples - half, y + (sy + 0.5f) / Samples - half);
                    Color color = shader(point);
                    sum += new Color(color.r * color.a, color.g * color.a, color.b * color.a, 0f);
                    alpha += color.a;
                }
            }

            if (alpha <= 0f)
            {
                return Color.clear;
            }

            return new Color(sum.r / alpha, sum.g / alpha, sum.b / alpha, alpha / (Samples * Samples));
        }

        private static void Configure(string path, float border, bool repeat)
        {
            TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spriteBorder = new Vector4(border, border, border, border);
            importer.wrapMode = repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }
    }
}
