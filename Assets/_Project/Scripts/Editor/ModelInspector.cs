using System.Text;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class ModelInspector
    {
        public static void LogSportCar()
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SportCar/Prefabs/SportCar_1.prefab");
            GameObject instance = Object.Instantiate(prefab);
            StringBuilder text = new StringBuilder("SPORTCAR INSPECT\n");
            Renderer[] renderers = instance.GetComponentsInChildren<Renderer>(true);
            Bounds total = new Bounds(renderers[0].bounds.center, Vector3.zero);

            foreach (Renderer renderer in renderers)
            {
                total.Encapsulate(renderer.bounds);
                text.AppendLine(Describe(renderer));
            }

            text.AppendLine("TOTAL center " + total.center + " size " + total.size);
            Debug.Log(text.ToString());
            Object.DestroyImmediate(instance);
        }

        public static void LogWheel()
        {
            StringBuilder text = new StringBuilder("WHEEL INSPECT\n");

            foreach (string path in new[] { "Assets/SportCar/Prefabs/Wheels/Sport/Sport_Wheel_1.prefab", "Assets/SportCar/Prefabs/SportCar_1.prefab" })
            {
                GameObject instance = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path));
                text.AppendLine(path);

                foreach (Transform child in instance.GetComponentsInChildren<Transform>(true))
                {
                    MeshFilter filter = child.GetComponent<MeshFilter>();
                    Renderer renderer = child.GetComponent<Renderer>();
                    text.AppendLine("  " + Path(child) + " pos " + child.localPosition + " rot " + child.localEulerAngles + " scale " + child.localScale + " mesh " + (filter != null && filter.sharedMesh != null ? filter.sharedMesh.name + " " + filter.sharedMesh.bounds.size : "none") + (renderer != null ? " bounds " + renderer.bounds.size : string.Empty));
                }

                Object.DestroyImmediate(instance);
            }

            Debug.Log(text.ToString());
        }

        private static string Describe(Renderer renderer)
        {
            StringBuilder line = new StringBuilder();
            line.Append(Path(renderer.transform)).Append(" | center ").Append(renderer.bounds.center).Append(" size ").Append(renderer.bounds.size).Append(" | mats: ");

            for (int i = 0; i < renderer.sharedMaterials.Length; i++)
            {
                Material material = renderer.sharedMaterials[i];
                line.Append(i).Append("=").Append(material != null ? material.name : "null");
                line.Append(material != null && material.mainTexture != null ? "(tex)" : "(notex)").Append(" ");
            }

            return line.ToString();
        }

        private static string Path(Transform transform)
        {
            string path = transform.name;

            while (transform.parent != null)
            {
                transform = transform.parent;
                path = transform.name + "/" + path;
            }

            return path;
        }
    }
}
