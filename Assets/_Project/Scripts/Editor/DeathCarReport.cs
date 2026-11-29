using UnityEditor;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class DeathCarReport
    {
        public static void Run()
        {
            string report = "DEATHCARS";

            for (int i = 1; i <= 25; i++)
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/DeathCarAssets/Prefabs/Cars/Car_" + i + ".prefab");

                if (prefab == null)
                {
                    continue;
                }

                GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                Bounds bounds = new Bounds(Vector3.zero, Vector3.zero);
                bool first = true;

                foreach (Renderer renderer in instance.GetComponentsInChildren<Renderer>())
                {
                    bounds = first ? renderer.bounds : Encapsulate(bounds, renderer.bounds);
                    first = false;
                }

                Transform wheel = FindByPrefix(instance.transform, "FrontWheel_1");
                string wheelInfo = wheel != null ? " wheelLocal " + wheel.localPosition.ToString("F2") + " wheelRot " + wheel.localEulerAngles.ToString("F0") : string.Empty;
                report += "\n  Car_" + i + " size " + bounds.size.ToString("F2") + " min.y " + bounds.min.y.ToString("F2") + " center " + bounds.center.ToString("F2") + wheelInfo;
                Object.DestroyImmediate(instance);
            }

            Debug.Log(report);
        }

        private static Bounds Encapsulate(Bounds bounds, Bounds other)
        {
            bounds.Encapsulate(other);
            return bounds;
        }

        private static Transform FindByPrefix(Transform root, string prefix)
        {
            foreach (Transform child in root.GetComponentsInChildren<Transform>())
            {
                if (child.name.StartsWith(prefix))
                {
                    return child;
                }
            }

            return null;
        }
    }
}
