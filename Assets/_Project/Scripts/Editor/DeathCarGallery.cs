using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class DeathCarGallery
    {
        public static void Run()
        {
            string folder = System.Environment.GetEnvironmentVariable("MKK_GALLERY_DIR");

            if (string.IsNullOrEmpty(folder))
            {
                return;
            }

            Directory.CreateDirectory(folder);
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Camera camera = CreateCamera();
            CreateLight();
            RenderTexture target = new RenderTexture(480, 300, 24);
            camera.targetTexture = target;

            string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { System.Environment.GetEnvironmentVariable("MKK_GALLERY_SOURCE") ?? "Assets/DeathCarAssets/Prefabs/Cars" });
            System.Array.Sort(guids, (a, b) => string.CompareOrdinal(AssetDatabase.GUIDToAssetPath(a), AssetDatabase.GUIDToAssetPath(b)));
            int index = 0;

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string filter = System.Environment.GetEnvironmentVariable("MKK_GALLERY_FILTER");

                if (!string.IsNullOrEmpty(filter) && !path.Contains(filter))
                {
                    continue;
                }

                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);

                if (prefab == null)
                {
                    continue;
                }

                GameObject car = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                Frame(car, camera);
                Save(camera, target, Path.Combine(folder, index.ToString("D2") + "_" + Path.GetFileNameWithoutExtension(path) + ".png"));
                Object.DestroyImmediate(car);
                index++;
            }
        }

        private static Camera CreateCamera()
        {
            GameObject go = new GameObject("GalleryCamera");
            Camera camera = go.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.16f, 0.17f, 0.2f);
            camera.fieldOfView = 30f;
            return camera;
        }

        private static void CreateLight()
        {
            GameObject go = new GameObject("GalleryLight");
            go.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
            Light light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.3f;
        }

        private static void Frame(GameObject car, Camera camera)
        {
            Bounds bounds = new Bounds(car.transform.position, Vector3.zero);
            bool first = true;

            foreach (Renderer renderer in car.GetComponentsInChildren<Renderer>())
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

            float distance = Mathf.Max(bounds.size.x, bounds.size.z, bounds.size.y) * 2.6f + 3f;
            Vector3 direction = new Vector3(0.75f, 0.45f, -0.75f).normalized;
            camera.transform.position = bounds.center + direction * distance;
            camera.transform.LookAt(bounds.center);
        }

        private static void Save(Camera camera, RenderTexture target, string path)
        {
            camera.Render();
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = target;
            Texture2D texture = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0f, 0f, target.width, target.height), 0, 0);
            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            RenderTexture.active = previous;
            Object.DestroyImmediate(texture);
        }
    }
}
