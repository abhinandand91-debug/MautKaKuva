using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class ArenaBuilder
    {
        private const float Radius = 30f;
        private const int WallSegments = 48;

        public static void Build()
        {
            GameObject arena = new GameObject("Arena");
            Material sand = MaterialFactory.GetOrCreate("ArenaSand", new Color(0.7f, 0.5f, 0.3f));
            Material outer = MaterialFactory.GetOrCreate("OuterGround", new Color(0.55f, 0.42f, 0.28f));
            Material wall = MaterialFactory.GetOrCreate("ArenaWall", new Color(0.45f, 0.3f, 0.18f));
            PrimitiveFactory.Create(PrimitiveType.Cylinder, arena.transform, "Floor", new Vector3(0f, -0.05f, 0f), new Vector3(Radius * 2f, 0.05f, Radius * 2f), sand);
            PrimitiveFactory.Create(PrimitiveType.Plane, arena.transform, "OuterGround", new Vector3(0f, -0.2f, 0f), new Vector3(40f, 1f, 40f), outer);
            BuildWalls(arena.transform, wall);
            MarkStatic(arena);
        }

        private static void BuildWalls(Transform parent, Material material)
        {
            float wallRadius = Radius + 0.4f;
            float width = 2f * Mathf.PI * wallRadius / WallSegments + 0.15f;

            for (int i = 0; i < WallSegments; i++)
            {
                float angle = 360f / WallSegments * i;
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
