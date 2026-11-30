using MautKaKuva.UI;
using MautKaKuva.UI.Toolkit;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace MautKaKuva.EditorTools
{
    public static class GarageSceneBuilder
    {
        private const string UxmlPath = ProjectPaths.UiToolkit + "/GarageUI.uxml";
        private const float RoomRadius = 14f;

        public static void Build()
        {
            AssetUtil.EnsureFolder(ProjectPaths.Scenes);
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SceneParts.CreateEventSystem();
            CreateCamera();
            CreateLighting();
            BuildRoom();
            Transform turntable = BuildPodium();
            BuildDecor();
            CreateUi(turntable);
            EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), ProjectPaths.GarageScene);
            SceneRegistry.Apply();
        }

        private static void CreateCamera()
        {
            GameObject go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            Camera camera = go.AddComponent<Camera>();
            go.AddComponent<AudioListener>();
            UnityEngine.Rendering.Universal.UniversalAdditionalCameraData data = go.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
            data.renderPostProcessing = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.05f, 0.03f, 0.1f);
            camera.fieldOfView = 32f;
            go.transform.position = new Vector3(6.4f, 2.9f, 8.8f);
            go.transform.LookAt(new Vector3(1.0f, 1.0f, 0f));
        }

        private static void CreateLighting()
        {
            GameObject go = new GameObject("Key Light");
            Light light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(0.9f, 0.88f, 1f);
            light.intensity = 1.7f;
            light.shadows = LightShadows.Soft;
            light.shadowStrength = 0.7f;
            go.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
            PostProcessingBuilder.AddGlobalVolume();
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.5f, 0.42f, 0.75f);
            RenderSettings.ambientEquatorColor = new Color(0.5f, 0.38f, 0.72f);
            RenderSettings.ambientGroundColor = new Color(0.12f, 0.09f, 0.2f);
            RenderSettings.fog = false;
        }

        private static Material Surface(string name, Color color, float metallic, float smoothness)
        {
            Material material = MaterialFactory.GetOrCreate(name, color);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material Glow(string name, Color color, float intensity)
        {
            Material material = Surface(name, color * 0.2f, 0f, 0.2f);
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * intensity);
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static void BuildRoom()
        {
            GameObject room = new GameObject("Showroom");
            Material floor = Surface("Garage_Floor", new Color(0.2f, 0.17f, 0.28f), 0.2f, 0.65f);
            Material wall = Surface("Garage_Wall", new Color(0.24f, 0.15f, 0.4f), 0f, 0.35f);
            Material cyan = Glow("Garage_NeonCyan", new Color(0.15f, 0.85f, 1f), 4.5f);
            Material magenta = Glow("Garage_NeonMagenta", new Color(1f, 0.25f, 0.8f), 4.2f);
            Material white = Glow("Garage_Ceiling", new Color(0.8f, 0.9f, 1f), 3.2f);
            PrimitiveFactory.Create(PrimitiveType.Cylinder, room.transform, "Floor", new Vector3(0f, -0.06f, 0f), new Vector3(RoomRadius * 2.4f, 0.06f, RoomRadius * 2.4f), floor);
            int panels = 28;
            float width = 2f * Mathf.PI * RoomRadius / panels + 0.1f;

            for (int i = 0; i < panels; i++)
            {
                float angle = 360f / panels * i;
                Vector3 direction = new Vector3(Mathf.Sin(angle * Mathf.Deg2Rad), 0f, Mathf.Cos(angle * Mathf.Deg2Rad));
                GameObject panel = PrimitiveFactory.Create(PrimitiveType.Cube, room.transform, "Wall" + i, direction * RoomRadius + Vector3.up * 4.5f, new Vector3(width, 9f, 0.5f), wall);
                panel.transform.localRotation = Quaternion.Euler(0f, angle, 0f);
                AddStrip(room.transform, direction, angle, 2.0f, width, cyan);
                AddStrip(room.transform, direction, angle, 5.6f, width, i % 2 == 0 ? magenta : cyan);
            }

            for (int i = 0; i < 14; i++)
            {
                float angle = 360f / 14 * i;
                Vector3 direction = new Vector3(Mathf.Sin(angle * Mathf.Deg2Rad), 0f, Mathf.Cos(angle * Mathf.Deg2Rad));
                GameObject light = PrimitiveFactory.Create(PrimitiveType.Cube, room.transform, "CeilingLight" + i, direction * 8.5f + Vector3.up * 8.6f, new Vector3(0.7f, 0.12f, 3.2f), white);
                light.transform.localRotation = Quaternion.Euler(0f, angle, 0f);
            }
        }

        private static void AddStrip(Transform parent, Vector3 direction, float angle, float height, float width, Material material)
        {
            GameObject strip = PrimitiveFactory.Create(PrimitiveType.Cube, parent, "Neon", direction * (RoomRadius - 0.3f) + Vector3.up * height, new Vector3(width, 0.22f, 0.1f), material);
            strip.transform.localRotation = Quaternion.Euler(0f, angle, 0f);
        }

        private static Transform BuildPodium()
        {
            GameObject podium = new GameObject("Podium");
            Material metal = Surface("Garage_Podium", new Color(0.1f, 0.09f, 0.14f), 0.7f, 0.75f);
            Material cyan = Glow("Garage_NeonCyan", new Color(0.15f, 0.85f, 1f), 3.2f);
            Material amber = Glow("Garage_NeonAmber", new Color(1f, 0.7f, 0.15f), 2.6f);
            PrimitiveFactory.Create(PrimitiveType.Cylinder, podium.transform, "Base", new Vector3(0f, 0.15f, 0f), new Vector3(8.2f, 0.15f, 8.2f), metal);
            PrimitiveFactory.Create(PrimitiveType.Cylinder, podium.transform, "RingCyan", new Vector3(0f, 0.32f, 0f), new Vector3(7.8f, 0.02f, 7.8f), cyan);
            PrimitiveFactory.Create(PrimitiveType.Cylinder, podium.transform, "Top", new Vector3(0f, 0.36f, 0f), new Vector3(7.3f, 0.02f, 7.3f), metal);
            PrimitiveFactory.Create(PrimitiveType.Cylinder, podium.transform, "RingAmber", new Vector3(0f, 0.04f, 0f), new Vector3(9.6f, 0.04f, 9.6f), amber);
            GameObject turntable = new GameObject("Turntable");
            turntable.transform.SetParent(podium.transform, false);
            turntable.transform.localPosition = new Vector3(0f, 0.37f, 0f);
            return turntable.transform;
        }

        private static void BuildDecor()
        {
            GameObject decor = new GameObject("Decor");
            Place(decor.transform, LookPass.ThirdParty + "/Kenney/CarKit/debris-tire.fbx", new Vector3(-9f, 0f, 3f), 1.7f, 20f);
            Place(decor.transform, LookPass.ThirdParty + "/Kenney/CarKit/debris-tire.fbx", new Vector3(-8.3f, 0f, 4.3f), 1.7f, 70f);
            Place(decor.transform, LookPass.ThirdParty + "/Kenney/CarKit/cone.fbx", new Vector3(8.5f, 0f, -3.5f), 1.4f, 0f);
            Place(decor.transform, LookPass.ThirdParty + "/Kenney/CarKit/cone.fbx", new Vector3(9.4f, 0f, -1.2f), 1.4f, 0f);
            Place(decor.transform, LookPass.ThirdParty + "/Kenney/CarKit/box.fbx", new Vector3(-6.5f, 0f, -8f), 2.2f, 30f);
            Place(decor.transform, LookPass.ThirdParty + "/Kenney/RacingKit/barrierRed.fbx", new Vector3(5.5f, 0f, -9f), 4f, 160f);
            Place(decor.transform, LookPass.ThirdParty + "/Kenney/RacingKit/barrierWhite.fbx", new Vector3(8.5f, 0f, -7f), 4f, 140f);
        }

        private static void Place(Transform parent, string path, Vector3 position, float size, float yaw)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);

            if (prefab == null)
            {
                return;
            }

            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            instance.transform.position = position;
            instance.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            Bounds bounds = new Bounds();
            bool first = true;

            foreach (Renderer renderer in instance.GetComponentsInChildren<Renderer>())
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
            instance.transform.localScale = Vector3.one * (largest > 0.0001f ? size / largest : 1f);

            foreach (Collider collider in instance.GetComponentsInChildren<Collider>())
            {
                Object.DestroyImmediate(collider);
            }
        }

        private static void CreateUi(Transform turntable)
        {
            GameObject go = new GameObject("GarageUI");
            UIDocument document = go.AddComponent<UIDocument>();
            document.panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(ProjectPaths.UiToolkit + "/MenuPanelSettings.asset");
            document.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(UxmlPath);
            VehiclePreview preview = turntable.gameObject.AddComponent<VehiclePreview>();
            SerializedObject previewObject = SerializedUtil.Open(preview);
            SerializedUtil.SetReference(previewObject, "turntable", turntable);
            SerializedUtil.Apply(previewObject);
            GarageToolkitView view = go.AddComponent<GarageToolkitView>();
            SerializedObject so = SerializedUtil.Open(view);
            SerializedUtil.SetReference(so, "document", document);
            SerializedUtil.SetReference(so, "database", AssetDatabase.LoadAssetAtPath<Data.GameDatabase>(ProjectPaths.Database));
            SerializedUtil.SetReference(so, "preview", preview);
            SerializedUtil.SetReferences(so, "stickerSprites", PanelBuilder.LoadStickerSprites());
            SerializedUtil.Apply(so);
        }
    }
}
