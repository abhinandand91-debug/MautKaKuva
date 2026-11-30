using UnityEditor;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class FootballArenaBuilder
    {
        private const float Radius = 30f;
        private const int WallSegments = 48;
        private const float GoalHalfWidth = 6.5f;
        private const float GoalDepth = 7f;
        private const float MouthPaddingDegrees = 1f;

        private static readonly Color BlueGoal = new Color(0.25f, 0.5f, 1f);
        private static readonly Color OrangeGoal = new Color(1f, 0.55f, 0.12f);

        public static void Build()
        {
            ArtTextures.EnsureBaked();
            GameObject arena = new GameObject("Arena");
            Material floor = MaterialFactory.GetOrCreateTextured("FootballFloor", ProjectPaths.FootballFloorTexture, Vector2.one, 0.05f);
            Material outer = MaterialFactory.GetOrCreateTextured("OuterGround", ProjectPaths.GroundTexture, new Vector2(30f, 30f), 0.02f);
            Material wall = MaterialFactory.GetOrCreateTextured("ArenaWall", ProjectPaths.WallTexture, Vector2.one, 0.2f);
            PrimitiveFactory.Create(PrimitiveType.Cylinder, arena.transform, "Floor", new Vector3(0f, -0.05f, 0f), new Vector3(Radius * 2f, 0.05f, Radius * 2f), floor);
            PrimitiveFactory.Create(PrimitiveType.Plane, arena.transform, "OuterGround", new Vector3(0f, -0.2f, 0f), new Vector3(40f, 1f, 40f), outer);
            BuildWalls(arena.transform, wall);
            BuildGoal(arena.transform, 1f, OrangeGoal, "OrangeGoal");
            BuildGoal(arena.transform, -1f, BlueGoal, "BlueGoal");
            ArenaDresser.Build(arena.transform, Radius, true);
            MarkStatic(arena);
        }

        private static void BuildWalls(Transform parent, Material material)
        {
            float wallRadius = Radius + 0.4f;
            float width = 2f * Mathf.PI * wallRadius / WallSegments + 0.15f;
            float mouth = Mathf.Asin(GoalHalfWidth / wallRadius) * Mathf.Rad2Deg + MouthPaddingDegrees;

            for (int i = 0; i < WallSegments; i++)
            {
                float angle = 360f / WallSegments * i;

                if (IsInMouth(angle, mouth))
                {
                    continue;
                }

                Vector3 position = new Vector3(Mathf.Sin(angle * Mathf.Deg2Rad), 0f, Mathf.Cos(angle * Mathf.Deg2Rad)) * wallRadius;
                GameObject segment = PrimitiveFactory.Create(PrimitiveType.Cube, parent, "Wall", position + Vector3.up * 1.2f, new Vector3(width, 2.4f, 0.8f), material);
                segment.transform.localRotation = Quaternion.Euler(0f, angle, 0f);
            }
        }

        private static bool IsInMouth(float angle, float mouth)
        {
            float fromNorth = Mathf.Abs(Mathf.DeltaAngle(angle, 0f));
            float fromSouth = Mathf.Abs(Mathf.DeltaAngle(angle, 180f));
            return fromNorth < mouth || fromSouth < mouth;
        }

        private static void BuildGoal(Transform parent, float side, Color team, string name)
        {
            GameObject goal = new GameObject(name);
            goal.transform.SetParent(parent, false);
            Material paint = MaterialFactory.GetOrCreate(name + "Paint", team);
            Material post = MaterialFactory.GetOrCreate("GoalPost", new Color(0.95f, 0.95f, 0.92f));
            Material net = MaterialFactory.GetOrCreateTextured(name + "Net", ProjectPaths.PadGrateTexture, new Vector2(5f, 3f), 0.1f);
            net.color = Color.Lerp(Color.white, team, 0.55f);
            EditorUtility.SetDirty(net);
            AddSideWalls(goal.transform, side, paint);
            AddBackWall(goal.transform, side, paint);
            AddNet(goal.transform, side, net);
            AddPosts(goal.transform, side, post, paint);
        }

        private static void AddSideWalls(Transform parent, float side, Material paint)
        {
            float length = GoalDepth + 1.2f;
            float z = side * (Radius - 0.6f + length * 0.5f);

            foreach (float x in new[] { -(GoalHalfWidth + 0.4f), GoalHalfWidth + 0.4f })
            {
                PrimitiveFactory.Create(PrimitiveType.Cube, parent, "SideWall", new Vector3(x, 1.2f, z), new Vector3(0.8f, 2.4f, length), paint);
            }
        }

        private static void AddBackWall(Transform parent, float side, Material paint)
        {
            Vector3 position = new Vector3(0f, 1.2f, side * (Radius + GoalDepth + 0.4f));
            PrimitiveFactory.Create(PrimitiveType.Cube, parent, "BackWall", position, new Vector3(GoalHalfWidth * 2f + 1.6f, 2.4f, 0.8f), paint);
        }

        private static void AddNet(Transform parent, float side, Material net)
        {
            Vector3 position = new Vector3(0f, 0.04f, side * (Radius + GoalDepth * 0.5f));
            GameObject quad = PrimitiveFactory.Create(PrimitiveType.Quad, parent, "Net", position, new Vector3(GoalHalfWidth * 2f, GoalDepth, 1f), net);
            quad.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        }

        private static void AddPosts(Transform parent, float side, Material post, Material paint)
        {
            foreach (float x in new[] { -GoalHalfWidth, GoalHalfWidth })
            {
                PrimitiveFactory.Create(PrimitiveType.Cylinder, parent, "Post", new Vector3(x, 1.7f, side * Radius), new Vector3(0.8f, 1.7f, 0.8f), post);
            }

            PrimitiveFactory.Create(PrimitiveType.Cube, parent, "Crossbar", new Vector3(0f, 3.3f, side * Radius), new Vector3(GoalHalfWidth * 2f + 0.8f, 0.5f, 0.6f), paint);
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
