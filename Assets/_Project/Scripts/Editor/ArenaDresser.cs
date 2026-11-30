using UnityEditor;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class ArenaDresser
    {
        private const string Racing = LookPass.ThirdParty + "/Kenney/RacingKit/";
        private const string Car = LookPass.ThirdParty + "/Kenney/CarKit/";

        public static void Build(Transform parent, float radius, bool hasGoals = false)
        {
            GameObject root = new GameObject("Surroundings");
            root.transform.SetParent(parent, false);
            skipGoals = hasGoals;
            Ring(root.transform, "grandStandCovered", Racing, radius + 10f, 9, 12f, 0f, 180f);
            Ring(root.transform, "tentClosed", Racing, radius + 14f, 9, 6f, 20f, 180f);
            Ring(root.transform, "lightRedDouble", Racing, radius + 4.5f, 8, 9f, 22.5f, 180f);
            Ring(root.transform, "flagRed", Racing, radius + 3f, 12, 5f, 15f, 180f);
            Ring(root.transform, "flagGreen", Racing, radius + 3f, 12, 5f, 0f, 180f);
            Ring(root.transform, "billboard", Racing, radius + 16f, 4, 10f, 45f, 180f);
            Ring(root.transform, "debris-tire", Car, radius + 2.2f, 16, 1.6f, 7f, 0f);
            Ring(root.transform, "cone", Car, radius + 1.8f, 24, 1.3f, 3f, 0f);
            skipGoals = false;
            AddHorizonHaze(root.transform);

            if (!hasGoals)
            {
                AddRimStripe(root.transform, radius);
            }

            MarkStatic(root);
        }

        private static bool skipGoals;

        private static void AddRimStripe(Transform parent, float radius)
        {
            Material red = MaterialFactory.GetOrCreate("RimRed", new Color(0.82f, 0.14f, 0.1f));
            Material white = MaterialFactory.GetOrCreate("RimWhite", new Color(0.95f, 0.92f, 0.85f));
            float rimRadius = radius + 0.1f;
            int segments = Mathf.RoundToInt(64f * radius / 30f);
            float width = 2f * Mathf.PI * rimRadius / segments;

            for (int i = 0; i < segments; i++)
            {
                float angle = 360f / segments * i;
                Vector3 position = new Vector3(Mathf.Sin(angle * Mathf.Deg2Rad), 0f, Mathf.Cos(angle * Mathf.Deg2Rad)) * rimRadius;
                GameObject block = PrimitiveFactory.Create(PrimitiveType.Cube, parent, "Rim" + i, position + Vector3.up * 2.25f, new Vector3(width, 0.35f, 0.25f), i % 2 == 0 ? red : white);
                block.transform.localRotation = Quaternion.Euler(0f, angle, 0f);
            }
        }

        private static void AddHorizonHaze(Transform parent)
        {
            const int segments = 64;
            const float radius = 170f;
            const float bottom = -8f;
            const float top = 52f;
            Mesh mesh = new Mesh { name = "HorizonHaze" };
            Vector3[] vertices = new Vector3[(segments + 1) * 2];
            Vector2[] uv = new Vector2[vertices.Length];
            int[] triangles = new int[segments * 6];

            for (int i = 0; i <= segments; i++)
            {
                float angle = i / (float)segments * Mathf.PI * 2f;
                Vector3 direction = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
                vertices[i * 2] = direction * radius + Vector3.up * bottom;
                vertices[i * 2 + 1] = direction * radius + Vector3.up * top;
                uv[i * 2] = new Vector2(i / (float)segments, 0f);
                uv[i * 2 + 1] = new Vector2(i / (float)segments, 1f);
            }

            for (int i = 0; i < segments; i++)
            {
                int a = i * 2;
                triangles[i * 6] = a;
                triangles[i * 6 + 1] = a + 1;
                triangles[i * 6 + 2] = a + 2;
                triangles[i * 6 + 3] = a + 2;
                triangles[i * 6 + 4] = a + 1;
                triangles[i * 6 + 5] = a + 3;
            }

            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            GameObject haze = new GameObject("HorizonHaze", typeof(MeshFilter), typeof(MeshRenderer));
            haze.transform.SetParent(parent, false);
            haze.GetComponent<MeshFilter>().sharedMesh = mesh;
            MeshRenderer renderer = haze.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = LookPass.Haze;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        private static void Ring(Transform parent, string model, string folder, float ringRadius, int count, float targetSize, float offsetDegrees, float yawFix)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(folder + model + ".fbx");

            if (prefab == null)
            {
                Debug.LogWarning("Missing look-pass model " + folder + model);
                return;
            }

            float scale = ScaleFor(prefab, targetSize);

            for (int i = 0; i < count; i++)
            {
                float angle = offsetDegrees + 360f / count * i;

                if (skipGoals && (Mathf.Abs(Mathf.DeltaAngle(angle, 0f)) < 26f || Mathf.Abs(Mathf.DeltaAngle(angle, 180f)) < 26f))
                {
                    continue;
                }

                Vector3 position = new Vector3(Mathf.Sin(angle * Mathf.Deg2Rad), 0f, Mathf.Cos(angle * Mathf.Deg2Rad)) * ringRadius;
                GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
                instance.name = model + i;
                instance.transform.position = position;
                instance.transform.rotation = Quaternion.Euler(0f, angle + 180f + yawFix, 0f);
                instance.transform.localScale = Vector3.one * scale;
                StripColliders(instance);
            }
        }

        private static float ScaleFor(GameObject prefab, float targetSize)
        {
            Bounds bounds = new Bounds(Vector3.zero, Vector3.zero);
            bool first = true;

            foreach (Renderer renderer in prefab.GetComponentsInChildren<Renderer>())
            {
                if (first)
                {
                    bounds = renderer.bounds;
                    first = false;
                }
                else
                {
                    bounds.Encapsulate(renderer.bounds);
                }
            }

            float largest = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
            return largest > 0.0001f ? targetSize / largest : 1f;
        }

        private static void StripColliders(GameObject instance)
        {
            foreach (Collider collider in instance.GetComponentsInChildren<Collider>())
            {
                Object.DestroyImmediate(collider);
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
