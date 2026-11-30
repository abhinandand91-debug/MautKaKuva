using System.Collections.Generic;
using MautKaKuva.Data;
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
        public const string DamageNumberPath = ProjectPaths.Prefabs + "/DamageNumberView.prefab";
        public const string BallPath = ProjectPaths.Prefabs + "/BallView.prefab";
        public const string BoostPadPath = ProjectPaths.Prefabs + "/BoostPadView.prefab";

        public static void BuildAll()
        {
            AssetUtil.EnsureFolder(ProjectPaths.Prefabs);
            ArtTextures.BakeAll();
            BuildCar(CarPath, null);
            BuildVehicles();
            BuildProjectile();
            BuildBomb();
            BuildPad();
            BuildTowLine();
            BuildDamageNumber();
            BuildBall();
            BuildBoostPad();
            AssetDatabase.SaveAssets();
        }

        private static int TurretVariant(VehicleKind kind)
        {
            switch (kind)
            {
                case VehicleKind.SuperCar:
                    return 11;
                case VehicleKind.MonsterTruck:
                    return 4;
                case VehicleKind.HeavySuv:
                    return 1;
                default:
                    return 10;
            }
        }

        private static void BuildVehicles()
        {
            GameDatabase database = AssetDatabase.LoadAssetAtPath<GameDatabase>(ProjectPaths.Database);

            if (database == null || database.Vehicles == null)
            {
                return;
            }

            foreach (VehicleData vehicle in database.Vehicles.Vehicles)
            {
                string carPath = ProjectPaths.Prefabs + "/CarView_" + vehicle.VehicleId + ".prefab";
                BuildCar(carPath, vehicle);
                BuildPreview(vehicle);
                LinkPrefabs(vehicle, carPath);
            }
        }

        private static void BuildPreview(VehicleData vehicle)
        {
            GameObject root = new GameObject("Preview_" + vehicle.VehicleId);
            VehicleModelBuilder.Build(root.transform, vehicle.Kind, vehicle.Tuning, vehicle.Accent, vehicle.ModelPrefab);
            Save(root, PreviewPath(vehicle));
        }

        private static string PreviewPath(VehicleData vehicle)
        {
            return ProjectPaths.Prefabs + "/Preview_" + vehicle.VehicleId + ".prefab";
        }

        private static void LinkPrefabs(VehicleData vehicle, string carPath)
        {
            SerializedObject so = SerializedUtil.Open(vehicle);
            SerializedUtil.SetReference(so, "viewPrefab", AssetDatabase.LoadAssetAtPath<CarView>(carPath));
            SerializedUtil.SetReference(so, "previewPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(PreviewPath(vehicle)));
            SerializedUtil.Apply(so);
            AssetUtil.Save(vehicle);
        }

        private static float TopOf(Transform root)
        {
            float top = 1.2f;

            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>())
            {
                top = Mathf.Max(top, renderer.bounds.max.y);
            }

            return top;
        }

        private static void BuildCar(string path, VehicleData vehicle)
        {
            Material body = MaterialFactory.GetOrCreate("CarBody", Color.white);
            Material dark = MaterialFactory.GetOrCreate("DarkMetal", new Color(0.12f, 0.12f, 0.13f));
            Material boostMaterial = MaterialFactory.GetOrCreate("BoostFlame", new Color(1f, 0.55f, 0.1f));
            GameObject root = new GameObject("CarView");
            VehicleModelParts custom = vehicle != null ? VehicleModelBuilder.Build(root.transform, vehicle.Kind, vehicle.Tuning, Color.white, vehicle.ModelPrefab) : null;
            CarModelParts model = custom == null ? CarModelBuilder.Build(root.transform) : null;
            GameObject hull = null;
            GameObject cabin = null;

            if (model == null && custom == null)
            {
                hull = PrimitiveFactory.Create(PrimitiveType.Cube, root.transform, "Hull", new Vector3(0f, 0.55f, 0f), new Vector3(1.8f, 0.6f, 3.2f), body);
                cabin = PrimitiveFactory.Create(PrimitiveType.Cube, root.transform, "Cabin", new Vector3(0f, 1.05f, -0.3f), new Vector3(1.4f, 0.5f, 1.4f), body);
                AddWheels(root.transform, dark);
            }

            SpriteRenderer sticker = AddSticker(root.transform);
            Transform captureRing = AddCaptureRing(root.transform);
            Transform turnArrow = AddTurnArrow(root.transform, out SpriteRenderer turnArrowSprite);
            float frontZ = custom != null ? custom.FrontZ : 2.0f;
            float gunHeight = custom != null ? custom.GunHeight : (model == null ? 1.3f : 1.1f);
            GameObject blade;
            GameObject gun;

            if (custom != null && custom.UsesPackAddOns)
            {
                blade = DeathCarAddOns.Blade(root.transform, vehicle.Kind == VehicleKind.MonsterTruck || vehicle.Kind == VehicleKind.HeavySuv, frontZ, vehicle.Tuning.Radius * 0.9f);
                gun = DeathCarAddOns.Turret(root.transform, gunHeight - 0.15f, TurretVariant(vehicle.Kind));
            }
            else
            {
                blade = BuildBlade(root.transform, frontZ);
                gun = PrimitiveFactory.Create(PrimitiveType.Cylinder, root.transform, "Gun", new Vector3(0f, gunHeight, 0.8f), new Vector3(0.2f, 0.6f, 0.2f), dark);
                gun.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            }

            TurretMount turretMount = AddTurretMount(gun);
            GameObject boost = PrimitiveFactory.Create(PrimitiveType.Sphere, root.transform, "BoostFlame", new Vector3(0f, 0.6f, -(frontZ - 0.1f)), new Vector3(0.7f, 0.7f, 0.9f), boostMaterial);
            Material fireMaterial = MaterialFactory.GetOrCreate("FlameFire", new Color(1f, 0.4f, 0.05f));
            Material bubbleMaterial = MaterialFactory.GetOrCreateTransparent("ShieldBubble", new Color(0.3f, 0.7f, 1f, 0.3f));
            GameObject flame = PrimitiveFactory.Create(PrimitiveType.Sphere, root.transform, "Flame", new Vector3(0f, 0.7f, 3.4f), new Vector3(1.2f, 0.8f, 3.2f), fireMaterial);
            GameObject shield = PrimitiveFactory.Create(PrimitiveType.Sphere, root.transform, "Shield", new Vector3(0f, 0.8f, 0f), new Vector3(4.2f, 3.2f, 4.8f), bubbleMaterial);
            List<Renderer> tinted = custom != null ? new List<Renderer>(custom.Tinted) : (model == null ? CarArtBuilder.AddBodyDetails(root.transform) : new List<Renderer>());
            float top = TopOf(root.transform);
            CarArtBuilder.AddShadow(root.transform);
            ParticleSystem dust = CarArtBuilder.AddDust(root.transform);
            ParticleSystem sparks = CarArtBuilder.AddSparks(root.transform);
            FreezeTimerParts timer = FreezeTimerBuilder.Add(root.transform, Mathf.Max(2.9f, top + 1.2f));
            TrailRenderer[] skids = CarArtBuilder.AddSkids(root.transform, model != null || custom != null);
            HealthBarParts health = HealthBarBuilder.Add(root.transform, Mathf.Max(2.5f, top + 0.7f));
            LockMarker lockMarker = LockMarkerBuilder.Add(root.transform);
            WireCar(root, hull, cabin, tinted, new[] { blade, gun, boost, flame, shield }, dust, sparks, timer, skids, health, model, lockMarker, sticker, captureRing, custom, turnArrow, turnArrowSprite, turretMount);
            Save(root, path);
        }

        private static Object[] LoadStickers()
        {
            string[] paths = StickerArt.Paths;
            Object[] sprites = new Object[paths.Length];

            for (int i = 0; i < paths.Length; i++)
            {
                sprites[i] = UiSpriteFactory.Load(paths[i]);
            }

            return sprites;
        }

        private static TurretMount AddTurretMount(GameObject gun)
        {
            TurretMount mount = gun.AddComponent<TurretMount>();
            SerializedObject so = SerializedUtil.Open(mount);
            SerializedUtil.SetReference(so, "pivot", gun.transform);
            SerializedUtil.Apply(so);
            return mount;
        }

        private static Transform AddTurnArrow(Transform car, out SpriteRenderer sprite)
        {
            GameObject pivot = new GameObject("TurnArrow");
            pivot.transform.SetParent(car, false);
            pivot.transform.localPosition = new Vector3(0f, 0.09f, 0f);
            GameObject visual = new GameObject("Arrow", typeof(SpriteRenderer));
            visual.transform.SetParent(pivot.transform, false);
            visual.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            sprite = visual.GetComponent<SpriteRenderer>();
            sprite.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ProjectPaths.TurnArrowSprite);
            sprite.color = new Color(1f, 1f, 1f, 0.8f);
            pivot.SetActive(false);
            return pivot.transform;
        }

        private static Transform AddCaptureRing(Transform car)
        {
            GameObject go = new GameObject("CaptureRing", typeof(SpriteRenderer));
            go.transform.SetParent(car, false);
            go.transform.localPosition = new Vector3(0f, 0.06f, 0f);
            go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            SpriteRenderer renderer = go.GetComponent<SpriteRenderer>();
            renderer.sprite = UiSpriteFactory.Ring();
            renderer.color = new Color(1f, 0.6f, 0.15f, 0.55f);
            go.SetActive(false);
            return go.transform;
        }

        private static SpriteRenderer AddSticker(Transform car)
        {
            Bounds bounds = new Bounds(Vector3.zero, Vector3.zero);
            bool first = true;

            foreach (Renderer renderer in car.GetComponentsInChildren<Renderer>())
            {
                if (first)
                {
                    bounds = renderer.bounds;
                    first = false;
                    continue;
                }

                bounds.Encapsulate(renderer.bounds);
            }

            GameObject go = new GameObject("Sticker", typeof(SpriteRenderer));
            go.transform.SetParent(car, false);
            go.transform.localPosition = new Vector3(0f, bounds.max.y + 0.03f, bounds.center.z - 0.1f);
            go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            go.SetActive(false);
            return go.GetComponent<SpriteRenderer>();
        }

        private static GameObject BuildBlade(Transform car, float frontZ)
        {
            Material steel = MaterialFactory.GetOrCreate("BladeSteel", new Color(0.38f, 0.4f, 0.45f));
            Material edge = MaterialFactory.GetOrCreate("BladeEdge", new Color(0.75f, 0.78f, 0.82f));
            GameObject root = new GameObject("Blade");
            root.transform.SetParent(car, false);
            root.transform.localPosition = new Vector3(0f, 0.3f, frontZ);
            PrimitiveFactory.Create(PrimitiveType.Cube, root.transform, "Splitter", Vector3.zero, new Vector3(1.9f, 0.05f, 0.4f), steel);
            PrimitiveFactory.Create(PrimitiveType.Cube, root.transform, "Edge", new Vector3(0f, 0f, 0.2f), new Vector3(1.9f, 0.04f, 0.04f), edge);
            AddFin(root.transform, steel, -0.85f, 18f);
            AddFin(root.transform, steel, 0.85f, -18f);
            return root;
        }

        private static void AddFin(Transform blade, Material material, float x, float yaw)
        {
            GameObject fin = PrimitiveFactory.Create(PrimitiveType.Cube, blade, "Fin", new Vector3(x, 0.12f, 0.05f), new Vector3(0.06f, 0.3f, 0.6f), material);
            fin.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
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

        private static void WireCar(GameObject root, GameObject hull, GameObject cabin, List<Renderer> extraTints, GameObject[] visuals, ParticleSystem dust, ParticleSystem sparks, FreezeTimerParts timer, TrailRenderer[] skids, HealthBarParts health, CarModelParts model, LockMarker lockMarker, SpriteRenderer sticker, Transform captureRing, VehicleModelParts custom, Transform turnArrow, SpriteRenderer turnArrowSprite, TurretMount turretMount)
        {
            CarView view = root.AddComponent<CarView>();
            SerializedObject so = SerializedUtil.Open(view);
            List<Object> tints = new List<Object>();

            if (custom != null)
            {
                SerializedUtil.SetReference(so, "wheels", custom.Wheels);
            }
            else if (model == null)
            {
                tints.Add(hull.GetComponent<Renderer>());
                tints.Add(cabin.GetComponent<Renderer>());
            }
            else
            {
                tints.Add(model.Body);
                SerializedProperty indices = so.FindProperty("tintMaterialIndices");
                indices.arraySize = 1;
                indices.GetArrayElementAtIndex(0).intValue = model.BodyMaterialIndex;
                SerializedUtil.SetReference(so, "wheels", model.Wheels);
            }

            tints.AddRange(extraTints);
            SerializedUtil.SetReferences(so, "tintRenderers", tints.ToArray());
            SerializedUtil.SetReference(so, "dust", dust);
            SerializedUtil.SetReference(so, "sparks", sparks);
            SerializedUtil.SetReferences(so, "skidTrails", skids);
            SerializedUtil.SetReference(so, "lockMarker", lockMarker);
            SerializedUtil.SetReference(so, "stickerRenderer", sticker);
            SerializedUtil.SetReference(so, "captureRing", captureRing);
            SerializedUtil.SetReference(so, "turnArrow", turnArrow);
            SerializedUtil.SetReference(so, "turret", turretMount);
            SerializedUtil.SetReference(so, "turnArrowSprite", turnArrowSprite);
            SerializedUtil.SetReferences(so, "stickerSprites", LoadStickers());
            SerializedUtil.SetReference(so, "healthRoot", health.Root);
            SerializedUtil.SetReference(so, "healthFill", health.Fill);
            SerializedUtil.SetReference(so, "freezeRoot", timer.Root);
            SerializedUtil.SetReference(so, "freezeFill", timer.Fill);
            SerializedUtil.SetReference(so, "freezeLabel", timer.Label);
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

        private static void BuildBall()
        {
            Material ballMaterial = MaterialFactory.GetOrCreateTextured("BallSkin", ProjectPaths.BallTexture, Vector2.one, 0.55f);
            Material shadowMaterial = MaterialFactory.GetOrCreateWithShader("ShadowBlob", "Unlit/Transparent", ProjectPaths.ShadowTexture, Color.white);
            GameObject root = new GameObject("BallView");
            GameObject body = PrimitiveFactory.Create(PrimitiveType.Sphere, root.transform, "Body", Vector3.zero, Vector3.one * 3.2f, ballMaterial);
            GameObject shadow = PrimitiveFactory.Create(PrimitiveType.Quad, root.transform, "Shadow", new Vector3(0f, -1.55f, 0f), new Vector3(4.6f, 4.6f, 1f), shadowMaterial);
            shadow.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            TrailRenderer trail = CreateBallTrail(root);
            BallView view = root.AddComponent<BallView>();
            SerializedObject so = SerializedUtil.Open(view);
            SerializedUtil.SetReference(so, "body", body.transform);
            SerializedUtil.SetReference(so, "trail", trail);
            SerializedUtil.Apply(so);
            Save(root, BallPath);
        }

        private static TrailRenderer CreateBallTrail(GameObject root)
        {
            Material material = MaterialFactory.GetOrCreateWithShader("BallTrail", "Sprites/Default", ProjectPaths.SolidSprite, Color.white);
            TrailRenderer trail = root.AddComponent<TrailRenderer>();
            trail.sharedMaterial = material;
            trail.time = 0.35f;
            trail.widthMultiplier = 1.4f;
            trail.minVertexDistance = 0.25f;
            trail.emitting = false;
            trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(new Color(0.8f, 0.95f, 1f), 0f), new GradientColorKey(new Color(0.8f, 0.95f, 1f), 1f) },
                new[] { new GradientAlphaKey(0.55f, 0f), new GradientAlphaKey(0f, 1f) });
            trail.colorGradient = gradient;
            return trail;
        }

        private static void BuildBoostPad()
        {
            Material plate = MaterialFactory.GetOrCreateTextured("PadPlate", ProjectPaths.PadPlateTexture, Vector2.one, 0.1f);
            Material glowMaterial = MaterialFactory.GetOrCreateWithShader("BoostGlow", "Unlit/Color", ProjectPaths.SolidSprite, Color.white);
            GameObject root = new GameObject("BoostPadView");
            PrimitiveFactory.Create(PrimitiveType.Cylinder, root.transform, "Base", Vector3.zero, new Vector3(1f, 0.02f, 1f), plate);
            GameObject glowRoot = new GameObject("GlowRoot");
            glowRoot.transform.SetParent(root.transform, false);
            GameObject glow = PrimitiveFactory.Create(PrimitiveType.Cylinder, glowRoot.transform, "Glow", new Vector3(0f, 0.03f, 0f), new Vector3(0.7f, 0.02f, 0.7f), glowMaterial);
            BoostPadView view = root.AddComponent<BoostPadView>();
            SerializedObject so = SerializedUtil.Open(view);
            SerializedUtil.SetReference(so, "glow", glow.GetComponent<Renderer>());
            SerializedUtil.SetReference(so, "glowRoot", glowRoot.transform);
            SerializedUtil.Apply(so);
            Save(root, BoostPadPath);
        }

        private static void BuildDamageNumber()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            GameObject root = new GameObject("DamageNumberView");
            TextMesh text = CreateTextMesh(root.transform, "Text", Vector3.zero, font);
            TextMesh shadow = CreateTextMesh(root.transform, "Shadow", new Vector3(0.06f, -0.06f, 0.02f), font);
            DamageNumberView view = root.AddComponent<DamageNumberView>();
            SerializedObject so = SerializedUtil.Open(view);
            SerializedUtil.SetReference(so, "text", text);
            SerializedUtil.SetReference(so, "shadow", shadow);
            SerializedUtil.Apply(so);
            Save(root, DamageNumberPath);
        }

        private static TextMesh CreateTextMesh(Transform parent, string name, Vector3 position, Font font)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            TextMesh mesh = go.AddComponent<TextMesh>();
            mesh.font = font;
            mesh.fontSize = 64;
            mesh.characterSize = 0.14f;
            mesh.fontStyle = FontStyle.Bold;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.alignment = TextAlignment.Center;
            MeshRenderer renderer = go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = font.material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return mesh;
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
