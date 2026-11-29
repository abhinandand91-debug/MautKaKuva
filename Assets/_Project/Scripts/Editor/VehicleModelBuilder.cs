using System.Collections.Generic;
using MautKaKuva.Data;
using MautKaKuva.Presentation;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public sealed class VehicleModelParts
    {
        public List<Renderer> Tinted = new List<Renderer>();
        public WheelAnimator Wheels;
        public float FrontZ;
        public float GunHeight;
        public bool UsesPackAddOns;
    }

    public static class VehicleModelBuilder
    {
        private sealed class Kit
        {
            public Material Body;
            public Material Dark;
            public Material Glass;
            public Material Tire;
            public Material Hub;
            public Material Light;
            public Material Tail;
            public Material Accent;
        }

        private sealed class Wheels
        {
            public readonly List<Transform> Spinners = new List<Transform>();
            public readonly List<Transform> Steerers = new List<Transform>();
            public float Radius;
        }

        public static VehicleModelParts Build(Transform root, VehicleKind kind, CarTuningData tuning, Color bodyTint, GameObject modelAsset = null)
        {
            float halfWidth = tuning.Radius * 0.9f;
            float halfLength = (tuning.SegmentHalfLength + tuning.Radius) * 0.95f;
            if (modelAsset != null)
            {
                return DeathCarModelBuilder.Build(root, modelAsset, halfLength * 2f, bodyTint, kind == VehicleKind.MonsterTruck);
            }

            Kit kit = CreateKit(bodyTint);
            VehicleModelParts parts = new VehicleModelParts { FrontZ = halfLength };
            Wheels wheels = new Wheels();

            switch (kind)
            {
                case VehicleKind.SuperCar:
                    BuildSuperCar(root, kit, parts, wheels, halfWidth, halfLength);
                    break;
                case VehicleKind.MonsterTruck:
                    BuildMonsterTruck(root, kit, parts, wheels, halfWidth, halfLength);
                    break;
                case VehicleKind.TukTuk:
                    BuildTukTuk(root, kit, parts, wheels, halfWidth, halfLength);
                    break;
                case VehicleKind.HeavySuv:
                    BuildSuv(root, kit, parts, wheels, halfWidth, halfLength);
                    break;
                default:
                    BuildBuggy(root, kit, parts, wheels, halfWidth, halfLength);
                    break;
            }

            parts.Wheels = CreateAnimator(root.gameObject, wheels);
            return parts;
        }

        private static Kit CreateKit(Color bodyTint)
        {
            return new Kit
            {
                Body = MaterialFactory.GetOrCreate(bodyTint == Color.white ? "CarBody" : "VehBody_" + ColorUtility.ToHtmlStringRGB(bodyTint), bodyTint),
                Dark = MaterialFactory.GetOrCreate("DarkMetal", new Color(0.12f, 0.12f, 0.13f)),
                Glass = MaterialFactory.GetOrCreate("VehGlass", new Color(0.1f, 0.18f, 0.25f)),
                Tire = MaterialFactory.GetOrCreate("VehTire", new Color(0.06f, 0.06f, 0.07f)),
                Hub = MaterialFactory.GetOrCreate("VehHub", new Color(0.7f, 0.72f, 0.76f)),
                Light = MaterialFactory.GetOrCreate("VehLight", new Color(1f, 0.95f, 0.6f)),
                Tail = MaterialFactory.GetOrCreate("VehTail", new Color(0.9f, 0.1f, 0.05f)),
                Accent = MaterialFactory.GetOrCreate("VehAccent", new Color(0.95f, 0.9f, 0.78f))
            };
        }

        private static void BuildBuggy(Transform root, Kit kit, VehicleModelParts parts, Wheels wheels, float hw, float hl)
        {
            wheels.Radius = 0.42f;
            Tint(parts, Part(root, "Chassis", PrimitiveType.Cube, new Vector3(0f, 0.55f, 0f), new Vector3(hw * 1.5f, 0.3f, hl * 1.7f), kit.Body));
            Tint(parts, Part(root, "Hood", PrimitiveType.Cube, new Vector3(0f, 0.8f, hl * 0.65f), new Vector3(hw * 1.2f, 0.28f, hl * 0.6f), kit.Body));
            Part(root, "Engine", PrimitiveType.Cube, new Vector3(0f, 0.95f, -hl * 0.65f), new Vector3(hw * 0.9f, 0.5f, hl * 0.4f), kit.Dark);
            Part(root, "SeatL", PrimitiveType.Cube, new Vector3(-hw * 0.4f, 0.95f, -hl * 0.1f), new Vector3(hw * 0.5f, 0.45f, 0.5f), kit.Dark);
            Part(root, "SeatR", PrimitiveType.Cube, new Vector3(hw * 0.4f, 0.95f, -hl * 0.1f), new Vector3(hw * 0.5f, 0.45f, 0.5f), kit.Dark);
            AddRollCage(root, kit, hw, hl);
            AddWheel(root, wheels, kit, new Vector3(-hw * 1.05f, 0.42f, hl * 0.62f), 0.42f, 0.35f, true);
            AddWheel(root, wheels, kit, new Vector3(hw * 1.05f, 0.42f, hl * 0.62f), 0.42f, 0.35f, true);
            AddWheel(root, wheels, kit, new Vector3(-hw * 1.05f, 0.42f, -hl * 0.62f), 0.42f, 0.4f, false);
            AddWheel(root, wheels, kit, new Vector3(hw * 1.05f, 0.42f, -hl * 0.62f), 0.42f, 0.4f, false);
            AddLights(root, kit, 0.8f, hw * 0.55f, hl, 0.7f);
            parts.GunHeight = 1.5f;
        }

        private static void AddRollCage(Transform root, Kit kit, float hw, float hl)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                Part(root, "CagePostFront", PrimitiveType.Cylinder, new Vector3(side * hw * 0.8f, 1.3f, hl * 0.1f), new Vector3(0.1f, 0.5f, 0.1f), kit.Dark);
                Part(root, "CagePostRear", PrimitiveType.Cylinder, new Vector3(side * hw * 0.8f, 1.3f, -hl * 0.45f), new Vector3(0.1f, 0.5f, 0.1f), kit.Dark);
                Part(root, "CageRail", PrimitiveType.Cube, new Vector3(side * hw * 0.8f, 1.78f, -hl * 0.175f), new Vector3(0.1f, 0.1f, hl * 0.6f), kit.Dark);
            }

            Part(root, "CageTop", PrimitiveType.Cube, new Vector3(0f, 1.78f, -hl * 0.175f), new Vector3(hw * 1.6f, 0.08f, 0.1f), kit.Dark);
        }

        private static void BuildSuperCar(Transform root, Kit kit, VehicleModelParts parts, Wheels wheels, float hw, float hl)
        {
            wheels.Radius = 0.38f;
            Tint(parts, Part(root, "Body", PrimitiveType.Cube, new Vector3(0f, 0.5f, 0f), new Vector3(hw * 2f, 0.4f, hl * 2f), kit.Body));
            Tint(parts, Part(root, "Nose", PrimitiveType.Cube, new Vector3(0f, 0.42f, hl * 0.85f), new Vector3(hw * 1.7f, 0.22f, hl * 0.5f), kit.Body, new Vector3(-8f, 0f, 0f)));
            Part(root, "Cabin", PrimitiveType.Cube, new Vector3(0f, 0.85f, -hl * 0.1f), new Vector3(hw * 1.35f, 0.34f, hl * 0.7f), kit.Glass, new Vector3(-6f, 0f, 0f));
            Tint(parts, Part(root, "Roof", PrimitiveType.Cube, new Vector3(0f, 1.0f, -hl * 0.12f), new Vector3(hw * 1.1f, 0.06f, hl * 0.35f), kit.Body));
            Part(root, "Splitter", PrimitiveType.Cube, new Vector3(0f, 0.3f, hl * 1.02f), new Vector3(hw * 2.1f, 0.06f, 0.35f), kit.Dark);
            Part(root, "Diffuser", PrimitiveType.Cube, new Vector3(0f, 0.3f, -hl * 1.0f), new Vector3(hw * 1.7f, 0.12f, 0.3f), kit.Dark);
            Part(root, "WingPlank", PrimitiveType.Cube, new Vector3(0f, 1.0f, -hl * 0.95f), new Vector3(hw * 2f, 0.07f, 0.5f), kit.Dark);
            Part(root, "WingStandL", PrimitiveType.Cube, new Vector3(-hw * 0.6f, 0.78f, -hl * 0.92f), new Vector3(0.06f, 0.45f, 0.2f), kit.Dark);
            Part(root, "WingStandR", PrimitiveType.Cube, new Vector3(hw * 0.6f, 0.78f, -hl * 0.92f), new Vector3(0.06f, 0.45f, 0.2f), kit.Dark);
            Tint(parts, Part(root, "StripeL", PrimitiveType.Cube, new Vector3(-hw * 0.18f, 0.715f, 0f), new Vector3(0.12f, 0.02f, hl * 1.9f), kit.Accent));
            Tint(parts, Part(root, "StripeR", PrimitiveType.Cube, new Vector3(hw * 0.18f, 0.715f, 0f), new Vector3(0.12f, 0.02f, hl * 1.9f), kit.Accent));
            AddWheel(root, wheels, kit, new Vector3(-hw * 1.02f, 0.38f, hl * 0.62f), 0.38f, 0.32f, true);
            AddWheel(root, wheels, kit, new Vector3(hw * 1.02f, 0.38f, hl * 0.62f), 0.38f, 0.32f, true);
            AddWheel(root, wheels, kit, new Vector3(-hw * 1.02f, 0.38f, -hl * 0.6f), 0.38f, 0.38f, false);
            AddWheel(root, wheels, kit, new Vector3(hw * 1.02f, 0.38f, -hl * 0.6f), 0.38f, 0.38f, false);
            AddLights(root, kit, 0.55f, hw * 0.65f, hl, 0.55f);
            parts.GunHeight = 1.15f;
        }

        private static void BuildMonsterTruck(Transform root, Kit kit, VehicleModelParts parts, Wheels wheels, float hw, float hl)
        {
            wheels.Radius = 0.95f;
            Part(root, "Axles", PrimitiveType.Cube, new Vector3(0f, 0.95f, 0f), new Vector3(hw * 1.2f, 0.25f, hl * 1.4f), kit.Dark);
            Tint(parts, Part(root, "Frame", PrimitiveType.Cube, new Vector3(0f, 1.65f, 0f), new Vector3(hw * 1.15f, 0.5f, hl * 1.8f), kit.Body));
            Tint(parts, Part(root, "Cab", PrimitiveType.Cube, new Vector3(0f, 2.3f, hl * 0.12f), new Vector3(hw * 1.1f, 0.85f, hl * 0.7f), kit.Body));
            Part(root, "Windshield", PrimitiveType.Cube, new Vector3(0f, 2.4f, hl * 0.5f), new Vector3(hw * 0.95f, 0.5f, 0.06f), kit.Glass);
            Tint(parts, Part(root, "Hood", PrimitiveType.Cube, new Vector3(0f, 2.0f, hl * 0.65f), new Vector3(hw * 1.05f, 0.35f, hl * 0.45f), kit.Body));
            Part(root, "Bed", PrimitiveType.Cube, new Vector3(0f, 2.0f, -hl * 0.65f), new Vector3(hw * 1.05f, 0.4f, hl * 0.6f), kit.Dark);
            Part(root, "BullBar", PrimitiveType.Cube, new Vector3(0f, 1.6f, hl * 1.02f), new Vector3(hw * 1.2f, 0.3f, 0.2f), kit.Dark);
            Part(root, "StackL", PrimitiveType.Cylinder, new Vector3(-hw * 0.45f, 2.95f, -hl * 0.25f), new Vector3(0.12f, 0.5f, 0.12f), kit.Hub);
            Part(root, "StackR", PrimitiveType.Cylinder, new Vector3(hw * 0.45f, 2.95f, -hl * 0.25f), new Vector3(0.12f, 0.5f, 0.12f), kit.Hub);
            Part(root, "LightBar", PrimitiveType.Cube, new Vector3(0f, 2.82f, hl * 0.4f), new Vector3(hw * 0.9f, 0.1f, 0.12f), kit.Light);
            AddWheel(root, wheels, kit, new Vector3(-hw * 1.0f, 0.95f, hl * 0.6f), 0.95f, 0.65f, true);
            AddWheel(root, wheels, kit, new Vector3(hw * 1.0f, 0.95f, hl * 0.6f), 0.95f, 0.65f, true);
            AddWheel(root, wheels, kit, new Vector3(-hw * 1.0f, 0.95f, -hl * 0.6f), 0.95f, 0.65f, false);
            AddWheel(root, wheels, kit, new Vector3(hw * 1.0f, 0.95f, -hl * 0.6f), 0.95f, 0.65f, false);
            parts.GunHeight = 3.2f;
        }

        private static void BuildTukTuk(Transform root, Kit kit, VehicleModelParts parts, Wheels wheels, float hw, float hl)
        {
            wheels.Radius = 0.32f;
            Tint(parts, Part(root, "Base", PrimitiveType.Cube, new Vector3(0f, 0.6f, -hl * 0.15f), new Vector3(hw * 1.7f, 0.35f, hl * 1.3f), kit.Body));
            Tint(parts, Part(root, "Nose", PrimitiveType.Cube, new Vector3(0f, 0.85f, hl * 0.7f), new Vector3(hw * 0.95f, 0.75f, hl * 0.55f), kit.Body));
            Tint(parts, Part(root, "FrontFender", PrimitiveType.Cube, new Vector3(0f, 0.62f, hl * 0.78f), new Vector3(hw * 1.1f, 0.1f, hl * 0.6f), kit.Body));
            Part(root, "Seat", PrimitiveType.Cube, new Vector3(0f, 1.0f, -hl * 0.4f), new Vector3(hw * 1.4f, 0.3f, hl * 0.4f), kit.Dark);
            Part(root, "Windshield", PrimitiveType.Cube, new Vector3(0f, 1.35f, hl * 0.28f), new Vector3(hw * 1.5f, 0.6f, 0.05f), kit.Glass);
            Tint(parts, Part(root, "Canopy", PrimitiveType.Cube, new Vector3(0f, 1.95f, -hl * 0.2f), new Vector3(hw * 1.9f, 0.1f, hl * 1.2f), kit.Body));
            AddPost(root, kit, new Vector3(-hw * 0.85f, 1.45f, hl * 0.25f));
            AddPost(root, kit, new Vector3(hw * 0.85f, 1.45f, hl * 0.25f));
            AddPost(root, kit, new Vector3(-hw * 0.85f, 1.45f, -hl * 0.65f));
            AddPost(root, kit, new Vector3(hw * 0.85f, 1.45f, -hl * 0.65f));
            Part(root, "Headlamp", PrimitiveType.Sphere, new Vector3(0f, 1.0f, hl * 1.0f), new Vector3(0.28f, 0.28f, 0.2f), kit.Light);
            AddWheel(root, wheels, kit, new Vector3(0f, 0.32f, hl * 0.72f), 0.32f, 0.22f, true);
            AddWheel(root, wheels, kit, new Vector3(-hw * 0.95f, 0.32f, -hl * 0.5f), 0.32f, 0.26f, false);
            AddWheel(root, wheels, kit, new Vector3(hw * 0.95f, 0.32f, -hl * 0.5f), 0.32f, 0.26f, false);
            parts.GunHeight = 2.2f;
        }

        private static void AddPost(Transform root, Kit kit, Vector3 position)
        {
            Part(root, "Post", PrimitiveType.Cylinder, position, new Vector3(0.07f, 0.5f, 0.07f), kit.Dark);
        }

        private static void BuildSuv(Transform root, Kit kit, VehicleModelParts parts, Wheels wheels, float hw, float hl)
        {
            wheels.Radius = 0.55f;
            Tint(parts, Part(root, "Body", PrimitiveType.Cube, new Vector3(0f, 1.0f, 0f), new Vector3(hw * 1.95f, 0.85f, hl * 2f), kit.Body));
            Tint(parts, Part(root, "Hood", PrimitiveType.Cube, new Vector3(0f, 1.5f, hl * 0.65f), new Vector3(hw * 1.8f, 0.22f, hl * 0.6f), kit.Body));
            Part(root, "Cabin", PrimitiveType.Cube, new Vector3(0f, 1.85f, -hl * 0.1f), new Vector3(hw * 1.75f, 0.7f, hl * 1.15f), kit.Glass);
            Tint(parts, Part(root, "Roof", PrimitiveType.Cube, new Vector3(0f, 2.25f, -hl * 0.1f), new Vector3(hw * 1.85f, 0.1f, hl * 1.2f), kit.Body));
            Part(root, "RoofRackL", PrimitiveType.Cube, new Vector3(-hw * 0.6f, 2.38f, -hl * 0.1f), new Vector3(0.08f, 0.1f, hl * 1.0f), kit.Dark);
            Part(root, "RoofRackR", PrimitiveType.Cube, new Vector3(hw * 0.6f, 2.38f, -hl * 0.1f), new Vector3(0.08f, 0.1f, hl * 1.0f), kit.Dark);
            Part(root, "BullBar", PrimitiveType.Cube, new Vector3(0f, 0.8f, hl * 1.02f), new Vector3(hw * 1.9f, 0.4f, 0.25f), kit.Dark);
            Part(root, "RearBumper", PrimitiveType.Cube, new Vector3(0f, 0.7f, -hl * 1.02f), new Vector3(hw * 1.9f, 0.35f, 0.25f), kit.Dark);
            Part(root, "Spare", PrimitiveType.Cylinder, new Vector3(0f, 1.2f, -hl * 1.05f), new Vector3(0.7f, 0.12f, 0.7f), kit.Tire, new Vector3(90f, 0f, 0f));
            AddWheel(root, wheels, kit, new Vector3(-hw * 1.0f, 0.55f, hl * 0.6f), 0.55f, 0.42f, true);
            AddWheel(root, wheels, kit, new Vector3(hw * 1.0f, 0.55f, hl * 0.6f), 0.55f, 0.42f, true);
            AddWheel(root, wheels, kit, new Vector3(-hw * 1.0f, 0.55f, -hl * 0.6f), 0.55f, 0.42f, false);
            AddWheel(root, wheels, kit, new Vector3(hw * 1.0f, 0.55f, -hl * 0.6f), 0.55f, 0.42f, false);
            AddLights(root, kit, 1.1f, hw * 0.7f, hl, 1.0f);
            parts.GunHeight = 2.7f;
        }

        private static void AddLights(Transform root, Kit kit, float height, float spread, float frontZ, float tailHeight)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                Part(root, "Headlight", PrimitiveType.Sphere, new Vector3(side * spread, height, frontZ * 1.0f), new Vector3(0.28f, 0.2f, 0.12f), kit.Light);
                Part(root, "Taillight", PrimitiveType.Cube, new Vector3(side * spread, tailHeight, -frontZ * 1.0f), new Vector3(0.3f, 0.14f, 0.08f), kit.Tail);
            }
        }

        private static void AddWheel(Transform root, Wheels wheels, Kit kit, Vector3 position, float radius, float width, bool steer)
        {
            GameObject mount = new GameObject("WheelMount");
            mount.transform.SetParent(root, false);
            mount.transform.localPosition = position;
            GameObject spinner = new GameObject("Wheel");
            spinner.transform.SetParent(mount.transform, false);
            Part(spinner.transform, "Tire", PrimitiveType.Cylinder, Vector3.zero, new Vector3(radius * 2f, width * 0.5f, radius * 2f), kit.Tire, new Vector3(0f, 0f, 90f));
            Part(spinner.transform, "Hub", PrimitiveType.Cylinder, Vector3.zero, new Vector3(radius * 1.1f, width * 0.55f, radius * 1.1f), kit.Hub, new Vector3(0f, 0f, 90f));
            Part(spinner.transform, "Lug", PrimitiveType.Cube, new Vector3(0f, radius * 0.45f, 0f), new Vector3(width * 1.1f, radius * 0.25f, radius * 0.2f), kit.Dark);
            wheels.Spinners.Add(spinner.transform);

            if (steer)
            {
                wheels.Steerers.Add(mount.transform);
            }
        }

        private static WheelAnimator CreateAnimator(GameObject root, Wheels wheels)
        {
            WheelAnimator animator = root.AddComponent<WheelAnimator>();
            UnityEditor.SerializedObject so = SerializedUtil.Open(animator);
            SerializedUtil.SetReferences(so, "spinners", wheels.Spinners.ToArray());
            SetFloats(so, "spinSigns", wheels.Spinners.Count, 1f);
            SerializedUtil.SetReferences(so, "steerers", wheels.Steerers.ToArray());
            SetFloats(so, "steerBaseYaw", wheels.Steerers.Count, 0f);
            SerializedUtil.SetFloat(so, "wheelRadius", wheels.Radius);
            SerializedUtil.Apply(so);
            return animator;
        }

        private static void SetFloats(UnityEditor.SerializedObject so, string field, int count, float value)
        {
            UnityEditor.SerializedProperty array = so.FindProperty(field);
            array.arraySize = count;

            for (int i = 0; i < count; i++)
            {
                array.GetArrayElementAtIndex(i).floatValue = value;
            }
        }

        private static GameObject Part(Transform parent, string name, PrimitiveType type, Vector3 position, Vector3 scale, Material material, Vector3 euler = default)
        {
            GameObject part = PrimitiveFactory.Create(type, parent, name, position, scale, material);
            part.transform.localRotation = Quaternion.Euler(euler);
            return part;
        }

        private static void Tint(VehicleModelParts parts, GameObject part)
        {
            parts.Tinted.Add(part.GetComponent<Renderer>());
        }
    }
}
