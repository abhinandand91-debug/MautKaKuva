using MautKaKuva.Controls;
using MautKaKuva.Simulation;
using NUnit.Framework;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class AssistTests
    {
        private const float Tolerance = 0.001f;

        [Test]
        public void DirectionStickForwardKeepsHeadingAtFullThrottle()
        {
            Vector2 drive = SteeringAssist.Direction(Vector2.up, 90f, 90f, 0f, 0f);

            Assert.AreEqual(0f, drive.x, Tolerance);
            Assert.AreEqual(1f, drive.y, Tolerance);
        }

        [Test]
        public void DirectionStickRightSteersRight()
        {
            Vector2 drive = SteeringAssist.Direction(Vector2.right, 0f, 0f, 0f, 0f);

            Assert.Greater(drive.x, 0.5f);
        }

        [Test]
        public void DirectionStickLeftSteersLeft()
        {
            Vector2 drive = SteeringAssist.Direction(Vector2.left, 0f, 0f, 0f, 0f);

            Assert.Less(drive.x, -0.5f);
        }

        [Test]
        public void DirectionStickBehindReversesWhenSlow()
        {
            Vector2 drive = SteeringAssist.Direction(Vector2.down, 0f, 0f, 0f, 0f);

            Assert.Less(drive.y, -0.5f);
        }

        [Test]
        public void DirectionStickBehindBrakesWhenMovingFast()
        {
            Vector2 drive = SteeringAssist.Direction(Vector2.down, 0f, 0f, 0f, 0f, 0f, 10f);

            Assert.AreEqual(0.3f, drive.y, Tolerance);
        }

        [Test]
        public void DirectionFollowsCameraYaw()
        {
            Vector2 drive = SteeringAssist.Direction(Vector2.up, 0f, 90f, 0f, 0f);

            Assert.Greater(drive.x, 0.9f);
        }

        [Test]
        public void DirectionWithNoStickDoesNothing()
        {
            Vector2 drive = SteeringAssist.Direction(Vector2.zero, 30f, 0f, 0f, 1f);

            Assert.AreEqual(Vector2.zero, drive);
        }

        [Test]
        public void TankPassesStickThroughWithoutAssist()
        {
            Vector2 drive = SteeringAssist.Tank(new Vector2(0.4f, 0.8f), 0f, 1f, 0f);

            Assert.AreEqual(0.4f, drive.x, Tolerance);
            Assert.AreEqual(0.8f, drive.y, Tolerance);
        }

        [Test]
        public void TankAssistCounterSteersIntoSlide()
        {
            Vector2 drive = SteeringAssist.Tank(Vector2.zero, 4f, 0.5f, 1f);

            Assert.Greater(drive.x, 0f);
        }

        [Test]
        public void SlideCorrectionIsCapped()
        {
            float correction = SteeringAssist.SlideCorrection(100f, 1f);

            Assert.LessOrEqual(correction, 0.35f + Tolerance);
        }

        [Test]
        public void AimNudgeTurnsTowardTarget()
        {
            Assert.Greater(AimAssist.Nudge(10f), 0f);
            Assert.Less(AimAssist.Nudge(-10f), 0f);
        }

        [Test]
        public void AimAssistFindsTargetInsideCone()
        {
            MatchContext context = TestData.Context();
            CarState player = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            TestData.Car(context, CarTeam.Enemy, new Vector2(2f, 12f), 100f);

            float angle = AimAssist.FindAngle(player, context);

            Assert.IsFalse(float.IsNaN(angle));
            Assert.Greater(angle, 0f);
        }

        [Test]
        public void AimAssistIgnoresTargetOutsideCone()
        {
            MatchContext context = TestData.Context();
            CarState player = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            TestData.Car(context, CarTeam.Enemy, new Vector2(12f, 0f), 100f);

            Assert.IsTrue(float.IsNaN(AimAssist.FindAngle(player, context)));
        }

        [Test]
        public void DefaultPreferencesAreStickLeftRightSteerWithLowAssist()
        {
            ControlPreferences preferences = new ControlPreferences();

            Assert.AreEqual(SteeringMode.Tank, preferences.Mode);
            Assert.AreEqual(0.5f, preferences.AssistStrength, Tolerance);
            Assert.IsTrue(preferences.AimAssist);
            Assert.IsFalse(preferences.LeftHanded);
        }
    }
}
