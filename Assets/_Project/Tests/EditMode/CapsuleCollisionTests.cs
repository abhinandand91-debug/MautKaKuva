using MautKaKuva.Data;
using MautKaKuva.Simulation;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class CapsuleCollisionTests
    {
        private const float Step = 0.02f;

        private static CarTuningData Tuning(float radius, float segment, float mass = 1f)
        {
            CarTuningData tuning = ScriptableObject.CreateInstance<CarTuningData>();
            SerializedObject so = new SerializedObject(tuning);
            so.FindProperty("radius").floatValue = radius;
            so.FindProperty("segmentHalfLength").floatValue = segment;
            so.FindProperty("mass").floatValue = mass;
            so.ApplyModifiedPropertiesWithoutUndo();
            return tuning;
        }

        private static CarState Car(MatchContext context, CarTeam team, Vector2 position, float heading, CarTuningData tuning)
        {
            CarState car = new CarState(context.NextId(), team, tuning, 100f, 100f);
            car.Position = position;
            car.PreviousPosition = position;
            car.Heading = heading;
            context.Cars.Add(car);
            return car;
        }

        [Test]
        public void SideBySideCapsulesOverlapAlongTheirLength()
        {
            MatchContext context = TestData.Context();
            CarTuningData tuning = Tuning(1f, 2f);
            CarState first = Car(context, CarTeam.Player, new Vector2(0f, 0f), 0f, tuning);
            CarState second = Car(context, CarTeam.Enemy, new Vector2(1.5f, 1.5f), 0f, tuning);

            bool overlap = HullGeometry.Overlap(first, second, out Vector2 normal, out float depth, out Vector2 contact);

            Assert.IsTrue(overlap);
            Assert.AreEqual(1f, normal.x, 0.01f);
            Assert.AreEqual(0.5f, depth, 0.01f);
        }

        [Test]
        public void CapsulesFarApartDoNotOverlap()
        {
            MatchContext context = TestData.Context();
            CarTuningData tuning = Tuning(1f, 2f);
            CarState first = Car(context, CarTeam.Player, Vector2.zero, 0f, tuning);
            CarState second = Car(context, CarTeam.Enemy, new Vector2(5f, 0f), 0f, tuning);

            Assert.IsFalse(HullGeometry.Overlap(first, second, out _, out _, out _));
        }

        [Test]
        public void ProjectileDistanceUsesTheWholeBody()
        {
            MatchContext context = TestData.Context();
            CarState car = Car(context, CarTeam.Player, Vector2.zero, 0f, Tuning(1f, 2f));

            float nearTail = HullGeometry.DistanceToPoint(car, new Vector2(0.5f, -2.2f));
            float centerSide = HullGeometry.DistanceToPoint(car, new Vector2(0.5f, 0f));

            Assert.AreEqual(centerSide, nearTail, 0.6f);
            Assert.Less(nearTail, 1f);
        }

        [Test]
        public void OffCenterHitSpinsALongCar()
        {
            MatchContext context = TestData.Context();
            CarTuningData longBody = Tuning(1f, 2f);
            CarState target = Car(context, CarTeam.Player, Vector2.zero, 0f, longBody);
            CarState rammer = Car(context, CarTeam.Enemy, new Vector2(-1.9f, 2.4f), 90f, Tuning(1f, 0f));
            rammer.Velocity = new Vector2(12f, 0f);

            new CollisionSystem().Tick(context, Step);

            Assert.Greater(Mathf.Abs(target.YawRate), 0.1f);
        }

        [Test]
        public void CenterHitDoesNotSpinACircularCar()
        {
            MatchContext context = TestData.Context();
            CarState target = Car(context, CarTeam.Player, Vector2.zero, 0f, Tuning(1.3f, 0f));
            CarState rammer = Car(context, CarTeam.Enemy, new Vector2(-2.4f, 0f), 90f, Tuning(1.3f, 0f));
            rammer.Velocity = new Vector2(12f, 0f);

            new CollisionSystem().Tick(context, Step);

            Assert.AreEqual(0f, target.YawRate, 0.001f);
        }

        [Test]
        public void HeavyRammerBarelyMovesAndLightCarFlies()
        {
            MatchContext context = TestData.Context();
            CarState heavy = Car(context, CarTeam.Player, new Vector2(-2f, 0f), 90f, Tuning(1.3f, 0f, 3f));
            CarState light = Car(context, CarTeam.Enemy, new Vector2(0.4f, 0f), 90f, Tuning(1.3f, 0f, 0.7f));
            heavy.Velocity = new Vector2(10f, 0f);

            new CollisionSystem().Tick(context, Step);

            Assert.Greater(light.Velocity.x, 10f);
            Assert.Greater(heavy.Velocity.x, 3f);
        }

        [Test]
        public void ArenaKeepsTheWholeBodyInside()
        {
            MatchContext context = TestData.Context();
            CarState car = Car(context, CarTeam.Player, new Vector2(0f, context.Config.ArenaRadius), 0f, Tuning(1f, 2f));

            ArenaBounds.KeepInside(context, car);

            Assert.LessOrEqual(HullGeometry.FarthestFromOrigin(car), context.Config.ArenaRadius + 0.01f);
        }

        [Test]
        public void SpinIsClampedForViolentHits()
        {
            MatchContext context = TestData.Context();
            CarState target = Car(context, CarTeam.Player, Vector2.zero, 0f, Tuning(1f, 2.5f, 0.5f));
            CarState rammer = Car(context, CarTeam.Enemy, new Vector2(-1.9f, 3f), 90f, Tuning(1f, 0f, 5f));
            rammer.Velocity = new Vector2(30f, 0f);

            new CollisionSystem().Tick(context, Step);

            Assert.LessOrEqual(Mathf.Abs(target.YawRate), 6.001f);
        }
    }
}
