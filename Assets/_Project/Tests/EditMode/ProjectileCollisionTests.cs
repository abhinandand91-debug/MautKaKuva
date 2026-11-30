using System.Collections.Generic;
using MautKaKuva.Data;
using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class ProjectileCollisionTests
    {
        private const float Radius = 1.25f;

        private static CarState Car(MatchContext context, CarTeam team, Vector2 position)
        {
            CarTuningData tuning = ScriptableObject.CreateInstance<CarTuningData>();
            SerializedObject so = new SerializedObject(tuning);
            so.FindProperty("radius").floatValue = Radius;
            so.ApplyModifiedPropertiesWithoutUndo();
            CarState car = new CarState(context.NextId(), team, tuning, 100f, 100f);
            car.Position = position;
            car.PreviousPosition = position;
            context.Cars.Add(car);
            return car;
        }

        private static MatchContext Context(out CarState shooter)
        {
            MatchContext context = TestData.Context();
            shooter = Car(context, CarTeam.Player, new Vector2(-40f, -40f));
            context.PlayerCarId = shooter.Id;
            return context;
        }

        private static ProjectileState Shot(MatchContext context, CarState owner, Vector2 start, Vector2 direction, float speed, float range = 100f, float freeze = 0f)
        {
            ProjectileState shot = new ProjectileState(context.NextId(), owner, start, direction.normalized, speed, 10f, range, freeze);
            context.Projectiles.Add(shot);
            return shot;
        }

        private static void Move(CarState car, Vector2 from, Vector2 to)
        {
            car.PreviousPosition = from;
            car.Position = to;
        }

        private static void Tick(MatchContext context, float dt)
        {
            new ProjectileSystem().Tick(context, dt);
            new CleanupSystem().Tick(context, dt);
        }

        private static bool WasHit(CarState car)
        {
            return car.Health < 99.99f;
        }

        [Test]
        public void HitsAStationaryTargetThatLiesBetweenTheTwoPositions()
        {
            MatchContext context = Context(out CarState shooter);
            CarState target = Car(context, CarTeam.Enemy, new Vector2(0f, 3f));
            ProjectileState shot = Shot(context, shooter, Vector2.zero, Vector2.up, 60f);

            new ProjectileSystem().Tick(context, 0.1f);

            Assert.IsTrue(WasHit(target), "end position (0,6) is 3 units past the target; only a swept test sees it");
            Assert.AreEqual(3f - Radius, shot.Position.y, 0.001f, "hit position is where the path first touches the hull");
            Assert.IsFalse(shot.IsAlive);
        }

        [Test]
        public void MissesATargetOutsideTheSweptPath()
        {
            MatchContext context = Context(out CarState shooter);
            CarState target = Car(context, CarTeam.Enemy, new Vector2(Radius + 0.5f, 3f));
            Shot(context, shooter, Vector2.zero, Vector2.up, 60f);

            new ProjectileSystem().Tick(context, 0.1f);

            Assert.IsFalse(WasHit(target));
        }

        [Test]
        public void HitsAMovingTargetThatCrossesThePathDuringTheTick()
        {
            MatchContext context = Context(out CarState shooter);
            CarState target = Car(context, CarTeam.Enemy, new Vector2(3f, 3f));
            Move(target, new Vector2(-3f, 3f), new Vector2(3f, 3f));
            Shot(context, shooter, Vector2.zero, Vector2.up, 60f);

            new ProjectileSystem().Tick(context, 0.1f);

            Assert.IsTrue(WasHit(target), "neither end position touches the target, the crossing does");
        }

        [Test]
        public void HandlesTargetAndProjectileMovingTheSameWay()
        {
            MatchContext context = Context(out CarState shooter);
            CarState target = Car(context, CarTeam.Enemy, new Vector2(0f, 6f));
            Move(target, new Vector2(0f, 3f), new Vector2(0f, 6f));
            Shot(context, shooter, Vector2.zero, Vector2.up, 80f);

            new ProjectileSystem().Tick(context, 0.1f);

            Assert.IsTrue(WasHit(target), "projectile 8 per tick overtakes a target moving 3 per tick");
        }

        [Test]
        public void SlowerProjectileNeverCatchesAFasterTargetMovingAway()
        {
            MatchContext context = Context(out CarState shooter);
            CarState target = Car(context, CarTeam.Enemy, new Vector2(0f, 20f));
            Move(target, new Vector2(0f, 5f), new Vector2(0f, 20f));
            Shot(context, shooter, Vector2.zero, Vector2.up, 40f);

            new ProjectileSystem().Tick(context, 0.1f);

            Assert.IsFalse(WasHit(target));
        }

        [Test]
        public void HandlesTargetAndProjectileMovingTowardEachOther()
        {
            MatchContext context = Context(out CarState shooter);
            CarState target = Car(context, CarTeam.Enemy, new Vector2(0f, 4f));
            Move(target, new Vector2(0f, 12f), new Vector2(0f, 4f));
            Shot(context, shooter, Vector2.zero, Vector2.up, 40f);

            new ProjectileSystem().Tick(context, 0.1f);

            Assert.IsTrue(WasHit(target));
        }

        [Test]
        public void ZeroLengthProjectileMovementIsSafe()
        {
            MatchContext context = Context(out CarState shooter);
            CarState inside = Car(context, CarTeam.Enemy, new Vector2(10f, 0f));
            Shot(context, shooter, new Vector2(10.5f, 0f), Vector2.up, 0f);
            CarState outside = Car(context, CarTeam.Enemy, new Vector2(30f, 0f));
            Shot(context, shooter, new Vector2(20f, 0f), Vector2.up, 0f);
            CarState arriving = Car(context, CarTeam.Enemy, new Vector2(25f, 5f));
            Move(arriving, new Vector2(25f, 20f), new Vector2(25f, 5f));
            Shot(context, shooter, new Vector2(25f, 5f), Vector2.up, 0f);

            Assert.DoesNotThrow(() => new ProjectileSystem().Tick(context, 0.1f));

            Assert.IsTrue(WasHit(inside));
            Assert.IsFalse(WasHit(outside));
            Assert.IsTrue(WasHit(arriving), "a target driving into a standing projectile is a hit");
        }

        [Test]
        public void ZeroTargetMovementWorksLikeTheStaticCase()
        {
            MatchContext context = Context(out CarState shooter);
            CarState target = Car(context, CarTeam.Enemy, new Vector2(0f, 5f));
            Move(target, target.Position, target.Position);
            Shot(context, shooter, Vector2.zero, Vector2.up, 100f);

            new ProjectileSystem().Tick(context, 0.1f);

            Assert.IsTrue(WasHit(target));
        }

        [Test]
        public void GrazingExactlyAtTheCollisionRadiusCountsAsAHit()
        {
            MatchContext context = Context(out CarState shooter);
            CarState touching = Car(context, CarTeam.Enemy, new Vector2(Radius, 4f));
            Shot(context, shooter, Vector2.zero, Vector2.up, 60f);
            new ProjectileSystem().Tick(context, 0.1f);
            Assert.IsTrue(WasHit(touching));

            MatchContext missContext = Context(out CarState otherShooter);
            CarState passing = Car(missContext, CarTeam.Enemy, new Vector2(Radius + 0.01f, 4f));
            Shot(missContext, otherShooter, Vector2.zero, Vector2.up, 60f);
            new ProjectileSystem().Tick(missContext, 0.1f);
            Assert.IsFalse(WasHit(passing));
        }

        [Test]
        public void ContactExactlyAtTheEndOfTheSegmentIsAHit()
        {
            MatchContext context = Context(out CarState shooter);
            CarState target = Car(context, CarTeam.Enemy, new Vector2(0f, 5f + Radius));
            Shot(context, shooter, Vector2.zero, Vector2.up, 50f);

            new ProjectileSystem().Tick(context, 0.1f);

            Assert.IsTrue(WasHit(target));
        }

        [Test]
        public void LongHullsAreSweptAlongTheirWholeBody()
        {
            MatchContext context = Context(out CarState shooter);
            CarState truck = Car(context, CarTeam.Enemy, new Vector2(0f, 10f));
            SerializedObject so = new SerializedObject(truck.Tuning);
            so.FindProperty("segmentHalfLength").floatValue = 2f;
            so.ApplyModifiedPropertiesWithoutUndo();
            truck.Heading = 90f;
            Shot(context, shooter, new Vector2(-6f, 11f), Vector2.right, 80f);

            new ProjectileSystem().Tick(context, 0.1f);

            Assert.IsTrue(WasHit(truck), "the shot enters through the side of a sideways truck");
        }

        [Test]
        public void NearestOfTwoTargetsOnTheSamePathReceivesTheHit()
        {
            MatchContext context = Context(out CarState shooter);
            CarState far = Car(context, CarTeam.Enemy, new Vector2(0f, 5f));
            CarState near = Car(context, CarTeam.Enemy, new Vector2(0f, 3f));
            Shot(context, shooter, Vector2.zero, Vector2.up, 100f);

            new ProjectileSystem().Tick(context, 0.1f);

            Assert.IsTrue(WasHit(near));
            Assert.IsFalse(WasHit(far));
        }

        [Test]
        public void EqualDistanceTargetsAreBrokenByTheLowerIdWhateverTheInsertionOrder()
        {
            for (int reversed = 0; reversed < 2; reversed++)
            {
                MatchContext context = Context(out CarState shooter);
                CarState left = Car(context, CarTeam.Enemy, new Vector2(-0.5f, 5f));
                CarState right = Car(context, CarTeam.Enemy, new Vector2(0.5f, 5f));

                if (reversed == 1)
                {
                    context.Cars.Remove(left);
                    context.Cars.Add(left);
                    context.Cars.Reverse();
                }

                Shot(context, shooter, Vector2.zero, Vector2.up, 100f);
                new ProjectileSystem().Tick(context, 0.1f);

                Assert.IsTrue(WasHit(left), "lower id wins, insertion order " + reversed);
                Assert.IsFalse(WasHit(right));
            }
        }

        [Test]
        public void FriendlyTargetIsSkippedAndTheNextEnemyIsConsidered()
        {
            MatchContext context = Context(out CarState shooter);
            CarState friend = Car(context, CarTeam.Player, new Vector2(0f, 3f));
            CarState enemy = Car(context, CarTeam.Enemy, new Vector2(0f, 6f));
            Shot(context, shooter, Vector2.zero, Vector2.up, 100f);

            new ProjectileSystem().Tick(context, 0.1f);

            Assert.IsFalse(WasHit(friend));
            Assert.IsTrue(WasHit(enemy));
        }

        [Test]
        public void InvalidTargetsDoNotBlockValidOnesBehindThem()
        {
            MatchContext context = Context(out CarState shooter);
            CarState frozen = Car(context, CarTeam.Enemy, new Vector2(0f, 2.5f));
            frozen.Phase = CarPhase.Frozen;
            CarState dead = Car(context, CarTeam.Enemy, new Vector2(0f, 3.5f));
            dead.IsAlive = false;
            CarState doomed = Car(context, CarTeam.Enemy, new Vector2(0f, 4.5f));
            doomed.Phase = CarPhase.Doomed;
            CarState valid = Car(context, CarTeam.Enemy, new Vector2(0f, 6f));
            Shot(context, shooter, Vector2.zero, Vector2.up, 100f);

            new ProjectileSystem().Tick(context, 0.1f);

            Assert.IsTrue(WasHit(valid));
            Assert.AreEqual(100f, frozen.Health);
            Assert.AreEqual(100f, doomed.Health);
        }

        [Test]
        public void AProjectileProducesExactlyOneHitAndIsRemoved()
        {
            MatchContext context = Context(out CarState shooter);
            CarState first = Car(context, CarTeam.Enemy, new Vector2(0f, 3f));
            CarState second = Car(context, CarTeam.Enemy, new Vector2(0f, 3.2f));
            int hits = 0;
            context.Events.DamageDealt += (car, amount, attacker) => hits++;
            Shot(context, shooter, Vector2.zero, Vector2.up, 100f);

            Tick(context, 0.1f);
            Tick(context, 0.1f);

            Assert.AreEqual(1, hits);
            Assert.AreEqual(0, context.Projectiles.Count);
        }

        [Test]
        public void FreezeProjectilesStillFreezeWithoutDamage()
        {
            MatchContext context = Context(out CarState shooter);
            CarState target = Car(context, CarTeam.Enemy, new Vector2(0f, 3f));
            Shot(context, shooter, Vector2.zero, Vector2.up, 60f, 100f, 4f);

            new ProjectileSystem().Tick(context, 0.1f);

            Assert.AreEqual(CarPhase.Frozen, target.Phase);
            Assert.AreEqual(100f, target.Health);
        }

        [Test]
        public void DamageProjectilesStillApplyTheSameDamage()
        {
            MatchContext context = Context(out CarState shooter);
            CarState target = Car(context, CarTeam.Enemy, new Vector2(0f, 3f));
            Shot(context, shooter, Vector2.zero, Vector2.up, 60f);

            new ProjectileSystem().Tick(context, 0.1f);

            float expected = 10f * shooter.DamageScale * target.Tuning.DamageTakenScale;
            Assert.AreEqual(100f - expected, target.Health, 0.001f);
            Assert.AreEqual(shooter.Id, target.LastAttackerId);
        }

        [Test]
        public void ShooterAndFriendlyFireRulesAreUnchanged()
        {
            MatchContext context = Context(out CarState shooter);
            shooter.Position = new Vector2(0f, 3f);
            shooter.PreviousPosition = shooter.Position;
            CarState friend = Car(context, CarTeam.Player, new Vector2(0f, 6f));
            Shot(context, shooter, Vector2.zero, Vector2.up, 100f);

            new ProjectileSystem().Tick(context, 0.1f);

            Assert.IsFalse(WasHit(shooter));
            Assert.IsFalse(WasHit(friend));
        }

        [Test]
        public void RangeStillLimitsWhatTheSweepCanReach()
        {
            MatchContext context = Context(out CarState shooter);
            CarState reachable = Car(context, CarTeam.Enemy, new Vector2(0f, 3.5f));
            Shot(context, shooter, Vector2.zero, Vector2.up, 100f, 3f);
            new ProjectileSystem().Tick(context, 0.1f);
            Assert.IsTrue(WasHit(reachable), "contact at 2.25 is inside the 3 unit range");

            MatchContext farContext = Context(out CarState farShooter);
            CarState unreachable = Car(farContext, CarTeam.Enemy, new Vector2(0f, 4.6f));
            ProjectileState expired = Shot(farContext, farShooter, Vector2.zero, Vector2.up, 100f, 3f);
            new ProjectileSystem().Tick(farContext, 0.1f);
            Assert.IsFalse(WasHit(unreachable), "contact at 3.35 is beyond the range even though the step is 10");
            Assert.IsFalse(expired.IsAlive, "range expiry timing is unchanged");
        }

        [Test]
        public void ProjectilesLeaveTheArenaExactlyAsBefore()
        {
            MatchContext context = Context(out CarState shooter);
            float radius = context.Config.ArenaRadius;
            ProjectileState inside = Shot(context, shooter, new Vector2(0f, radius - 5f), Vector2.up, 20f);
            ProjectileState leaving = Shot(context, shooter, new Vector2(0f, radius - 0.5f), Vector2.up, 20f);

            new ProjectileSystem().Tick(context, 0.1f);

            Assert.IsTrue(inside.IsAlive);
            Assert.IsFalse(leaving.IsAlive);
        }

        [Test]
        public void MultipleProjectilesStayIndependent()
        {
            MatchContext context = Context(out CarState shooter);
            CarState a = Car(context, CarTeam.Enemy, new Vector2(0f, 3f));
            CarState b = Car(context, CarTeam.Enemy, new Vector2(10f, 3f));
            ProjectileState first = Shot(context, shooter, Vector2.zero, Vector2.up, 60f);
            ProjectileState second = Shot(context, shooter, new Vector2(10f, 0f), Vector2.up, 60f);
            ProjectileState third = Shot(context, shooter, new Vector2(20f, 0f), Vector2.up, 60f);

            Tick(context, 0.1f);

            Assert.IsTrue(WasHit(a));
            Assert.IsTrue(WasHit(b));
            Assert.IsFalse(first.IsAlive);
            Assert.IsFalse(second.IsAlive);
            Assert.IsTrue(third.IsAlive);
            Assert.AreEqual(1, context.Projectiles.Count, "cleanup removed only the two that hit");
        }

        [Test]
        public void BotAndPlayerProjectilesUseTheSameCollisionRules()
        {
            MatchContext context = Context(out CarState player);
            CarState bot = Car(context, CarTeam.Enemy, new Vector2(30f, 0f));
            CarState playerTarget = Car(context, CarTeam.Player, new Vector2(33f, 3f));
            CarState botTarget = Car(context, CarTeam.Enemy, new Vector2(3f, 3f));
            Shot(context, bot, new Vector2(33f, 0f), Vector2.up, 60f);
            Shot(context, player, Vector2.zero, Vector2.up, 60f);
            Move(botTarget, new Vector2(3f, 3f), new Vector2(3f, 3f));

            Tick(context, 0.1f);

            Assert.IsTrue(WasHit(playerTarget), "a bot shot passes through the stationary-sweep check like any other");
        }

        [Test]
        public void IdenticalSetupsGiveIdenticalHitsAndPositions()
        {
            List<string> first = Run(false);
            List<string> second = Run(false);
            List<string> reversed = Run(true);

            CollectionAssert.AreEqual(first, second);
            CollectionAssert.AreEqual(first, reversed, "result does not depend on collection insertion order");
        }

        private static List<string> Run(bool reverseOrder)
        {
            MatchContext context = Context(out CarState shooter);
            List<CarState> cars = new List<CarState>();

            for (int i = 0; i < 6; i++)
            {
                CarState car = Car(context, CarTeam.Enemy, new Vector2(-2.5f + i, 4f + (i % 3)));
                Move(car, new Vector2(-4f + i, 5f), new Vector2(-2.5f + i, 4f + (i % 3)));
                cars.Add(car);
            }

            if (reverseOrder)
            {
                context.Cars.Reverse();
            }

            List<string> log = new List<string>();

            for (int i = 0; i < 4; i++)
            {
                ProjectileState shot = Shot(context, shooter, new Vector2(-1f + i, 0f), new Vector2(0.1f * i, 1f), 70f);
                new ProjectileSystem().Tick(context, 0.1f);
                string hitId = "none";

                foreach (CarState car in cars)
                {
                    if (WasHit(car) && !log.Exists(entry => entry.StartsWith("car " + car.Id + " ")))
                    {
                        hitId = car.Id.ToString();
                        log.Add("car " + car.Id + " hit by shot " + i);
                    }
                }

                log.Add("shot " + i + " -> " + hitId + " at " + shot.Position.x.ToString("0.0000") + "," + shot.Position.y.ToString("0.0000"));
            }

            return log;
        }

        [Test]
        public void SweptContactMathMatchesTheOldEndpointTestForShortSteps()
        {
            Vector2 axis = Vector2.up;

            Assert.IsTrue(SweptHit.TryFirstContact(new Vector2(0f, -1f), new Vector2(0.1f, 0f), axis, 0f, Radius, out float t));
            Assert.AreEqual(0f, t);
            Assert.IsFalse(SweptHit.TryFirstContact(new Vector2(0f, -3f), new Vector2(0.1f, 0f), axis, 0f, Radius, out float miss));
            Assert.IsTrue(SweptHit.TryFirstContact(new Vector2(0f, -3f), new Vector2(0f, 3f), axis, 0.5f, Radius, out float entry));
            Assert.AreEqual((3f - 0.5f - Radius) / 3f, entry, 0.0001f);
        }
    }
}
