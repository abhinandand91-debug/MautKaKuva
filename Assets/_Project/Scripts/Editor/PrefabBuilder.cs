using System.Collections.Generic;
using MautKaKuva.Presentation;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class PrefabBuilder
    {
        public const string CarPath = ProjectPaths.Prefabs + "/CarView.prefab";
        public const string ProjectilePath = ProjectPaths.Prefabs + "/ProjectileView.prefab";
        public const string BombPath = ProjectPaths.Prefabs + "/BombView.prefab";
        public const string PadPath = ProjectPaths.Prefabs + "/PadView.prefab";
        public const string TowLinePath = ProjectPaths.Prefabs + "/TowLineView.prefab";

        public static void BuildAll()
        {
            AssetUtil.EnsureFolder(ProjectPaths.Prefabs);
            ArtTextures.BakeAll();
            BuildCar();
            BuildProjectile();
            BuildBomb();
            BuildPad();
            BuildTowLine();
            AssetDatabase.SaveAssets();
        }

        private static void BuildCar()
        {
            Material body = MaterialFactory.GetOrCreate("CarBody", Color.white);
            Material dark = MaterialFactory.GetOrCreate("DarkMetal", new Color(0.12f, 0.12f, 0.13f));
            Material boostMaterial = MaterialFactory.GetOrCreate("BoostFlame", new Color(1f, 0.55f, 0.1f));
            GameObject root = new GameObject("CarView");
            GameObject hull = PrimitiveFactory.Create(PrimitiveType.Cube, root.transform, "Hull", new Vector3(0f, 0.55f, 0f), new Vector3(1.8f, 0.6f, 3.2f), body);
            GameObject cabin = PrimitiveFactory.Create(PrimitiveType.Cube, root.transform, "Cabin", new Vector3(0f, 1.05f, -0.3f), new Vector3(1.4f, 0.5f, 1.4f), body);
            AddWheels(root.transform, dark);
            GameObject blade = PrimitiveFactory.Create(PrimitiveType.Cube, root.transform, "Blade", new Vector3(0f, 0.5f, 1.75f), new Vector3(2.2f, 0.5f, 0.3f), dark);
            GameObject gun = PrimitiveFactory.Create(PrimitiveType.Cylinder, root.transform, "Gun", new Vector3(0f, 1.3f, 0.8f), new Vector3(0.2f, 0.6f, 0.2f), dark);
            gun.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            GameObject boost = PrimitiveFactory.Create(PrimitiveType.Sphere, root.transform, "BoostFlame", new Vector3(0f, 0.6f, -1.9f), new Vector3(0.7f, 0.7f, 0.9f), boostMaterial);
            Material fireMaterial = MaterialFactory.GetOrCreate("FlameFire", new Color(1f, 0.4f, 0.05f));
            Material bubbleMaterial = MaterialFactory.GetOrCreateTransparent("ShieldBubble", new Color(0.3f, 0.7f, 1f, 0.3f));
            GameObject flame = PrimitiveFactory.Create(PrimitiveType.Sphere, root.transform, "Flame", new Vector3(0f, 0.7f, 3.4f), new Vector3(1.2f, 0.8f, 3.2f), fireMaterial);
            GameObject shield = PrimitiveFactory.Create(PrimitiveType.Sphere, root.transform, "Shield", new Vector3(0f, 0.8f, 0f), new Vector3(4.2f, 3.2f, 4.8f), bubbleMaterial);
            List<Renderer> tinted = CarArtBuilder.AddBodyDetails(root.transform);
            CarArtBuilder.AddShadow(root.transform);
            ParticleSystem dust = CarArtBuilder.AddDust(root.transform);
            ParticleSystem sparks = CarArtBuilder.AddSparks(root.transform);
            WireCar(root, hull, cabin, tinted, new[] { blade, gun, boost, flame, shield }, dust, sparks);
            Save(root, CarPath);
        }

        private static void AddWheels(Transform parent, Material material)
        {
            float[] xs = { -1.05f, 1.05f };
            float[] zs = { -1.1f, 1.1f };

            foreach (float x in xs)
            {
                foreach (float z in zs)
                {
                    GameObject wheel = PrimitiveFactory.Create(PrimitiveType.Cylinder, parent, "Wheel", new Vector3(x, 0.4f, z), new Vector3(0.8f, 0.2f, 0.8f), material);
                    wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                }
            }
        }

        private static void WireCar(GameObject root, GameObject hull, GameObject cabin, List<Renderer> extraTints, GameObject[] visuals, ParticleSystem dust, ParticleSystem sparks)
        {
            CarView view = root.AddComponent<CarView>();
            SerializedObject so = SerializedUtil.Open(view);
            List<Object> tints = new List<Object> { hull.GetComponent<Renderer>(), cabin.GetComponent<Renderer>() };
            tints.AddRange(extraTints);
            SerializedUtil.SetReferences(so, "tintRenderers", tints.ToArray());
            SerializedUtil.SetReference(so, "dust", dust);
            SerializedUtil.SetReference(so, "sparks", sparks);
            SerializedUtil.SetReference(so, "bladeVisual", visuals[0]);
            SerializedUtil.SetReference(so, "gunVisual", visuals[1]);
            SerializedUtil.SetReference(so, "boostVisual", visuals[2]);
            SerializedUtil.SetReference(so, "flameVisual", visuals[3]);
            SerializedUtil.SetReference(so, "shieldVisual", visuals[4]);
            SerializedUtil.Apply(so);
        }

        private static void BuildProjectile()
        {
            Material material = MaterialFactory.GetOrCreate("Projectile", new Color(1f, 0.9f, 0.2f));
            GameObject root = new GameObject("ProjectileView");
            PrimitiveFactory.Create(PrimitiveType.Sphere, root.transform, "Bullet", Vector3.zero, Vector3.one * 0.5f, material);
            root.AddComponent<ProjectileView>();
            Save(root, ProjectilePath);
        }

        private static void BuildBomb()
        {
            Material material = MaterialFactory.GetOrCreate("BombBody", new Color(0.6f, 0.1f, 0.1f));
            GameObject root = new GameObject("BombView");
            PrimitiveFactory.Create(PrimitiveType.Cylinder, root.transform, "Body", Vector3.zero, new Vector3(0.9f, 0.1f, 0.9f), material);
            root.AddComponent<BombView>();
            Save(root, BombPath);
        }

        private static void BuildPad()
        {
            Material plate = MaterialFactory.GetOrCreateTextured("PadPlate", ProjectPaths.PadPlateTexture, Vector2.one, 0.1f);
            Material light = MaterialFactory.GetOrCreateTextured("PadIndicator", ProjectPaths.PadGrateTexture, Vector2.one, 0.3f);
            GameObject root = new GameObject("PadView");
            PrimitiveFactory.Create(PrimitiveType.Cylinder, root.transform, "Plate", Vector3.zero, new Vector3(1f, 0.02f, 1f), plate);
            GameObject indicatorRoot = new GameObject("IndicatorRoot");
            indicatorRoot.transform.SetParent(root.transform, false);
            GameObject indicator = PrimitiveFactory.Create(PrimitiveType.Cylinder, indicatorRoot.transform, "Indicator", new Vector3(0f, 0.03f, 0f), new Vector3(0.7f, 0.02f, 0.7f), light);
            WirePad(root, indicator, indicatorRoot);
            Save(root, PadPath);
        }

        private static void BuildTowLine()
        {
            GameObject root = new GameObject("TowLineView");
            LineRenderer line = root.AddComponent<LineRenderer>();
            line.sharedMaterial = LineMaterial();
            line.useWorldSpace = true;
            line.numCapVertices = 4;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;
            TowLineView view = root.AddComponent<TowLineView>();
            SerializedObject so = SerializedUtil.Open(view);
            SerializedUtil.SetReference(so, "line", line);
            SerializedUtil.Apply(so);
            Save(root, TowLinePath);
        }

        private static Material LineMaterial()
        {
            string path = ProjectPaths.Materials + "/TowLine.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (material != null)
            {
                return material;
            }

            AssetUtil.EnsureFolder(ProjectPaths.Materials);
            material = new Material(Shader.Find("Sprites/Default"));
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void WirePad(GameObject root, GameObject indicator, GameObject indicatorRoot)
        {
            PadView view = root.AddComponent<PadView>();
            SerializedObject so = SerializedUtil.Open(view);
            SerializedUtil.SetReference(so, "indicator", indicator.GetComponent<Renderer>());
            SerializedUtil.SetReference(so, "indicatorRoot", indicatorRoot.transform);
            SerializedUtil.Apply(so);
        }

        private static void Save(GameObject root, string path)
        {
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }
    }
}
