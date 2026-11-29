using MautKaKuva.Presentation;
using MautKaKuva.Simulation;
using NUnit.Framework;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class FeelPolishTests
    {
        private const float Step = 0.02f;

        private static CarState Car()
        {
            MatchContext context = TestData.Context();
            return TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
        }

        private static void Drive(CarState car, float seconds)
        {
            for (int i = 0; i < Mathf.CeilToInt(seconds / Step); i++)
            {
                CarDynamics.Step(car, Step);
            }
        }

        [Test]
        public void SteeringRampsInInsteadOfSnapping()
        {
            CarState car = Car();
            car.Input = new CarInput { Throttle = 1f, Steer = 1f };

            CarDynamics.Step(car, Step);

            Assert.Less(car.AppliedSteer, 0.5f);
            Assert.Greater(car.AppliedSteer, 0f);
        }

        [Test]
        public void SteeringReachesFullLockQuickly()
        {
            CarState car = Car();
            car.Input = new CarInput { Throttle = 1f, Steer = 1f };

            Drive(car, 0.3f);

            Assert.AreEqual(1f, car.AppliedSteer, 0.001f);
        }

        [Test]
        public void SteeringReturnsToCenterFasterThanItRose()
        {
            CarState car = Car();
            car.Input = new CarInput { Throttle = 1f, Steer = 1f };
            Drive(car, 0.5f);
            car.Input = new CarInput { Throttle = 1f, Steer = 0f };

            Drive(car, 0.08f);

            Assert.Less(car.AppliedSteer, 0.2f);
        }

        [Test]
        public void SteeringAngleShrinksAtTopSpeed()
        {
            CarState car = Car();
            car.AppliedSteer = 1f;

            float slow = CarDynamics.SteeringAngleDegrees(car, 2f);
            float fast = CarDynamics.SteeringAngleDegrees(car, car.Tuning.MaxSpeed);

            Assert.Greater(slow, fast);
            Assert.Greater(fast, 5f);
        }

        [Test]
        public void BrakingWhileSteeringKeepsMoreOfTheSideSlip()
        {
            CarState normal = Car();
            CarState drifter = Car();
            normal.Velocity = new Vector2(3f, 10f);
            drifter.Velocity = new Vector2(3f, 10f);
            normal.Input = new CarInput { Throttle = 0.2f, Steer = 1f };
            drifter.Input = new CarInput { Throttle = -0.6f, Steer = 1f };
            float before = Mathf.Abs(CarDynamics.LateralSpeed(normal));

            Drive(normal, 0.1f);
            Drive(drifter, 0.1f);

            Assert.IsTrue(CarDynamics.IsDrifting(drifter, 8f));
            Assert.IsFalse(CarDynamics.IsDrifting(normal, 8f));
            Assert.Greater(Mathf.Abs(CarDynamics.LateralSpeed(drifter)), Mathf.Abs(CarDynamics.LateralSpeed(normal)));
            Assert.Greater(before, 0f);
        }

        [Test]
        public void SlowCarStopsCleanlyWhenStickReleased()
        {
            CarState car = Car();
            car.Velocity = Vector2.up * 2.5f;
            car.Input = new CarInput();

            Drive(car, 0.6f);

            Assert.Less(Mathf.Abs(car.Speed), 0.2f);
        }

        [Test]
        public void TrackerSmoothsAJumpButSnapsOnTeleport()
        {
            CameraTracker tracker = new CameraTracker();
            tracker.Snap(Vector3.zero, 0f);

            tracker.Step(new Vector3(1f, 0f, 0f), 0f, 0.016f, 20f, 7f, 8f);
            Assert.Less(tracker.Position.x, 0.5f);

            tracker.Step(new Vector3(50f, 0f, 0f), 0f, 0.016f, 20f, 7f, 8f);
            Assert.AreEqual(50f, tracker.Position.x, 0.001f);
        }

        [Test]
        public void TrackerVelocityIgnoresSingleFrameJitter()
        {
            CameraTracker tracker = new CameraTracker();
            tracker.Snap(Vector3.zero, 0f);

            tracker.Step(new Vector3(0.6f, 0f, 0f), 0f, 0.016f, 20f, 7f, 8f);
            tracker.Step(Vector3.zero, 0f, 0.016f, 20f, 7f, 8f);

            Assert.Less(tracker.Velocity.magnitude, 10f);
        }

        [Test]
        public void CollisionPushIsCappedPerTick()
        {
            MatchContext context = TestData.Context();
            CarState first = TestData.Car(context, CarTeam.Player, new Vector2(0f, 0f), 100f);
            CarState second = TestData.Car(context, CarTeam.Enemy, new Vector2(0.1f, 0f), 100f);

            new CollisionSystem().Tick(context, Step);

            float separation = (second.Position - first.Position).magnitude;
            Assert.Less(separation, 0.1f + 0.36f + 0.001f);
        }

        [Test]
        public void CollisionRaisesEventWithImpulse()
        {
            MatchContext context = TestData.Context();
            CarState first = TestData.Car(context, CarTeam.Player, new Vector2(0f, 0f), 100f);
            CarState second = TestData.Car(context, CarTeam.Enemy, new Vector2(2f, 0f), 100f);
            first.Velocity = new Vector2(10f, 0f);
            float impulse = 0f;
            context.Events.CarsCollided += (a, b, value) => impulse = value;

            new CollisionSystem().Tick(context, Step);

            Assert.Greater(impulse, 1f);
        }
    }
}
