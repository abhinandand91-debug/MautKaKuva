using System;
using MautKaKuva.Controls;
using MautKaKuva.Data;
using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class TurretAimTests
    {
        private const float Step = 0.02f;
        private const float MaxAngle = TargetLock.MaxAimAngle;

        private sealed class FakeControls : IPlayerControls
        {
            public InputDeviceKind ActiveDevice => InputDeviceKind.Touch;
            public Vector2 Move { get; set; }
            public bool Slot0Held { get; set; }
            public bool Slot1Held => false;
        }

        private sealed class FakePreferences : IControlPreferences
        {
            public SteeringMode Mode => SteeringMode.Tank;
            public float AssistStrength => 0f;
            public bool AimAssist { get; set; } = true;
            public bool LeftHanded => false;
            public bool HapticsEnabled => false;
            public event Action Changed;
        }

        private sealed class FakeYaw : ICameraYaw
        {
            public float Yaw => 0f;
        }

        private static MatchContext Context(out CarState player, out CarState enemy, Vector2 enemyPosition)
        {
            MatchContext context = TestData.Context();
            player = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            context.PlayerCarId = player.Id;
            player.Heading = AngleUtil.HeadingOf(Vector2.up);
            enemy = TestData.Car(context, CarTeam.Enemy, enemyPosition, 100f);
            return context;
        }

        private static TargetLock Locked(CarState player, MatchContext context)
        {
            TargetLock targetLock = new TargetLock();
            targetLock.AutoAcquire(player, context);
            Assert.IsTrue(targetLock.Active);
            return targetLock;
        }

        [Test]
        public void GoalYawFollowsAValidTarget()
        {
            MatchContext context = Context(out CarState player, out CarState enemy, new Vector2(10f, 10f));
            TargetLock targetLock = Locked(player, context);

            bool tracking = TurretAimMath.TryGetGoalYaw(targetLock, player, context, MaxAngle, out float yaw);

            Assert.IsTrue(tracking);
            Assert.AreEqual(45f, yaw, 0.5f);
        }

        [Test]
        public void GoalYawIsLimitedToTheConfiguredMaximumAngle()
        {
            MatchContext context = Context(out CarState player, out CarState enemy, new Vector2(0f, 20f));
            TargetLock targetLock = Locked(player, context);
            enemy.Position = new Vector2(30f, 0f);

            TurretAimMath.TryGetGoalYaw(targetLock, player, context, MaxAngle, out float yaw);

            Assert.AreEqual(MaxAngle, yaw, 0.01f);
        }

        [Test]
        public void TurretStopsTrackingWhenTheTargetDies()
        {
            MatchContext context = Context(out CarState player, out CarState enemy, new Vector2(0f, 15f));
            TargetLock targetLock = Locked(player, context);
            enemy.IsAlive = false;

            Assert.IsFalse(TurretAimMath.TryGetGoalYaw(targetLock, player, context, MaxAngle, out float yaw));
            Assert.AreEqual(0f, yaw);
        }

        [Test]
        public void TurretStopsTrackingWhenTheTargetFreezes()
        {
            MatchContext context = Context(out CarState player, out CarState enemy, new Vector2(0f, 15f));
            TargetLock targetLock = Locked(player, context);
            enemy.Phase = CarPhase.Frozen;

            Assert.IsFalse(TurretAimMath.TryGetGoalYaw(targetLock, player, context, MaxAngle, out float yaw));
            Assert.AreEqual(0f, yaw);
        }

        [Test]
        public void TurretHandlesAMissingTargetAndMissingInputs()
        {
            MatchContext context = Context(out CarState player, out CarState enemy, new Vector2(0f, 15f));
            TargetLock targetLock = Locked(player, context);
            context.Cars.Remove(enemy);

            Assert.IsFalse(TurretAimMath.TryGetGoalYaw(targetLock, player, context, MaxAngle, out float missing));
            Assert.IsFalse(TurretAimMath.TryGetGoalYaw(null, player, context, MaxAngle, out float noLock));
            Assert.IsFalse(TurretAimMath.TryGetGoalYaw(targetLock, null, context, MaxAngle, out float noOwner));
            Assert.IsFalse(TurretAimMath.TryGetGoalYaw(targetLock, player, null, MaxAngle, out float noContext));
            Assert.AreEqual(0f, missing + noLock + noOwner + noContext);
        }

        [Test]
        public void StepRespectsTheConfiguredRotationSpeed()
        {
            float yaw = TurretAimMath.StepYaw(0f, 170f, 100f, 0f, 0.1f);

            Assert.AreEqual(10f, yaw, 0.001f);
        }

        [Test]
        public void StepIgnoresInvalidDeltaTime()
        {
            Assert.AreEqual(12f, TurretAimMath.StepYaw(12f, 50f, 400f, 0.1f, -1f));
            Assert.AreEqual(12f, TurretAimMath.StepYaw(12f, 50f, 400f, 0.1f, float.NaN));
            Assert.AreEqual(12f, TurretAimMath.StepYaw(12f, 50f, 400f, 0.1f, float.PositiveInfinity));
        }

        [Test]
        public void StepDoesNotOvershootTheGoal()
        {
            float yaw = 0f;

            for (int i = 0; i < 200; i++)
            {
                yaw = TurretAimMath.StepYaw(yaw, 30f, 420f, 0.08f, Step);
                Assert.LessOrEqual(yaw, 30.0001f);
            }

            Assert.AreEqual(30f, yaw, 0.1f);
        }

        [Test]
        public void TurretFollowsATargetThatMovesAroundTheVehicle()
        {
            MatchContext context = Context(out CarState player, out CarState enemy, new Vector2(0f, 20f));
            TargetLock targetLock = Locked(player, context);
            float yaw = 0f;
            float biggestJump = 0f;

            for (int i = 0; i < 150; i++)
            {
                float angle = -45f + i * 0.6f;
                enemy.Position = AngleUtil.Forward(player.Heading + angle) * 20f;
                TurretAimMath.TryGetGoalYaw(targetLock, player, context, MaxAngle, out float goal);
                float next = TurretAimMath.StepYaw(yaw, goal, 420f, 0.08f, Step);
                biggestJump = Mathf.Max(biggestJump, Mathf.Abs(next - yaw));
                yaw = next;
            }

            Assert.AreEqual(45f, yaw, 6f);
            Assert.LessOrEqual(biggestJump, 420f * Step + 0.001f);
        }

        [Test]
        public void TurretReturnsToIdleOnceTrackingStops()
        {
            float yaw = 0f;

            for (int i = 0; i < 100; i++)
            {
                yaw = TurretAimMath.StepYaw(yaw, 40f, 420f, 0.08f, Step);
            }

            Assert.AreEqual(40f, yaw, 0.5f);

            for (int i = 0; i < 150; i++)
            {
                yaw = TurretAimMath.StepYaw(yaw, 0f, 420f, 0.08f, Step);
            }

            Assert.AreEqual(0f, yaw, 0.5f);
        }

        [Test]
        public void LockedTargetDoesNotSteerTheVehicleWithoutFire()
        {
            MatchContext context = Context(out CarState player, out CarState enemy, new Vector2(15f, 15f));
            TargetLock targetLock = Locked(player, context);
            PlayerInputSource source = new PlayerInputSource(new FakeControls(), new FakePreferences(), new FakeYaw(), true, targetLock);
            float heading = player.Heading;

            for (int i = 0; i < 100; i++)
            {
                player.Input = source.Read(player, context, Step);
                CarDynamics.Step(player, Step);
            }

            Assert.AreEqual(0f, player.Input.Steer, 0.0001f);
            Assert.AreEqual(heading, player.Heading, 0.01f);
        }

        [Test]
        public void LockNudgeWhileFiringFollowsTheAimAssistSetting()
        {
            MatchContext context = Context(out CarState player, out CarState enemy, new Vector2(15f, 15f));
            TargetLock targetLock = Locked(player, context);
            FakeControls controls = new FakeControls { Slot0Held = true };
            FakePreferences preferences = new FakePreferences { AimAssist = false };
            PlayerInputSource source = new PlayerInputSource(controls, preferences, new FakeYaw(), true, targetLock);

            Assert.AreEqual(0f, source.Read(player, context, Step).Steer, 0.0001f);

            preferences.AimAssist = true;
            Assert.Greater(source.Read(player, context, Step).Steer, 0.01f);
        }

        [Test]
        public void TurretAimNeverFiresWithoutExplicitFireInput()
        {
            MatchContext context = Context(out CarState player, out CarState enemy, new Vector2(0f, 15f));
            WeaponData data = ScriptableObject.CreateInstance<WeaponData>();
            SerializedObject so = new SerializedObject(data);
            so.FindProperty("kind").enumValueIndex = (int)WeaponKind.Projectile;
            so.FindProperty("ammo").intValue = 10;
            so.FindProperty("range").floatValue = 40f;
            so.FindProperty("projectileSpeed").floatValue = 30f;
            so.ApplyModifiedPropertiesWithoutUndo();
            player.Weapons.Add(new EquippedWeapon(data));
            TargetLock targetLock = Locked(player, context);
            player.Input.HasAim = true;
            player.Input.AimTargetId = targetLock.TargetId;
            player.Input.Slot0 = false;
            WeaponSystem weapons = new WeaponSystem();

            for (int i = 0; i < 200; i++)
            {
                weapons.Tick(context, Step);
            }

            Assert.AreEqual(0, context.Projectiles.Count);

            player.Input.Slot0 = true;
            weapons.Tick(context, Step);
            Assert.AreEqual(1, context.Projectiles.Count);
        }
    }
}
