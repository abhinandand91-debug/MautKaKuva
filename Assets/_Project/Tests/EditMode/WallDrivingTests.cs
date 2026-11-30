using System;
using MautKaKuva.Controls;
using MautKaKuva.Data;
using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using NUnit.Framework;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class WallDrivingTests
    {
        private const float Step = 0.02f;

        private sealed class FakeControls : IPlayerControls
        {
            public InputDeviceKind ActiveDevice => InputDeviceKind.Touch;
            public Vector2 Move { get; set; }
            public bool Slot0Held => false;
            public bool Slot1Held => false;
        }

        private sealed class FakePreferences : IControlPreferences
        {
            public SteeringMode Mode => SteeringMode.Direction;
            public float AssistStrength => 0.5f;
            public bool AimAssist => false;
            public bool LeftHanded => false;
            public bool HapticsEnabled => false;
            public event Action Changed;
        }

        private sealed class ChaseYaw : ICameraYaw
        {
            public CarState Car;
            public float Yaw => Car.Heading;
        }

        private static float Escape(CarTuningData tuning, Vector2 stick)
        {
            MatchContext context = TestData.Context();
            CarState car = new CarState(context.NextId(), CarTeam.Player, tuning, 100f, 100f);
            context.Cars.Add(car);
            float radius = context.Config.ArenaRadius;
            car.Heading = AngleUtil.HeadingOf(Vector2.right);
            car.Position = new Vector2(radius - car.Radius - 0.2f, 0f);
            car.PreviousPosition = car.Position;
            car.Velocity = AngleUtil.Forward(car.Heading) * 8f;
            MovementSystem movement = new MovementSystem();
            FakeControls controls = new FakeControls { Move = stick };
            PlayerInputSource source = new PlayerInputSource(controls, new FakePreferences(), new ChaseYaw { Car = car }, false);

            for (int i = 0; i < Mathf.RoundToInt(6f / Step); i++)
            {
                car.Input = source.Read(car, context, Step);
                movement.Tick(context, Step);
            }

            return radius - car.Position.magnitude;
        }

        [Test]
        public void StandingStartWithASlightTurnNeverReverses()
        {
            foreach (Vector2 stick in new[] { new Vector2(0.3f, 0.9f), new Vector2(-0.3f, 0.9f), new Vector2(0.5f, 0.8f), Vector2.up })
            {
                MatchContext context = TestData.Context();
                CarState car = new CarState(context.NextId(), CarTeam.Player, TestData.Tuning(), 100f, 100f);
                context.Cars.Add(car);
                MovementSystem movement = new MovementSystem();
                PlayerInputSource source = new PlayerInputSource(new FakeControls { Move = stick }, new FakePreferences(), new ChaseYaw { Car = car }, false);
                float lowestThrottle = 1f;
                float peakSpeed = 0f;

                for (int i = 0; i < Mathf.RoundToInt(4f / Step); i++)
                {
                    car.Input = source.Read(car, context, Step);
                    lowestThrottle = Mathf.Min(lowestThrottle, car.Input.Throttle);
                    movement.Tick(context, Step);
                    peakSpeed = Mathf.Max(peakSpeed, car.Speed);
                }

                Assert.Greater(lowestThrottle, 0f, "stick " + stick + " reversed");
                Assert.Greater(peakSpeed, 5f, "stick " + stick + " did not drive");
            }
        }

        [Test]
        public void CarNoseFirstAtTheWallGetsFreeWhateverTheStickDirection()
        {
            foreach (string name in new[] { "default" })
            {
                foreach (Vector2 stick in new[] { new Vector2(-0.7f, 0.7f), new Vector2(0.7f, 0.7f), Vector2.left, Vector2.right, Vector2.down })
                {
                    float gap = Escape(TestData.Tuning(), stick);

                    Assert.Greater(gap, 3.5f, name + " stick " + stick + " stayed at the wall, gap " + gap);
                }
            }
        }

        private static CarTuningData FootballTuning()
        {
            return UnityEditor.AssetDatabase.LoadAssetAtPath<CarTuningData>("Assets/_Project/Data/FootballCarTuning.asset");
        }

        private static float FullLockTurnSpan(bool boost)
        {
            MatchContext context = TestData.Context();
            CarState car = new CarState(context.NextId(), CarTeam.Player, FootballTuning(), 100f, 100f);
            car.BoostSpeedFactor = 1.3f;
            car.BoostAccelFactor = 1.6f;
            car.BoostActive = boost;
            car.Input.Throttle = 1f;

            for (int i = 0; i < 400; i++)
            {
                CarDynamics.Step(car, Step);
            }

            car.Input.Steer = 1f;
            Vector2 min = car.Position;
            Vector2 max = car.Position;

            for (int i = 0; i < 400; i++)
            {
                CarDynamics.Step(car, Step);
                min = Vector2.Min(min, car.Position);
                max = Vector2.Max(max, car.Position);
            }

            return Mathf.Max(max.x - min.x, max.y - min.y);
        }

        [Test]
        public void FootballCarTurnsTightEnoughToChaseTheBallInTheArena()
        {
            Assert.Less(FullLockTurnSpan(false), 13f);
            Assert.Less(FullLockTurnSpan(true), 15f);
        }

        [Test]
        public void BoostDoesNotBlockBrakingOrReversing()
        {
            MatchContext context = TestData.Context();
            CarState car = new CarState(context.NextId(), CarTeam.Player, FootballTuning(), 100f, 100f);
            car.BoostActive = true;
            car.Input.Throttle = -0.8f;

            Assert.Less(car.EffectiveThrottle(), 0f);
        }

        [Test]
        public void HoldingForwardThroughAGatedCountdownNeverReversesAtKickoff()
        {
            MatchContext context = TestData.Context();
            CarState car = new CarState(context.NextId(), CarTeam.Player, TestData.Tuning(), 100f, 100f);
            context.Cars.Add(car);
            PlayerInputSource source = new PlayerInputSource(new FakeControls { Move = Vector2.up }, new FakePreferences(), new ChaseYaw { Car = car }, false);
            context.InputGated = true;

            for (int i = 0; i < Mathf.RoundToInt(4f / Step); i++)
            {
                source.Read(car, context, Step);
            }

            context.InputGated = false;
            CarInput first = source.Read(car, context, Step);

            Assert.Greater(first.Throttle, 0.5f);
        }
    }
}
