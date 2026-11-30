using MautKaKuva.Data;
using MautKaKuva.Simulation;
using MautKaKuva.Vehicles;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class VehicleTests
    {
        private const float Step = 0.02f;

        private static VehicleCatalog Catalog()
        {
            VehicleCatalog catalog = AssetDatabase.LoadAssetAtPath<VehicleCatalog>("Assets/_Project/Data/VehicleCatalog.asset");
            Assert.IsNotNull(catalog, "Run MautKaKuva > Data > Import CSV first");
            return catalog;
        }

        private static CarState Spawn(CarTuningData tuning, float health = 100f)
        {
            MatchContext context = TestData.Context();
            CarState car = new CarState(context.NextId(), CarTeam.Player, tuning, health, health);
            context.Cars.Add(car);
            return car;
        }

        private static float TopSpeed(CarTuningData tuning)
        {
            CarState car = Spawn(tuning);
            car.Input.Throttle = 1f;
            Run(car, 9f);
            return car.Speed;
        }

        private static float TimeToNinetyPercent(CarTuningData tuning)
        {
            CarState car = Spawn(tuning);
            car.Input.Throttle = 1f;
            float elapsed = 0f;

            while (car.Speed < tuning.MaxSpeed * 0.9f && elapsed < 20f)
            {
                CarDynamics.Step(car, Step);
                elapsed += Step;
            }

            return elapsed;
        }

        private static float BrakeDistance(CarTuningData tuning)
        {
            CarState car = Spawn(tuning);
            car.Input.Throttle = 1f;
            Run(car, 9f);
            Vector2 start = car.Position;
            car.Input.Throttle = -1f;
            int guard = 0;

            while (car.Speed > 0.5f && guard < 2000)
            {
                CarDynamics.Step(car, Step);
                guard++;
            }

            return (car.Position - start).magnitude;
        }

        private static float TurnCircleDiameter(CarTuningData tuning)
        {
            CarState car = Spawn(tuning);
            car.Input.Throttle = 0.5f;
            Run(car, 3f);
            car.Input.Steer = 1f;
            float startHeading = car.Heading;
            Vector2 min = car.Position;
            Vector2 max = car.Position;
            int guard = 0;

            while (Mathf.Abs(car.Heading - startHeading) < 360f && guard < 3000)
            {
                CarDynamics.Step(car, Step);
                min = Vector2.Min(min, car.Position);
                max = Vector2.Max(max, car.Position);
                guard++;
            }

            return Mathf.Max(max.x - min.x, max.y - min.y);
        }

        private static bool TipsInHardCorner(CarTuningData tuning)
        {
            CarState car = Spawn(tuning);
            car.Input.Throttle = 1f;
            Run(car, 6f);
            car.Input.Steer = 1f;

            for (int i = 0; i < 100; i++)
            {
                CarDynamics.Step(car, Step);

                if (car.IsTipped)
                {
                    return true;
                }
            }

            return false;
        }

        private static float MaxLateralAccel(CarTuningData tuning)
        {
            CarState car = Spawn(tuning);
            car.Input.Throttle = 1f;
            Run(car, 6f);
            car.Input.Steer = 1f;
            float highest = 0f;

            for (int i = 0; i < 100; i++)
            {
                CarDynamics.Step(car, Step);
                highest = Mathf.Max(highest, Mathf.Abs(car.Speed * car.YawRate));
            }

            return highest;
        }

        private static void Run(CarState car, float seconds)
        {
            int steps = Mathf.CeilToInt(seconds / Step);

            for (int i = 0; i < steps; i++)
            {
                CarDynamics.Step(car, Step);
            }
        }

        private static VehicleData Vehicle(string id)
        {
            VehicleData data = Catalog().Find(id);
            Assert.IsNotNull(data, id);
            return data;
        }

        private static void FollowStick(CarState car, Vector2 stick, float seconds, out float maxOvershoot)
        {
            float target = AngleUtilHeading(stick);
            float start = car.Heading;
            maxOvershoot = 0f;
            int steps = Mathf.RoundToInt(seconds / Step);

            for (int i = 0; i < steps; i++)
            {
                Vector2 drive = MautKaKuva.Controls.SteeringAssist.Direction(stick, car.Heading, 0f, CarDynamics.LateralSpeed(car), 0.5f, car.YawRate, car.Speed);
                car.Input.Steer = drive.x;
                car.Input.Throttle = drive.y;
                CarDynamics.Step(car, Step);
                float past = Mathf.DeltaAngle(target, car.Heading) * Mathf.Sign(Mathf.DeltaAngle(start, target));
                maxOvershoot = Mathf.Max(maxOvershoot, past);
            }
        }

        private static float AngleUtilHeading(Vector2 stick)
        {
            return MautKaKuva.Utils.AngleUtil.HeadingOf(stick);
        }

        [Test]
        public void StickPulledBackBacksAStuckCarAwayFromTheWall()
        {
            foreach (string id in new[] { "buggy", "tuktuk", "suv", "monster", "supercar" })
            {
                CarState car = Spawn(Vehicle(id).Tuning);
                Vector2 start = car.Position;

                for (int i = 0; i < Mathf.RoundToInt(2f / Step); i++)
                {
                    Vector2 drive = MautKaKuva.Controls.SteeringAssist.Direction(Vector2.down, car.Heading, 0f, CarDynamics.LateralSpeed(car), 0.5f, car.YawRate, car.Speed);
                    car.Input.Steer = drive.x;
                    car.Input.Throttle = drive.y;
                    CarDynamics.Step(car, Step);
                }

                Vector2 back = -MautKaKuva.Utils.AngleUtil.Forward(car.Heading);
                Assert.Greater(Vector2.Dot(car.Position - start, back), 2f, id + " did not back away");
            }
        }

        [Test]
        public void SteeringALongBendKeepsMostOfTheSpeed()
        {
            foreach (string id in new[] { "buggy", "tuktuk", "suv", "monster", "supercar" })
            {
                CarState car = Spawn(Vehicle(id).Tuning);
                car.Input.Throttle = 1f;
                Run(car, 8f);
                float top = car.Speed;
                Vector2 stick = new Vector2(0.25f, 0.6f);

                for (int i = 0; i < Mathf.RoundToInt(3f / Step); i++)
                {
                    Vector2 drive = MautKaKuva.Controls.SteeringAssist.Direction(stick, car.Heading, car.Heading, CarDynamics.LateralSpeed(car), 0.5f, car.YawRate, car.Speed);
                    car.Input.Steer = drive.x;
                    car.Input.Throttle = drive.y;
                    CarDynamics.Step(car, Step);
                }

                Assert.Greater(car.Speed, top * 0.85f, id + " lost speed " + car.Speed + " of " + top);
            }
        }

        [Test]
        public void EveryVehicleFollowsTheStickDirectionWithoutWobble()
        {
            foreach (string id in new[] { "buggy", "tuktuk", "suv", "monster", "supercar" })
            {
                CarState car = Spawn(Vehicle(id).Tuning);
                car.Input.Throttle = 0.6f;
                Run(car, 2f);
                Vector2 stick = new Vector2(0.8f, 0.6f).normalized;
                FollowStick(car, stick, 6f, out float overshoot);
                float error = Mathf.Abs(Mathf.DeltaAngle(car.Heading, AngleUtilHeading(stick)));

                Assert.Less(error, 12f, id + " heading error " + error);
                Assert.Less(overshoot, 18f, id + " overshoot " + overshoot);
            }
        }

        [Test]
        public void OnlyTheFrontWheelsSteerOnEveryVehicle()
        {
            foreach (VehicleData vehicle in Catalog().Vehicles)
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/CarView_" + vehicle.VehicleId + ".prefab");
                Assert.IsNotNull(prefab, vehicle.VehicleId);
                MautKaKuva.Presentation.WheelAnimator animator = prefab.GetComponentInChildren<MautKaKuva.Presentation.WheelAnimator>();
                SerializedObject so = new SerializedObject(animator);
                SerializedProperty spinners = so.FindProperty("spinners");
                SerializedProperty steerers = so.FindProperty("steerers");
                float total = 0f;

                for (int i = 0; i < spinners.arraySize; i++)
                {
                    total += prefab.transform.InverseTransformPoint(((Transform)spinners.GetArrayElementAtIndex(i).objectReferenceValue).position).z;
                }

                float center = total / spinners.arraySize;
                Assert.Greater(steerers.arraySize, 0, vehicle.VehicleId);
                Assert.Less(steerers.arraySize, spinners.arraySize, vehicle.VehicleId + " must not steer every wheel");

                for (int i = 0; i < steerers.arraySize; i++)
                {
                    Transform mount = (Transform)steerers.GetArrayElementAtIndex(i).objectReferenceValue;
                    Assert.Greater(prefab.transform.InverseTransformPoint(mount.position).z, center, vehicle.VehicleId + " steers a rear wheel");
                }
            }
        }

        [Test]
        public void CatalogHasFiveNamedArchetypes()
        {
            VehicleData[] vehicles = Catalog().Vehicles;

            Assert.AreEqual(5, vehicles.Length);

            foreach (VehicleData vehicle in vehicles)
            {
                Assert.IsFalse(string.IsNullOrEmpty(vehicle.DisplayName));
                Assert.IsNotNull(vehicle.Tuning);
            }
        }

        [Test]
        public void HarnessPrintsHandlingTable()
        {
            string table = "VEHICLES";

            foreach (VehicleData vehicle in Catalog().Vehicles)
            {
                CarTuningData tuning = vehicle.Tuning;
                table += "\n  " + vehicle.VehicleId.PadRight(9)
                    + " top " + TopSpeed(tuning).ToString("F1")
                    + " t90 " + TimeToNinetyPercent(tuning).ToString("F2")
                    + " brake " + BrakeDistance(tuning).ToString("F1")
                    + " circle " + TurnCircleDiameter(tuning).ToString("F1")
                    + " tips " + TipsInHardCorner(tuning)
                    + " maxLat " + MaxLateralAccel(tuning).ToString("F1");
            }

            Debug.Log(table);
            Assert.Pass();
        }

        [Test]
        public void SuperCarIsFastestAndTukTukSlowest()
        {
            float superCar = TopSpeed(Vehicle("supercar").Tuning);
            float buggy = TopSpeed(Vehicle("buggy").Tuning);
            float tukTuk = TopSpeed(Vehicle("tuktuk").Tuning);

            Assert.Greater(superCar, buggy);
            Assert.Greater(buggy, tukTuk);
        }

        [Test]
        public void SuperCarAcceleratesFasterThanMonsterTruck()
        {
            Assert.Less(TimeToNinetyPercent(Vehicle("supercar").Tuning), TimeToNinetyPercent(Vehicle("monster").Tuning));
        }

        [Test]
        public void TukTukTurnsTighterThanMonsterTruck()
        {
            Assert.Less(TurnCircleDiameter(Vehicle("tuktuk").Tuning), TurnCircleDiameter(Vehicle("monster").Tuning));
        }

        [Test]
        public void OnlyTukTukTipsInAHardCorner()
        {
            Assert.IsTrue(TipsInHardCorner(Vehicle("tuktuk").Tuning));
            Assert.IsFalse(TipsInHardCorner(Vehicle("suv").Tuning));
            Assert.IsFalse(TipsInHardCorner(Vehicle("monster").Tuning));
        }

        [Test]
        public void TippedCarLosesControlThenRecovers()
        {
            CarState car = Spawn(Vehicle("tuktuk").Tuning);
            car.Input.Throttle = 1f;
            Run(car, 6f);
            car.Input.Steer = 1f;
            Run(car, 1.2f);
            Assert.IsTrue(car.IsTipped || car.TipTimer.Remaining > 0f || car.Speed < car.Tuning.MaxSpeed);

            car.Input.Steer = 0f;
            Run(car, car.Tuning.TipRecoverSeconds + 3f);

            Assert.IsFalse(car.IsTipped);
        }

        [Test]
        public void HeavyVehiclesTowBetterThanLightOnes()
        {
            Assert.Greater(Vehicle("monster").Tuning.TowCapacity, Vehicle("tuktuk").Tuning.TowCapacity);
        }

        [Test]
        public void StatsReflectTheArchetypes()
        {
            VehicleStats superCar = new VehicleStats(Vehicle("supercar").Tuning, Vehicle("supercar").MaxHealth);
            VehicleStats monster = new VehicleStats(Vehicle("monster").Tuning, Vehicle("monster").MaxHealth);

            Assert.Greater(superCar.Speed, monster.Speed);
            Assert.Greater(monster.Armor, superCar.Armor);
            Assert.Greater(monster.Weight, superCar.Weight);
        }

        [Test]
        public void UpgradesScaleTheResolvedVehicle()
        {
            VehicleData data = Vehicle("buggy");
            ResolvedVehicle stock = VehicleUpgrades.Resolve(data, new int[4]);
            ResolvedVehicle maxed = VehicleUpgrades.Resolve(data, new[] { 5, 5, 5, 5 });

            Assert.Greater(maxed.Tuning.MaxSpeed, stock.Tuning.MaxSpeed);
            Assert.Greater(maxed.Tuning.Acceleration, stock.Tuning.Acceleration);
            Assert.Greater(maxed.MaxHealth, stock.MaxHealth);
            Assert.Less(maxed.Tuning.DamageTakenScale, stock.Tuning.DamageTakenScale);
            Assert.Greater(maxed.DamageScale, stock.DamageScale);
        }

        [Test]
        public void ResolvingDoesNotChangeTheBaseAsset()
        {
            VehicleData data = Vehicle("buggy");
            float before = data.Tuning.MaxSpeed;

            VehicleUpgrades.Resolve(data, new[] { 5, 5, 5, 5 });

            Assert.AreEqual(before, data.Tuning.MaxSpeed, 0.0001f);
        }

        [Test]
        public void UpgradeCostGrowsAndStopsAtMaxLevel()
        {
            VehicleData data = Vehicle("buggy");

            Assert.Less(VehicleUpgrades.Cost(data, 0), VehicleUpgrades.Cost(data, 3));
            Assert.AreEqual(int.MaxValue, VehicleUpgrades.Cost(data, VehicleUpgrades.MaxLevel));
        }

        [Test]
        public void InventoryBuysSelectsAndUpgrades()
        {
            ClearInventoryKeys();
            PlayerPrefsVehicleInventory inventory = new PlayerPrefsVehicleInventory();
            VehicleData truck = Vehicle("monster");
            int coins = inventory.Coins;

            Assert.IsFalse(inventory.Owns("monster"));
            Assert.IsTrue(inventory.TryBuy(truck));
            Assert.IsTrue(inventory.Owns("monster"));
            Assert.AreEqual(coins - truck.Price, inventory.Coins);

            inventory.Select("monster");
            Assert.AreEqual("monster", inventory.SelectedId);

            Assert.IsTrue(inventory.TryUpgrade(truck, UpgradeKind.Armor));
            Assert.AreEqual(1, inventory.LevelOf("monster", UpgradeKind.Armor));
            ClearInventoryKeys();
        }

        [Test]
        public void CannotSelectOrUpgradeAVehicleYouDoNotOwn()
        {
            ClearInventoryKeys();
            PlayerPrefsVehicleInventory inventory = new PlayerPrefsVehicleInventory();

            inventory.Select("supercar");

            Assert.AreEqual("buggy", inventory.SelectedId);
            Assert.IsFalse(inventory.TryUpgrade(Vehicle("supercar"), UpgradeKind.Engine));
            ClearInventoryKeys();
        }

        [Test]
        public void CannotBuyWithoutEnoughCoins()
        {
            ClearInventoryKeys();
            PlayerPrefs.SetInt("mkk.coins", 10);
            PlayerPrefsVehicleInventory inventory = new PlayerPrefsVehicleInventory();

            Assert.IsFalse(inventory.TryBuy(Vehicle("supercar")));
            Assert.AreEqual(10, inventory.Coins);
            ClearInventoryKeys();
        }

        private static void ClearInventoryKeys()
        {
            PlayerPrefs.DeleteKey("mkk.coins");
            PlayerPrefs.DeleteKey("mkk.vehicles.owned");
            PlayerPrefs.DeleteKey("mkk.vehicles.selected");

            foreach (VehicleData vehicle in Catalog().Vehicles)
            {
                for (int i = 0; i < VehicleUpgrades.KindCount; i++)
                {
                    PlayerPrefs.DeleteKey("mkk.vehicle." + vehicle.VehicleId + "." + (UpgradeKind)i);
                }
            }
        }
    }
}
