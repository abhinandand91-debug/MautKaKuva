using System.Collections;
using MautKaKuva.Presentation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MautKaKuva.Tests
{
    public sealed class TurretMountTests
    {
        private const float Dt = 0.02f;

        private static void Make(float rootYaw, float idleYaw, float speed, out Transform root, out Transform pivot, out TurretMount mount)
        {
            root = new GameObject("Vehicle").transform;
            root.rotation = Quaternion.Euler(0f, rootYaw, 0f);
            pivot = new GameObject("Turret").transform;
            pivot.SetParent(root, false);
            pivot.localRotation = Quaternion.Euler(0f, idleYaw, 0f);
            mount = pivot.gameObject.AddComponent<TurretMount>();
            mount.Configure(pivot, null, speed, 0.05f, 55f);
        }

        private static void Run(TurretMount mount, float goal, int steps)
        {
            for (int i = 0; i < steps; i++)
            {
                mount.Step(goal, Dt);
            }
        }

        [UnityTest]
        public IEnumerator TurretRotatesTowardAValidTarget()
        {
            Make(0f, 0f, 420f, out Transform root, out Transform pivot, out TurretMount mount);
            Run(mount, 40f, 60);
            yield return null;

            Assert.AreEqual(40f, mount.Yaw, 0.5f);
            Assert.AreEqual(40f, Vector3.SignedAngle(root.forward, mount.AimDirection, Vector3.up), 0.6f);
        }

        [UnityTest]
        public IEnumerator TurretNeverRotatesTheVehicle()
        {
            Make(30f, 0f, 420f, out Transform root, out Transform pivot, out TurretMount mount);
            Quaternion before = root.rotation;
            Run(mount, 45f, 80);
            yield return null;

            Assert.AreEqual(0f, Quaternion.Angle(before, root.rotation), 0.0001f);
            Assert.AreEqual(75f, pivot.eulerAngles.y, 0.6f);
        }

        [UnityTest]
        public IEnumerator TurretRespectsTheConfiguredRotationSpeed()
        {
            Make(0f, 0f, 90f, out Transform root, out Transform pivot, out TurretMount mount);
            mount.Step(55f, 0.1f);
            yield return null;

            Assert.LessOrEqual(mount.Yaw, 9.001f);
            Assert.Greater(mount.Yaw, 0f);
        }

        [UnityTest]
        public IEnumerator TurretReturnsToItsIdleOrientation()
        {
            Make(0f, 12f, 420f, out Transform root, out Transform pivot, out TurretMount mount);
            Run(mount, -40f, 60);
            Assert.AreEqual(-40f, mount.Yaw, 0.5f);

            Run(mount, 0f, 120);
            yield return null;

            Assert.AreEqual(0f, mount.Yaw, 0.3f);
            Assert.AreEqual(12f, pivot.localEulerAngles.y, 0.4f);
        }

        [UnityTest]
        public IEnumerator TurretFollowsAMovingTargetWithoutSnapping()
        {
            Make(0f, 0f, 420f, out Transform root, out Transform pivot, out TurretMount mount);
            float previous = 0f;
            float biggestStep = 0f;

            for (int i = 0; i < 200; i++)
            {
                float goal = Mathf.Sin(i * 0.05f) * 50f;
                mount.Step(goal, Dt);
                biggestStep = Mathf.Max(biggestStep, Mathf.Abs(mount.Yaw - previous));
                previous = mount.Yaw;
            }

            yield return null;

            Assert.LessOrEqual(biggestStep, 420f * Dt + 0.001f);
        }

        [UnityTest]
        public IEnumerator TurretStaysInsideItsMaximumAngleAndFlatByDefault()
        {
            Make(0f, 0f, 420f, out Transform root, out Transform pivot, out TurretMount mount);

            for (int i = 0; i < 100; i++)
            {
                mount.Step(170f, 30f, Dt);
            }

            yield return null;

            Assert.AreEqual(55f, mount.Yaw, 0.01f);
            Assert.AreEqual(0f, mount.Elevation, 0.001f);
        }

        [UnityTest]
        public IEnumerator TurretFollowsTheSimulatedYawWithoutTouchingTheVehicle()
        {
            Make(20f, 0f, 420f, out Transform root, out Transform pivot, out TurretMount mount);
            Quaternion before = root.rotation;

            mount.SetYaw(30f);
            yield return null;
            Assert.AreEqual(30f, mount.Yaw, 0.001f);
            Assert.AreEqual(50f, pivot.eulerAngles.y, 0.01f);

            mount.SetYaw(65f);
            yield return null;
            Assert.AreEqual(65f, mount.Yaw, 0.001f, "the simulation is the only authority on the angle limit; the mount applies no limit of its own");
            Assert.AreEqual(-40f, Mathf.DeltaAngle(0f, -40f));
            mount.SetYaw(-40f);
            yield return null;
            Assert.AreEqual(-40f, mount.Yaw, 0.001f);
            Assert.AreEqual(0f, Quaternion.Angle(before, root.rotation), 0.0001f);
        }
    }
}
