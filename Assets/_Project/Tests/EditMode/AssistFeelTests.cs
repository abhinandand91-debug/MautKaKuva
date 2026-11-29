using System;
using MautKaKuva.Controls;
using MautKaKuva.Data;
using MautKaKuva.Simulation;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class AssistFeelTests
    {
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
            public float AssistStrength { get; set; } = 0.5f;
            public bool AimAssist => false;
            public bool LeftHanded => false;
            public bool HapticsEnabled => false;
            public event Action Changed;
        }

        private sealed class FakeYaw : ICameraYaw
        {
            public float Yaw => 0f;
        }

        private static CarState Car(float sensitivity)
        {
            CarTuningData tuning = ScriptableObject.CreateInstance<CarTuningData>();
            SerializedObject so = new SerializedObject(tuning);
            so.FindProperty("stickSensitivity").floatValue = sensitivity;
            so.ApplyModifiedPropertiesWithoutUndo();
            MatchContext context = TestData.Context();
            CarState car = new CarState(context.NextId(), CarTeam.Player, tuning, 100f, 100f);
            context.Cars.Add(car);
            return car;
        }

        [Test]
        public void SpinCatchCountersASpinWhenThePlayerIsNotSteering()
        {
            float correction = SteeringAssist.SpinCatch(3f, 0f, 1f);

            Assert.Less(correction, -0.1f);
            Assert.Greater(SteeringAssist.SpinCatch(-3f, 0f, 1f), 0.1f);
        }

        [Test]
        public void SpinCatchStaysQuietBelowTheThreshold()
        {
            Assert.AreEqual(0f, SteeringAssist.SpinCatch(0.8f, 0f, 1f), 0.0001f);
        }

        [Test]
        public void SpinCatchFadesWhenThePlayerSteersHard()
        {
            float free = Mathf.Abs(SteeringAssist.SpinCatch(3f, 0f, 1f));
            float busy = Mathf.Abs(SteeringAssist.SpinCatch(3f, 0.9f, 1f));

            Assert.Less(busy, free);
        }

        [Test]
        public void SpinCatchIsOffInSimulationStyle()
        {
            Assert.AreEqual(0f, SteeringAssist.SpinCatch(4f, 0f, 0f), 0.0001f);
        }

        [Test]
        public void ArcadeAssistsMoreThanBalancedMoreThanSimulation()
        {
            ControlPreferences preferences = new ControlPreferences();

            Assert.AreEqual(0.5f, preferences.AssistStrength, 0.001f);
            preferences.CycleAssist();
            Assert.AreEqual(1f, preferences.AssistStrength, 0.001f);
            preferences.CycleAssist();
            Assert.AreEqual(0f, preferences.AssistStrength, 0.001f);
        }

        [Test]
        public void StickSensitivityScalesTheSteering()
        {
            FakeControls controls = new FakeControls { Move = new Vector2(1f, 0.5f) };
            FakePreferences preferences = new FakePreferences { AssistStrength = 0f };
            CarState twitchy = Car(1f);
            CarState calm = Car(0.8f);
            PlayerInputSource source = new PlayerInputSource(controls, preferences, new FakeYaw(), false);
            MatchContext context = TestData.Context();

            float twitchySteer = source.Read(twitchy, context, 0.02f).Steer;
            float calmSteer = source.Read(calm, context, 0.02f).Steer;

            Assert.Less(calmSteer, twitchySteer);
            Assert.AreEqual(0.8f * twitchySteer, calmSteer, 0.001f);
        }

        [Test]
        public void SpinningCarGetsAutomaticCounterSteerFromTheInputSource()
        {
            FakeControls controls = new FakeControls { Move = new Vector2(0f, 1f) };
            FakePreferences preferences = new FakePreferences { AssistStrength = 1f };
            CarState car = Car(1f);
            car.YawRate = 3.5f;
            PlayerInputSource source = new PlayerInputSource(controls, preferences, new FakeYaw(), false);

            float steer = source.Read(car, TestData.Context(), 0.02f).Steer;

            Assert.Less(steer, -0.1f);
        }
    }
}
