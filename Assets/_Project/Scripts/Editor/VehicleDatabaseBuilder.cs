using MautKaKuva.Data;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class VehicleDatabaseBuilder
    {
        private struct Spec
        {
            public string Id;
            public string Name;
            public VehicleKind Kind;
            public string Description;
            public int Price;
            public int UpgradeScale;
            public float Health;
            public Color Accent;
            public float MaxSpeed;
            public float Acceleration;
            public float Grip;
            public float Mass;
            public float Radius;
            public float Segment;
            public float WheelBase;
            public float FrontBias;
            public float SteerAngle;
            public float HighSpeedSteer;
            public float YawInertia;
            public float RearGrip;
            public float PowerFalloff;
            public float TipAccel;
            public float DamageTaken;
            public float RamScale;
            public float TowCapacity;
            public float Brake;
            public float Sensitivity;
            public string Model;
        }

        private static readonly Spec[] Specs =
        {
            new Spec { Id = "buggy", Name = "STREET BUGGY", Kind = VehicleKind.Buggy, Description = "Balanced and forgiving. A good first ride.", Price = 0, UpgradeScale = 100, Health = 100f, Accent = new Color(0.2f, 0.5f, 1f),
                MaxSpeed = 12f, Acceleration = 10f, Grip = 9f, Mass = 1f, Radius = 1.15f, Segment = 0.35f, WheelBase = 2.6f, FrontBias = 0.5f, SteerAngle = 32f, HighSpeedSteer = 0.45f, YawInertia = 1.7f, RearGrip = 0.95f, PowerFalloff = 0.3f, TipAccel = 0f, DamageTaken = 1f, RamScale = 1f, TowCapacity = 1f, Brake = 11f, Sensitivity = 1f, Model = "Car_24" },
            new Spec { Id = "tuktuk", Name = "TUK-TUK", Kind = VehicleKind.TukTuk, Description = "Tiny and nimble with a tight turning circle. Tips over if you corner too hard.", Price = 600, UpgradeScale = 80, Health = 70f, Accent = new Color(1f, 0.82f, 0.15f),
                MaxSpeed = 9.5f, Acceleration = 7f, Grip = 7f, Mass = 0.7f, Radius = 0.95f, Segment = 0.25f, WheelBase = 2f, FrontBias = 0.55f, SteerAngle = 42f, HighSpeedSteer = 0.5f, YawInertia = 0.9f, RearGrip = 0.9f, PowerFalloff = 0.25f, TipAccel = 11f, DamageTaken = 1.25f, RamScale = 0.7f, TowCapacity = 0.6f, Brake = 10f, Sensitivity = 0.85f, Model = "" },
            new Spec { Id = "suv", Name = "HEAVY SUV", Kind = VehicleKind.HeavySuv, Description = "Armored and steady. Strong at towing and shrugs off hits.", Price = 1500, UpgradeScale = 120, Health = 140f, Accent = new Color(0.25f, 0.8f, 0.35f),
                MaxSpeed = 11f, Acceleration = 6.5f, Grip = 8f, Mass = 2f, Radius = 1.5f, Segment = 0.85f, WheelBase = 3f, FrontBias = 0.5f, SteerAngle = 28f, HighSpeedSteer = 0.5f, YawInertia = 2.6f, RearGrip = 1f, PowerFalloff = 0.3f, TipAccel = 0f, DamageTaken = 0.85f, RamScale = 1.3f, TowCapacity = 1.5f, Brake = 8.5f, Sensitivity = 1f, Model = "Car_10" },
            new Spec { Id = "monster", Name = "MONSTER TRUCK", Kind = VehicleKind.MonsterTruck, Description = "Huge and heavy. Slow to turn, but a ram hit sends rivals flying.", Price = 2500, UpgradeScale = 140, Health = 160f, Accent = new Color(1f, 0.45f, 0.1f),
                MaxSpeed = 10.5f, Acceleration = 4.8f, Grip = 6.5f, Mass = 2.6f, Radius = 1.7f, Segment = 0.6f, WheelBase = 3.2f, FrontBias = 0.5f, SteerAngle = 24f, HighSpeedSteer = 0.6f, YawInertia = 3.2f, RearGrip = 1f, PowerFalloff = 0.25f, TipAccel = 0f, DamageTaken = 0.75f, RamScale = 1.8f, TowCapacity = 1.8f, Brake = 7.5f, Sensitivity = 1.05f, Model = "Car_15" },
            new Spec { Id = "supercar", Name = "SUPER CAR", Kind = VehicleKind.SuperCar, Description = "Very fast and grippy, but fragile and twitchy when it slides.", Price = 3500, UpgradeScale = 160, Health = 80f, Accent = new Color(0.9f, 0.2f, 0.25f),
                MaxSpeed = 16.5f, Acceleration = 18f, Grip = 11f, Mass = 0.8f, Radius = 1f, Segment = 0.8f, WheelBase = 2.9f, FrontBias = 0.45f, SteerAngle = 28f, HighSpeedSteer = 0.4f, YawInertia = 1.9f, RearGrip = 0.88f, PowerFalloff = 0.38f, TipAccel = 0f, DamageTaken = 1.15f, RamScale = 0.8f, TowCapacity = 0.7f, Brake = 15f, Sensitivity = 0.8f, Model = "Car_12" }
        };

        public static VehicleCatalog Build()
        {
            AssetUtil.EnsureFolder(ProjectPaths.Vehicles);
            VehicleData[] vehicles = new VehicleData[Specs.Length];

            for (int i = 0; i < Specs.Length; i++)
            {
                vehicles[i] = BuildVehicle(Specs[i]);
            }

            VehicleCatalog catalog = AssetUtil.LoadOrCreate<VehicleCatalog>(ProjectPaths.VehicleCatalog);
            SerializedObject so = SerializedUtil.Open(catalog);
            SerializedUtil.SetReferences(so, "vehicles", vehicles);
            SerializedUtil.Apply(so);
            AssetUtil.Save(catalog);
            return catalog;
        }

        private static VehicleData BuildVehicle(Spec spec)
        {
            CarTuningData tuning = BuildTuning(spec);
            VehicleData data = AssetUtil.LoadOrCreate<VehicleData>(ProjectPaths.Vehicles + "/" + spec.Id + ".asset");
            SerializedObject so = SerializedUtil.Open(data);
            SerializedUtil.SetString(so, "vehicleId", spec.Id);
            SerializedUtil.SetString(so, "displayName", spec.Name);
            so.FindProperty("kind").enumValueIndex = (int)spec.Kind;
            SerializedUtil.SetString(so, "description", spec.Description);
            SerializedUtil.SetReference(so, "tuning", tuning);
            SerializedUtil.SetReference(so, "modelPrefab", string.IsNullOrEmpty(spec.Model) ? null : AssetDatabase.LoadAssetAtPath<GameObject>("Assets/DeathCarAssets/Prefabs/Cars/" + spec.Model + ".prefab"));
            SerializedUtil.SetFloat(so, "maxHealth", spec.Health);
            SerializedUtil.SetInt(so, "price", spec.Price);
            SerializedUtil.SetInt(so, "upgradeCostScale", spec.UpgradeScale);
            SerializedUtil.SetColor(so, "accent", spec.Accent);
            SerializedUtil.Apply(so);
            AssetUtil.Save(data);
            return data;
        }

        private static CarTuningData BuildTuning(Spec spec)
        {
            CarTuningData tuning = AssetUtil.LoadOrCreate<CarTuningData>(ProjectPaths.Vehicles + "/" + spec.Id + "_tuning.asset");
            SerializedObject so = SerializedUtil.Open(tuning);
            SerializedUtil.SetFloat(so, "maxSpeed", spec.MaxSpeed);
            SerializedUtil.SetFloat(so, "acceleration", spec.Acceleration);
            SerializedUtil.SetFloat(so, "grip", spec.Grip);
            SerializedUtil.SetFloat(so, "mass", spec.Mass);
            SerializedUtil.SetFloat(so, "radius", spec.Radius);
            SerializedUtil.SetFloat(so, "segmentHalfLength", spec.Segment);
            SerializedUtil.SetFloat(so, "wheelBase", spec.WheelBase);
            SerializedUtil.SetFloat(so, "frontWeightBias", spec.FrontBias);
            SerializedUtil.SetFloat(so, "maxSteerAngle", spec.SteerAngle);
            SerializedUtil.SetFloat(so, "highSpeedSteerFraction", spec.HighSpeedSteer);
            SerializedUtil.SetFloat(so, "yawInertia", spec.YawInertia);
            SerializedUtil.SetFloat(so, "rearGripFactor", spec.RearGrip);
            SerializedUtil.SetFloat(so, "powerFalloff", spec.PowerFalloff);
            SerializedUtil.SetFloat(so, "tipLateralAccel", spec.TipAccel);
            SerializedUtil.SetFloat(so, "damageTakenScale", spec.DamageTaken);
            SerializedUtil.SetFloat(so, "ramDamageScale", spec.RamScale);
            SerializedUtil.SetFloat(so, "towCapacity", spec.TowCapacity);
            SerializedUtil.SetFloat(so, "brakeDeceleration", spec.Brake);
            SerializedUtil.SetFloat(so, "stickSensitivity", spec.Sensitivity);
            SerializedUtil.Apply(so);
            AssetUtil.Save(tuning);
            return tuning;
        }
    }
}
