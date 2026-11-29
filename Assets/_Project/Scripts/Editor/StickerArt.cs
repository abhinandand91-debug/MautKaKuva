using System;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class StickerArt
    {
        private const int Size = 128;
        private const float Outline = 4f;

        private static readonly Vector2[] Bolt =
        {
            new Vector2(12f, 58f), new Vector2(-28f, -4f), new Vector2(-4f, -4f),
            new Vector2(-14f, -58f), new Vector2(30f, 8f), new Vector2(6f, 8f)
        };

        public static readonly string[] Paths =
        {
            ProjectPaths.UiArt + "/Sticker_Stripes.png",
            ProjectPaths.UiArt + "/Sticker_Star.png",
            ProjectPaths.UiArt + "/Sticker_Bolt.png",
            ProjectPaths.UiArt + "/Sticker_Skull.png"
        };

        public static void Bake()
        {
            BakeShape(Paths[0], Stripes);
            BakeShape(Paths[1], p => UiShapes.Star(p, 0f));
            BakeShape(Paths[2], InBolt);
            ShapeBaker.Bake(Paths[3], 256, p => UiShapes.Outlined(UiShapes.DeathEmblem(p, 0f), UiShapes.DeathEmblem(p, 4f)), 0f);
        }

        private static void BakeShape(string path, Func<Vector2, bool> shape)
        {
            ShapeBaker.Bake(path, Size, p => UiShapes.Outlined(shape(p), Grown(shape, p)), 0f);
        }

        private static bool Grown(Func<Vector2, bool> shape, Vector2 point)
        {
            for (int i = 0; i < 8; i++)
            {
                float angle = i * 45f * Mathf.Deg2Rad;
                Vector2 probe = point + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Outline;

                if (shape(probe))
                {
                    return true;
                }
            }

            return shape(point);
        }

        private static bool Stripes(Vector2 point)
        {
            float x = Mathf.Abs(point.x);
            return Mathf.Abs(point.y) < 56f && ((x > 8f && x < 22f) || (x > 30f && x < 38f));
        }

        private static bool InBolt(Vector2 point)
        {
            bool inside = false;

            for (int i = 0, j = Bolt.Length - 1; i < Bolt.Length; j = i++)
            {
                bool crosses = (Bolt[i].y > point.y) != (Bolt[j].y > point.y);

                if (crosses && point.x < (Bolt[j].x - Bolt[i].x) * (point.y - Bolt[i].y) / (Bolt[j].y - Bolt[i].y) + Bolt[i].x)
                {
                    inside = !inside;
                }
            }

            return inside;
        }
    }
}
