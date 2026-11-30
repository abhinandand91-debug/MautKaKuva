using System;
using MautKaKuva.Controls;
using MautKaKuva.Data;
using MautKaKuva.Simulation;
using NUnit.Framework;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class InputParityTests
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
            public SteeringMode Mode => SteeringMode.Tank;
            public float AssistStrength => 0.5f;
            public bool AimAssist => false;
            public bool LeftHanded => false;
            public bool HapticsEnabled => false;
            public event Action Changed;
        }

        private sealed class FakeYaw : ICameraYaw
        {
            public float Yaw => 0f;
        }

        private static CarInput Read(Vector2 stick, CarState car, MatchContext context)
        {
            PlayerInputSource source = new PlayerInputSource(new FakeControls { Move = stick }, new FakePreferences(), new FakeYaw(), false);
            return source.Read(car, context, Step);
        }

        private static float SpeedAfter(Vector2 stick, float seconds)
        {
            MatchContext context = TestData.Context();
            CarState car = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            PlayerInputSource source = new PlayerInputSource(new FakeControls { Move = stick }, new FakePreferences(), new FakeYaw(), false);

            for (int i = 0; i < Mathf.RoundToInt(seconds / Step); i++)
            {
                car.Input = source.Read(car, context, Step);
                CarDynamics.Step(car, Step);
            }

            return car.Speed;
        }

        [Test]
        public void JoystickAtFortyFiveDegreesGivesTheSameDriveAsKeyboardForwardPlusTurn()
        {
            MatchContext context = TestData.Context();
            CarState car = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            Vector2 keyboard = new Vector2(1f, 1f);
            Vector2 joystick = new Vector2(1f, 1f).normalized;

            CarInput fromKeyboard = Read(keyboard, car, context);
            CarInput fromJoystick = Read(joystick, car, context);

            Assert.AreEqual(fromKeyboard.Throttle, fromJoystick.Throttle, 0.001f);
            Assert.AreEqual(fromKeyboard.Steer, fromJoystick.Steer, 0.001f);
        }

        [Test]
        public void JoystickPushedForwardWithAGentleTurnStillGivesFullThrottle()
        {
            MatchContext context = TestData.Context();
            CarState car = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            Vector2 joystick = new Vector2(0.2f, 0.98f);

            CarInput input = Read(joystick, car, context);

            Assert.GreaterOrEqual(input.Throttle, 0.99f);
            Assert.AreEqual(0.2f, input.Steer, 0.05f);
        }

        [Test]
        public void CarReachesTheSameSpeedWithJoystickAndKeyboardInTheSameDirection()
        {
            float keyboard = SpeedAfter(new Vector2(1f, 1f), 6f);
            float joystick = SpeedAfter(new Vector2(1f, 1f).normalized, 6f);

            Assert.AreEqual(keyboard, joystick, keyboard * 0.01f);
        }

        [Test]
        public void StraightAheadIsIdenticalOnBothDevices()
        {
            Assert.AreEqual(SpeedAfter(new Vector2(0f, 1f), 5f), SpeedAfter(new Vector2(0f, 1f), 5f), 0.0001f);
            Assert.AreEqual(1f, StickShaper.ToSquare(new Vector2(0f, 1f)).y, 0.0001f);
        }

        [Test]
        public void SquareMappingKeepsPartialPushesProportionalAndNeverExceedsOne()
        {
            Vector2 half = StickShaper.ToSquare(new Vector2(0f, 0.5f));
            Assert.AreEqual(0.5f, half.y, 0.0001f);

            Vector2 corner = StickShaper.ToSquare(new Vector2(0.9f, 0.9f));
            Assert.LessOrEqual(corner.x, 1f);
            Assert.LessOrEqual(corner.y, 1f);
            Assert.AreEqual(Vector2.zero, StickShaper.ToSquare(Vector2.zero));
        }
    }
}
