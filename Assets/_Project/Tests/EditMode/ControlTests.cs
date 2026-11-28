using MautKaKuva.Controls;
using MautKaKuva.Data;
using NUnit.Framework;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class ControlTests
    {
        private const float Tolerance = 0.0001f;

        [Test]
        public void ShapeInsideDeadZoneIsZero()
        {
            Vector2 result = StickShaper.Shape(new Vector2(0.05f, 0.05f), 0.1f, 0.95f, 1f);

            Assert.AreEqual(Vector2.zero, result);
        }

        [Test]
        public void ShapeAtSaturationIsFullStrength()
        {
            Vector2 result = StickShaper.Shape(new Vector2(0.95f, 0f), 0.1f, 0.95f, 1.35f);

            Assert.AreEqual(1f, result.magnitude, Tolerance);
        }

        [Test]
        public void ShapeKeepsDirection()
        {
            Vector2 result = StickShaper.Shape(new Vector2(0.3f, 0.3f), 0.1f, 0.95f, 1f);

            Assert.AreEqual(result.x, result.y, Tolerance);
            Assert.Greater(result.x, 0f);
        }

        [Test]
        public void ShapeStartsFromZeroJustOutsideDeadZone()
        {
            Vector2 result = StickShaper.Shape(new Vector2(0.1001f, 0f), 0.1f, 0.95f, 1f);

            Assert.Less(result.magnitude, 0.01f);
        }

        [Test]
        public void HigherExponentGivesFinerControlInTheMiddle()
        {
            Vector2 linear = StickShaper.Shape(new Vector2(0.5f, 0f), 0.1f, 0.95f, 1f);
            Vector2 curved = StickShaper.Shape(new Vector2(0.5f, 0f), 0.1f, 0.95f, 2f);

            Assert.Less(curved.magnitude, linear.magnitude);
        }

        [Test]
        public void ShapeNeverGrowsPastOne()
        {
            Vector2 result = StickShaper.Shape(new Vector2(1f, 1f).normalized * 5f, 0.1f, 0.95f, 1.35f);

            Assert.LessOrEqual(result.magnitude, 1f + Tolerance);
        }

        [Test]
        public void ShapeUsesSettingsAsset()
        {
            ControlSettingsData settings = ScriptableObject.CreateInstance<ControlSettingsData>();

            Vector2 result = StickShaper.Shape(new Vector2(0.02f, 0f), settings);

            Assert.AreEqual(Vector2.zero, result);
        }

        [Test]
        public void SmootherMovesTowardTargetWithoutOvershoot()
        {
            StickSmoother smoother = new StickSmoother();

            Vector2 value = smoother.Step(Vector2.right, 0.016f, 0.05f, 0.05f);

            Assert.Greater(value.x, 0f);
            Assert.Less(value.x, 1f);
        }

        [Test]
        public void SmootherReachesTargetEventually()
        {
            StickSmoother smoother = new StickSmoother();

            for (int i = 0; i < 200; i++)
            {
                smoother.Step(Vector2.up, 0.016f, 0.04f, 0.07f);
            }

            Assert.AreEqual(1f, smoother.Value.y, Tolerance);
        }

        [Test]
        public void SmootherWithZeroTimesFollowsInstantly()
        {
            StickSmoother smoother = new StickSmoother();

            Vector2 value = smoother.Step(new Vector2(0.4f, -0.2f), 0.016f, 0f, 0f);

            Assert.AreEqual(new Vector2(0.4f, -0.2f), value);
        }

        [Test]
        public void SmootherReleasesBackToZero()
        {
            StickSmoother smoother = new StickSmoother();
            smoother.Step(Vector2.right, 1f, 0f, 0f);

            for (int i = 0; i < 200; i++)
            {
                smoother.Step(Vector2.zero, 0.016f, 0.04f, 0.07f);
            }

            Assert.AreEqual(0f, smoother.Value.x, Tolerance);
        }

        [Test]
        public void BindingsHaveDefaultsForEveryAction()
        {
            ControlBindingsData bindings = ScriptableObject.CreateInstance<ControlBindingsData>();

            Assert.Greater(bindings.Left.Length, 0);
            Assert.Greater(bindings.Right.Length, 0);
            Assert.Greater(bindings.Up.Length, 0);
            Assert.Greater(bindings.Down.Length, 0);
            Assert.Greater(bindings.KeyboardSlot0.Length, 0);
            Assert.Greater(bindings.GamepadSlot1.Length, 0);
        }
    }
}
