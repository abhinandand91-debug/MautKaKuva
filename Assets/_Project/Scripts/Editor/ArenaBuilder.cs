using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class ArenaBuilder
    {
        private const float DefaultRadius = 30f;
        private const int WallSegmentsPerUnit = 48;

        public static void Build(float radius = DefaultRadius)
        {
            float scale = radius / DefaultRadius;
            ArtTextures.EnsureBaked();
            GameObject arena = new GameObject("Arena");
            Material sand = LookPass.Sand != null ? LookPass.Sand : MaterialFactory.GetOrCreateTextured("ArenaSand", ProjectPaths.FloorTexture, Vector2.one, 0.05f);
            Material outer = MaterialFactory.GetOrCreateTextured(scale > 1f ? "OuterGroundWide" : "OuterGround", ProjectPaths.GroundTexture, new Vector2(30f * scale, 30f * scale), 0.02f);
            Material wall = LookPass.Concrete != null ? LookPass.Concrete : MaterialFactory.GetOrCreateTextured("ArenaWall", ProjectPaths.WallTexture, Vector2.one, 0.2f);
            PrimitiveFactory.Create(PrimitiveType.Cylinder, arena.transform, "Floor", new Vector3(0f, -0.05f, 0f), new Vector3(radius * 2f, 0.05f, radius * 2f), sand);
            PrimitiveFactory.Create(PrimitiveType.Plane, arena.transform, "OuterGround", new Vector3(0f, -0.2f, 0f), new Vector3(40f * scale, 1f, 40f * scale), outer);
            BuildWalls(arena.transform, wall, radius);
            ArenaDresser.Build(arena.transform, radius);
            MarkStatic(arena);
        }

        private static void BuildWalls(Transform parent, Material material, float radius)
        {
            float wallRadius = radius + 0.4f;
            int segments = Mathf.RoundToInt(WallSegmentsPerUnit * radius / DefaultRadius);
            float width = 2f * Mathf.PI * wallRadius / segments + 0.15f;

            for (int i = 0; i < segments; i++)
            {
                float angle = 360f / segments * i;
                Vector3 position = new Vector3(Mathf.Sin(angle * Mathf.Deg2Rad), 0f, Mathf.Cos(angle * Mathf.Deg2Rad)) * wallRadius;
                GameObject segment = PrimitiveFactory.Create(PrimitiveType.Cube, parent, "Wall", position + Vector3.up * 1.2f, new Vector3(width, 2.4f, 0.8f), material);
                segment.transform.localRotation = Quaternion.Euler(0f, angle, 0f);
            }
        }

        private static void MarkStatic(GameObject root)
        {
            foreach (Transform child in root.GetComponentsInChildren<Transform>())
            {
                child.gameObject.isStatic = true;
            }
        }
    }
}
