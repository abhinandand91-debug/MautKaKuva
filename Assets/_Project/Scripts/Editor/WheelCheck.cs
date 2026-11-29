using System.IO;
using MautKaKuva.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class WheelCheck
    {
        public static void Run()
        {
            string folder = System.Environment.GetEnvironmentVariable("MKK_GALLERY_DIR");
            Directory.CreateDirectory(folder);
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject camObject = new GameObject("Cam");
            Camera camera = camObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.2f, 0.2f, 0.24f);
            camera.fieldOfView = 30f;
            GameObject lightObject = new GameObject("Light");
            lightObject.transform.rotation = Quaternion.Euler(60f, -30f, 0f);
            lightObject.AddComponent<Light>().type = LightType.Directional;
            RenderTexture target = new RenderTexture(520, 360, 24);
            camera.targetTexture = target;
            string log = "WHEELCHECK";

            foreach (string id in new[] { "buggy", "suv", "monster", "supercar", "tuktuk" })
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/CarView_" + id + ".prefab");
                GameObject car = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                foreach (Transform child in car.GetComponentsInChildren<Transform>(true))
                {
                    if (child.name == "Shield" || child.name == "BoostFlame" || child.name == "Flame" || child.name == "Shadow")
                    {
                        child.gameObject.SetActive(false);
                    }
                }

                WheelAnimator animator = car.GetComponentInChildren<WheelAnimator>();
                log += "\n  " + id + " " + Describe(animator);
                animator.Animate(8f, 1f, 1f);
                animator.Animate(8f, 1f, 1f);
                camObject.transform.position = new Vector3(0f, 11f, -2f);
                camObject.transform.LookAt(Vector3.zero);
                Save(camera, target, Path.Combine(folder, id + "_top.png"));
                camObject.transform.position = new Vector3(6f, 3.5f, 6f);
                camObject.transform.LookAt(new Vector3(0f, 0.6f, 0f));
                Save(camera, target, Path.Combine(folder, id + "_side.png"));
                Object.DestroyImmediate(car);
            }

            Debug.Log(log);
        }

        private static string Describe(WheelAnimator animator)
        {
            SerializedObject so = new SerializedObject(animator);
            string text = "spinners=";
            SerializedProperty spinners = so.FindProperty("spinners");

            for (int i = 0; i < spinners.arraySize; i++)
            {
                Transform t = (Transform)spinners.GetArrayElementAtIndex(i).objectReferenceValue;
                text += t.name + "(" + t.localPosition.z.ToString("F1") + ") ";
            }

            text += " steerers=";
            SerializedProperty steerers = so.FindProperty("steerers");

            for (int i = 0; i < steerers.arraySize; i++)
            {
                Transform t = (Transform)steerers.GetArrayElementAtIndex(i).objectReferenceValue;
                text += t.name + "/" + t.GetChild(0).name + " ";
            }

            return text + " radius=" + so.FindProperty("wheelRadius").floatValue.ToString("F2");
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
