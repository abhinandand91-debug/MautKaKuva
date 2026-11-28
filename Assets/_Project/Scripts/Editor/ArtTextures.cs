using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class ArtTextures
    {
        private static readonly Color SandLight = new Color(0.86f, 0.7f, 0.46f);
        private static readonly Color SandDark = new Color(0.66f, 0.5f, 0.3f);
        private static readonly Color Paint = new Color(0.95f, 0.88f, 0.7f);
        private static readonly Color Hazard = new Color(1f, 0.78f, 0.1f);
        private static readonly Color Black = new Color(0.07f, 0.06f, 0.05f);

        public static void EnsureBaked()
        {
            if (!System.IO.File.Exists(ProjectPaths.FloorTexture))
            {
                BakeAll();
            }
        }

        public static void BakeAll()
        {
            AssetUtil.EnsureFolder(ProjectPaths.TextureArt);
            TextureBaker.Bake(ProjectPaths.FloorTexture, 1024, Floor, false);
            TextureBaker.Bake(ProjectPaths.GroundTexture, 512, Ground, false);
            TextureBaker.Bake(ProjectPaths.WallTexture, 512, Wall, false);
            TextureBaker.Bake(ProjectPaths.PadPlateTexture, 512, PadPlate, false);
            TextureBaker.Bake(ProjectPaths.PadGrateTexture, 256, PadGrate, false);
            TextureBaker.Bake(ProjectPaths.ShadowTexture, 128, Shadow, true);
            TextureBaker.Bake(ProjectPaths.PuffTexture, 128, Puff, true);
        }

        private static Color Sand(float x, float y, float scale)
        {
            float broad = ProceduralNoise.Fbm(x * scale, y * scale, 4, 4096);
            float fine = ProceduralNoise.Fbm(x * scale * 9f, y * scale * 9f, 2, 4096);
            return Color.Lerp(SandDark, SandLight, Mathf.Clamp01(broad * 1.4f - 0.2f)) * (0.93f + fine * 0.12f);
        }

        private static Color Floor(Vector2 uv)
        {
            Vector2 d = uv - new Vector2(0.5f, 0.5f);
            float radius = d.magnitude * 2f;
            Color color = Sand(uv.x, uv.y, 6f);
            color = Rut(color, radius, 0.3f);
            color = Rut(color, radius, 0.58f);
            color = Rut(color, radius, 0.8f);
            color = DashedRing(color, d, radius);
            color = CenterMark(color, d, radius);
            return WallShade(color, radius);
        }

        private static Color Rut(Color color, float radius, float at)
        {
            float width = 0.012f;
            float t = Mathf.Clamp01(1f - Mathf.Abs(radius - at) / width);
            return Color.Lerp(color, color * 0.72f, t * 0.7f);
        }

        private static Color DashedRing(Color color, Vector2 d, float radius)
        {
            if (radius < 0.9f || radius > 0.918f)
            {
                return color;
            }

            float angle = Mathf.Atan2(d.y, d.x) / (Mathf.PI * 2f) + 0.5f;
            bool dash = Mathf.Repeat(angle * 48f, 1f) < 0.55f;
            return dash ? Color.Lerp(color, Paint, 0.85f) : color;
        }

        private static Color CenterMark(Color color, Vector2 d, float radius)
        {
            bool ring = Mathf.Abs(radius - 0.07f) < 0.006f;
            bool cross = (Mathf.Abs(d.x) < 0.004f || Mathf.Abs(d.y) < 0.004f) && radius < 0.14f;
            return ring || cross ? Color.Lerp(color, Paint, 0.8f) : color;
        }

        private static Color WallShade(Color color, float radius)
        {
            float t = Mathf.Clamp01((radius - 0.95f) / 0.05f);
            return Color.Lerp(color, color * 0.6f, t);
        }

        private static Color Ground(Vector2 uv)
        {
            float n = ProceduralNoise.Fbm(uv.x * 8f, uv.y * 8f, 4, 8);
            float fine = ProceduralNoise.Fbm(uv.x * 64f, uv.y * 64f, 2, 64);
            Color color = Color.Lerp(new Color(0.5f, 0.38f, 0.25f), new Color(0.66f, 0.52f, 0.34f), n);
            return color * (0.9f + fine * 0.2f);
        }

        private static Color Wall(Vector2 uv)
        {
            if (uv.y > 0.82f)
            {
                return HazardBand(uv);
            }

            float ridge = Mathf.Sin(uv.x * 60f) * 0.5f + 0.5f;
            float rust = ProceduralNoise.Fbm(uv.x * 6f, uv.y * 3f, 4, 4096);
            Color metal = Color.Lerp(new Color(0.42f, 0.27f, 0.17f), new Color(0.62f, 0.4f, 0.22f), rust);
            metal *= 0.8f + ridge * 0.25f;
            return uv.y < 0.1f ? metal * 0.55f : metal;
        }

        private static Color HazardBand(Vector2 uv)
        {
            float edge = Mathf.Min(uv.y - 0.82f, 1f - uv.y);

            if (edge < 0.012f)
            {
                return Black;
            }

            bool yellow = Mathf.Repeat((uv.x * 14f) + (uv.y * 4.5f), 1f) < 0.5f;
            return yellow ? Hazard : Black;
        }

        private static Color PadPlate(Vector2 uv)
        {
            Vector2 d = uv - new Vector2(0.5f, 0.5f);
            float radius = d.magnitude * 2f;

            if (radius > 1f)
            {
                return Black;
            }

            if (radius > 0.78f)
            {
                return PadStripe(d, radius);
            }

            float n = ProceduralNoise.Fbm(uv.x * 10f, uv.y * 10f, 3, 4096);
            return new Color(0.22f, 0.22f, 0.25f) * (0.85f + n * 0.3f);
        }

        private static Color PadStripe(Vector2 d, float radius)
        {
            if (radius > 0.97f || radius < 0.8f)
            {
                return Black;
            }

            float angle = Mathf.Atan2(d.y, d.x) / (Mathf.PI * 2f) + 0.5f;
            return Mathf.Repeat(angle * 36f + radius * 3f, 1f) < 0.5f ? Hazard : Black;
        }

        private static Color PadGrate(Vector2 uv)
        {
            float line = Mathf.Min(Mathf.Abs(Mathf.Repeat(uv.x * 8f, 1f) - 0.5f), Mathf.Abs(Mathf.Repeat(uv.y * 8f, 1f) - 0.5f));
            return line > 0.42f ? new Color(0.25f, 0.25f, 0.25f) : Color.white;
        }

        private static Color Shadow(Vector2 uv)
        {
            float radius = (uv - new Vector2(0.5f, 0.5f)).magnitude * 2f;
            float alpha = Mathf.Clamp01(1f - radius);
            return new Color(0f, 0f, 0f, alpha * alpha * 0.55f);
        }

        private static Color Puff(Vector2 uv)
        {
            float radius = (uv - new Vector2(0.5f, 0.5f)).magnitude * 2f;
            float alpha = Mathf.Clamp01(1f - radius);
            return new Color(1f, 1f, 1f, alpha * alpha * (3f - 2f * alpha));
        }
    }
}
