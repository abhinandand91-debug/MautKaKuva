using MautKaKuva.Simulation;
using NUnit.Framework;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class DynamicsTests
    {
        private const float Step = 0.02f;

        private static CarState Driver(Vector2 position, float throttle, float steer)
        {
            MatchContext context = TestData.Context();
            CarState car = TestData.Car(context, CarTeam.Player, position, 100f);
            car.Input.Throttle = throttle;
            car.Input.Steer = steer;
            return car;
        }

        private static void Run(CarState car, float seconds)
        {
            int steps = Mathf.RoundToInt(seconds / Step);

            for (int i = 0; i < steps; i++)
            {
                CarDynamics.Step(car, Step);
            }
        }

        [Test]
        public void FullThrottleReachesMaxSpeed()
        {
            CarState car = Driver(Vector2.zero, 1f, 0f);

            Run(car, 2f);

            Assert.AreEqual(car.Tuning.MaxSpeed, car.Speed, 0.01f);
        }

        [Test]
        public void ReleasingThrottleCoastsInsteadOfStoppingInstantly()
        {
            CarState car = Driver(Vector2.zero, 1f, 0f);
            Run(car, 2f);
            car.Input.Throttle = 0f;

            Run(car, 0.1f);

            Assert.Greater(car.Speed, 0f);
            Assert.Less(car.Speed, car.Tuning.MaxSpeed);
        }

        [Test]
        public void BrakingStopsFasterThanCoasting()
        {
            CarState coasting = Driver(Vector2.zero, 1f, 0f);
            CarState braking = Driver(Vector2.zero, 1f, 0f);
            Run(coasting, 2f);
            Run(braking, 2f);
            coasting.Input.Throttle = 0f;
            braking.Input.Throttle = -1f;

            Run(coasting, 0.3f);
            Run(braking, 0.3f);

            Assert.Less(braking.Speed, coasting.Speed);
        }

        [Test]
        public void TurningAtSpeedCreatesSideSlip()
        {
            CarState car = Driver(Vector2.zero, 1f, 0f);
            Run(car, 2f);
            car.Input.Steer = 1f;

            Run(car, 0.1f);

            Assert.Greater(Mathf.Abs(CarDynamics.LateralSpeed(car)), 0.1f);
        }

        [Test]
        public void LowGripKeepsSlidingLongerThanHighGrip()
        {
            CarState grippy = Driver(Vector2.zero, 1f, 0f);
            CarState slippy = Driver(Vector2.zero, 1f, 0f);
            SetGrip(slippy, 3f);
            Run(grippy, 2f);
            Run(slippy, 2f);
            grippy.Input.Steer = 1f;
            slippy.Input.Steer = 1f;
            Run(grippy, 0.5f);
            Run(slippy, 0.5f);
            grippy.Input.Steer = 0f;
            slippy.Input.Steer = 0f;

            Run(grippy, 0.4f);
            Run(slippy, 0.4f);

            Assert.Greater(Mathf.Abs(CarDynamics.LateralSpeed(slippy)), Mathf.Abs(CarDynamics.LateralSpeed(grippy)));
        }

        [Test]
        public void SlipFadesWhenGoingStraight()
        {
            CarState car = Driver(Vector2.zero, 1f, 1f);
            Run(car, 1.5f);
            car.Input.Steer = 0f;

            Run(car, 1f);

            Assert.Less(Mathf.Abs(CarDynamics.LateralSpeed(car)), 0.05f);
        }

        [Test]
        public void HeadOnImpactSeparatesCars()
        {
            MatchContext context = TestData.Context();
            CarState left = TestData.Car(context, CarTeam.Player, new Vector2(-1.2f, 0f), 100f);
            CarState right = TestData.Car(context, CarTeam.Enemy, new Vector2(1.2f, 0f), 100f);
            left.Velocity = new Vector2(10f, 0f);
            right.Velocity = new Vector2(-10f, 0f);

            new CollisionSystem().Tick(context, Step);

            Assert.Less(left.Velocity.x, 10f);
            Assert.Greater(right.Velocity.x, -10f);
        }

        [Test]
        public void HeavyCarPushesLightCarHarder()
        {
            MatchContext context = TestData.Context();
            CarState heavy = TestData.Car(context, CarTeam.Player, new Vector2(-1.2f, 0f), 100f);
            CarState light = TestData.Car(context, CarTeam.Enemy, new Vector2(1.2f, 0f), 100f);
            SetMass(heavy, 3f);
            heavy.Velocity = new Vector2(10f, 0f);

            new CollisionSystem().Tick(context, Step);

            Assert.Greater(light.Velocity.x, heavy.Velocity.x);
        }

        [Test]
        public void WallBouncesCarBack()
        {
            MatchContext context = TestData.Context();
            CarState car = TestData.Car(context, CarTeam.Player, new Vector2(28.6f, 0f), 100f);
            car.Velocity = new Vector2(10f, 0f);
            car.Position = new Vector2(29.5f, 0f);

            new MovementSystem().Tick(context, Step);

            Assert.Less(car.Velocity.x, 0f);
        }

        private static void SetGrip(CarState car, float grip)
        {
            UnityEditor.SerializedObject so = new UnityEditor.SerializedObject(car.Tuning);
            so.FindProperty("grip").floatValue = grip;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetMass(CarState car, float mass)
        {
            UnityEditor.SerializedObject so = new UnityEditor.SerializedObject(car.Tuning);
            so.FindProperty("mass").floatValue = mass;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
