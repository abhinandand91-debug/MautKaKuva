using MautKaKuva.Data;
using MautKaKuva.Simulation;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class BoostTests
    {
        private const float Step = 0.02f;

        private static WeaponData BoostData()
        {
            return AssetDatabase.LoadAssetAtPath<WeaponData>("Assets/_Project/Data/Weapons/boost.asset");
        }

        private static CarState CarWithBoost(MatchContext context, bool active)
        {
            CarState car = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            EquippedWeapon boost = new EquippedWeapon(BoostData());
            car.Weapons.Add(boost);

            if (active)
            {
                boost.Active.Start(boost.Data.Duration);
                boost.Cooldown.Start(boost.Data.Duration + boost.Data.Cooldown);
            }

            return car;
        }

        [Test]
        public void BoostWeaponIsStrongerAndLongerThanBefore()
        {
            WeaponData data = BoostData();

            Assert.AreEqual(2.2f, data.Duration, 0.001f);
            Assert.AreEqual(6f, data.Cooldown, 0.001f);
            Assert.AreEqual(1.7f, data.SpeedMultiplier, 0.001f);
            Assert.AreEqual(1.8f, data.AccelerationMultiplier, 0.001f);
        }

        [Test]
        public void ActiveBoostRaisesTopSpeedAndAccelerationAndEndsCleanly()
        {
            MatchContext context = TestData.Context();
            CarState car = CarWithBoost(context, true);

            Assert.AreEqual(1.7f, car.SpeedMultiplier(), 0.001f);
            Assert.AreEqual(1.8f, car.AccelerationFactor(), 0.001f);
            Assert.IsTrue(car.IsBoosting());

            car.Weapons[0].Active.Tick(3f);

            Assert.AreEqual(1f, car.SpeedMultiplier(), 0.001f);
            Assert.AreEqual(1f, car.AccelerationFactor(), 0.001f);
            Assert.IsFalse(car.IsBoosting());
        }

        [Test]
        public void BoostGainsClearlyMoreSpeedInTheSameTime()
        {
            MatchContext boostedContext = TestData.Context();
            MatchContext plainContext = TestData.Context();
            CarState boosted = CarWithBoost(boostedContext, true);
            CarState plain = CarWithBoost(plainContext, false);
            boosted.Input.Throttle = 1f;
            plain.Input.Throttle = 1f;
            float boostedAt1 = 0f;
            float plainAt1 = 0f;

            for (int i = 0; i < 50; i++)
            {
                CarDynamics.Step(boosted, Step);
                CarDynamics.Step(plain, Step);
            }

            boostedAt1 = boosted.Speed;
            plainAt1 = plain.Speed;

            Assert.Greater(boostedAt1, plainAt1 * 1.25f, "boosted " + boostedAt1 + " vs plain " + plainAt1);
        }

        [Test]
        public void BoostFeelValuesAreConfigurable()
        {
            CameraFeelData feel = ScriptableObject.CreateInstance<CameraFeelData>();

            Assert.Greater(feel.BoostPullBack, 0f);
            Assert.Greater(feel.BoostFovKick, 0f);
            Assert.Greater(feel.BoostSharpness, 0f);
        }

        [Test]
        public void FootballBoostStillUsesItsOwnFactors()
        {
            MatchContext context = TestData.Context();
            CarState car = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            car.BoostSpeedFactor = 1.3f;
            car.BoostAccelFactor = 1.6f;
            car.BoostActive = true;

            Assert.AreEqual(1.3f, car.SpeedMultiplier(), 0.001f);
            Assert.AreEqual(1.6f, car.AccelerationFactor(), 0.001f);
        }
    }
}
