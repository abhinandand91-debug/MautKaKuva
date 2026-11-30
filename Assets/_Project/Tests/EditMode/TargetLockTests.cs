using MautKaKuva.Controls;
using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using NUnit.Framework;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class TargetLockTests
    {
        private const float Step = 0.02f;

        private static MatchContext Context(out CarState player)
        {
            MatchContext context = TestData.Context();
            player = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            context.PlayerCarId = player.Id;
            player.Heading = AngleUtil.HeadingOf(Vector2.up);
            return context;
        }

        private static CarState Enemy(MatchContext context, Vector2 position)
        {
            return TestData.Car(context, CarTeam.Enemy, position, 100f);
        }

        private static void Run(TargetLock targetLock, CarState player, MatchContext context, float seconds)
        {
            int steps = Mathf.RoundToInt(seconds / Step);

            for (int i = 0; i < steps; i++)
            {
                targetLock.Validate(player, context);
                targetLock.AutoAcquire(player, context);
                targetLock.Refine(player, context, Step);
            }
        }

        [Test]
        public void AcquiresAValidEnemy()
        {
            MatchContext context = Context(out CarState player);
            CarState enemy = Enemy(context, new Vector2(0f, 15f));
            TargetLock targetLock = new TargetLock();

            targetLock.AutoAcquire(player, context);

            Assert.AreEqual(enemy.Id, targetLock.TargetId);
        }

        [Test]
        public void DoesNotAcquireAFriendlyVehicle()
        {
            MatchContext context = Context(out CarState player);
            TestData.Car(context, CarTeam.Player, new Vector2(0f, 10f), 100f);
            TargetLock targetLock = new TargetLock();

            targetLock.AutoAcquire(player, context);

            Assert.IsFalse(targetLock.Active);
        }

        [Test]
        public void DoesNotAcquireItself()
        {
            MatchContext context = Context(out CarState player);
            TargetLock targetLock = new TargetLock();

            targetLock.AutoAcquire(player, context);

            Assert.IsFalse(targetLock.Active);
        }

        [Test]
        public void DoesNotAcquireADeadVehicle()
        {
            MatchContext context = Context(out CarState player);
            CarState enemy = Enemy(context, new Vector2(0f, 12f));
            enemy.IsAlive = false;
            TargetLock targetLock = new TargetLock();

            targetLock.AutoAcquire(player, context);

            Assert.IsFalse(targetLock.Active);
        }

        [Test]
        public void DoesNotAcquireAFrozenVehicle()
        {
            MatchContext context = Context(out CarState player);
            CarState enemy = Enemy(context, new Vector2(0f, 12f));
            enemy.Phase = CarPhase.Frozen;
            TargetLock targetLock = new TargetLock();

            targetLock.AutoAcquire(player, context);

            Assert.IsFalse(targetLock.Active);
        }

        [Test]
        public void DoesNotAcquireAnEnemyOutsideFortyUnits()
        {
            MatchContext context = Context(out CarState player);
            Enemy(context, new Vector2(0f, TargetLock.Range + 1f));
            TargetLock targetLock = new TargetLock();

            targetLock.AutoAcquire(player, context);

            Assert.IsFalse(targetLock.Active);
        }

        [Test]
        public void DropsTheTargetBeyondFiftyFiveUnitsButKeepsItBefore()
        {
            MatchContext context = Context(out CarState player);
            CarState enemy = Enemy(context, new Vector2(0f, 20f));
            TargetLock targetLock = new TargetLock();
            targetLock.AutoAcquire(player, context);

            enemy.Position = new Vector2(0f, TargetLock.DropRange - 1f);
            targetLock.Validate(player, context);
            Assert.IsTrue(targetLock.Active);

            enemy.Position = new Vector2(0f, TargetLock.DropRange + 1f);
            targetLock.Validate(player, context);
            Assert.IsFalse(targetLock.Active);
        }

        [Test]
        public void ManualCycleRespectsTheTargetingCone()
        {
            MatchContext context = Context(out CarState player);
            Enemy(context, new Vector2(0f, -12f));
            CarState front = Enemy(context, new Vector2(1f, 25f));
            TargetLock targetLock = new TargetLock();

            targetLock.Cycle(player, context);

            Assert.AreEqual(front.Id, targetLock.TargetId);
        }

        [Test]
        public void ManualCycleWithOnlyTargetsBehindSelectsNothing()
        {
            MatchContext context = Context(out CarState player);
            Enemy(context, new Vector2(0f, -12f));
            TargetLock targetLock = new TargetLock();

            targetLock.Cycle(player, context);

            Assert.IsFalse(targetLock.Active);
        }

        [Test]
        public void ManualCycleSkipsFrozenTargets()
        {
            MatchContext context = Context(out CarState player);
            CarState frozen = Enemy(context, new Vector2(0f, 8f));
            frozen.Phase = CarPhase.Frozen;
            CarState live = Enemy(context, new Vector2(1f, 20f));
            TargetLock targetLock = new TargetLock();

            targetLock.Cycle(player, context);

            Assert.AreEqual(live.Id, targetLock.TargetId);
        }

        [Test]
        public void ManualCycleSkipsFriendlyTargets()
        {
            MatchContext context = Context(out CarState player);
            TestData.Car(context, CarTeam.Player, new Vector2(0f, 6f), 100f);
            CarState enemy = Enemy(context, new Vector2(1f, 20f));
            TargetLock targetLock = new TargetLock();

            targetLock.Cycle(player, context);

            Assert.AreEqual(enemy.Id, targetLock.TargetId);
        }

        [Test]
        public void ManualCycleWalksTheValidTargetsInDistanceOrderThenOff()
        {
            MatchContext context = Context(out CarState player);
            CarState near = Enemy(context, new Vector2(0f, 10f));
            CarState far = Enemy(context, new Vector2(3f, 25f));
            TargetLock targetLock = new TargetLock();

            targetLock.Cycle(player, context);
            Assert.AreEqual(near.Id, targetLock.TargetId);
            targetLock.Cycle(player, context);
            Assert.AreEqual(far.Id, targetLock.TargetId);
            targetLock.Cycle(player, context);
            Assert.IsFalse(targetLock.Active);
        }

        [Test]
        public void ClearResetsTheInternalTimers()
        {
            MatchContext context = Context(out CarState player);
            CarState near = Enemy(context, new Vector2(0f, 10f));
            CarState far = Enemy(context, new Vector2(8f, 25f));
            TargetLock targetLock = new TargetLock();
            targetLock.Cycle(player, context);
            targetLock.Clear();
            targetLock.AutoAcquire(player, context);
            Assert.AreEqual(near.Id, targetLock.TargetId);

            near.Position = new Vector2(0f, 38f);
            far.Position = new Vector2(0f, 6f);
            targetLock.Refine(player, context, 0.85f);

            Assert.AreEqual(far.Id, targetLock.TargetId, "a stale manual hold would have blocked the switch");
        }

        [Test]
        public void InvalidTargetIsReleased()
        {
            MatchContext context = Context(out CarState player);
            CarState enemy = Enemy(context, new Vector2(0f, 12f));
            TargetLock targetLock = new TargetLock();
            targetLock.AutoAcquire(player, context);

            enemy.Phase = CarPhase.Frozen;
            targetLock.Validate(player, context);
            Assert.IsFalse(targetLock.Active);

            enemy.Phase = CarPhase.Normal;
            targetLock.AutoAcquire(player, context);
            enemy.IsAlive = false;
            targetLock.Validate(player, context);
            Assert.IsFalse(targetLock.Active);

            enemy.IsAlive = true;
            targetLock.AutoAcquire(player, context);
            player.IsAlive = false;
            targetLock.Validate(player, context);
            Assert.IsFalse(targetLock.Active);
        }

        [Test]
        public void ValidTargetStaysStableDuringTheMinimumHold()
        {
            MatchContext context = Context(out CarState player);
            CarState first = Enemy(context, new Vector2(0f, 25f));
            TargetLock targetLock = new TargetLock();
            targetLock.AutoAcquire(player, context);
            Enemy(context, new Vector2(0f, 5f));

            Run(targetLock, player, context, 0.5f);

            Assert.AreEqual(first.Id, targetLock.TargetId);
        }

        [Test]
        public void ManualPickIsHeldAgainstBetterTargetsForThreeSeconds()
        {
            MatchContext context = Context(out CarState player);
            CarState picked = Enemy(context, new Vector2(0f, 30f));
            TargetLock targetLock = new TargetLock();
            targetLock.Cycle(player, context);
            Enemy(context, new Vector2(0f, 5f));

            Run(targetLock, player, context, 2.5f);
            Assert.AreEqual(picked.Id, targetLock.TargetId);

            Run(targetLock, player, context, 1f);
            Assert.AreNotEqual(picked.Id, targetLock.TargetId);
        }

        [Test]
        public void TargetCanBeReacquiredAfterClearing()
        {
            MatchContext context = Context(out CarState player);
            CarState enemy = Enemy(context, new Vector2(0f, 14f));
            TargetLock targetLock = new TargetLock();
            targetLock.AutoAcquire(player, context);
            targetLock.Clear();
            Assert.IsFalse(targetLock.Active);

            targetLock.AutoAcquire(player, context);

            Assert.AreEqual(enemy.Id, targetLock.TargetId);
        }

        [Test]
        public void NullPlayerOrContextNeverThrows()
        {
            MatchContext context = Context(out CarState player);
            Enemy(context, new Vector2(0f, 14f));
            TargetLock targetLock = new TargetLock();

            Assert.DoesNotThrow(() =>
            {
                targetLock.AutoAcquire(null, context);
                targetLock.Cycle(null, context);
                targetLock.Refine(null, context, Step);
                targetLock.Validate(null, context);
            });
        }

        [Test]
        public void DeadPlayerCannotCycleTargets()
        {
            MatchContext context = Context(out CarState player);
            Enemy(context, new Vector2(0f, 12f));
            TargetLock targetLock = new TargetLock();
            targetLock.Cycle(player, context);
            Assert.IsTrue(targetLock.Active);

            player.IsAlive = false;
            targetLock.Cycle(player, context);

            Assert.IsFalse(targetLock.Active);
            targetLock.Cycle(player, context);
            Assert.IsFalse(targetLock.Active);
        }

        [Test]
        public void TryGetAngleHandlesNullContextAndNullPlayer()
        {
            MatchContext context = Context(out CarState player);
            Enemy(context, new Vector2(0f, 12f));
            TargetLock targetLock = new TargetLock();
            targetLock.AutoAcquire(player, context);

            Assert.IsFalse(targetLock.TryGetAngle(player, null, out float angleWithoutContext));
            Assert.AreEqual(0f, angleWithoutContext);
            Assert.IsFalse(targetLock.TryGetAngle(null, context, out float angleWithoutPlayer));
            Assert.AreEqual(0f, angleWithoutPlayer);
        }

        [Test]
        public void TryGetAngleHandlesInvalidTargets()
        {
            MatchContext context = Context(out CarState player);
            TargetLock targetLock = new TargetLock();
            Assert.IsFalse(targetLock.TryGetAngle(player, context, out float noTarget));

            CarState enemy = Enemy(context, new Vector2(10f, 10f));
            targetLock.AutoAcquire(player, context);
            Assert.IsTrue(targetLock.TryGetAngle(player, context, out float valid));
            Assert.AreEqual(45f, valid, 0.5f);

            enemy.Phase = CarPhase.Frozen;
            Assert.IsFalse(targetLock.TryGetAngle(player, context, out float frozen));
            enemy.Phase = CarPhase.Normal;
            enemy.IsAlive = false;
            Assert.IsFalse(targetLock.TryGetAngle(player, context, out float dead));
            enemy.IsAlive = true;
            context.Cars.Remove(enemy);
            Assert.IsFalse(targetLock.TryGetAngle(player, context, out float missing));
            Assert.AreEqual(0f, missing);
        }

        [Test]
        public void RefineReleasesInvalidTargetsEvenDuringHolds()
        {
            MatchContext context = Context(out CarState player);
            CarState enemy = Enemy(context, new Vector2(0f, 14f));
            TargetLock targetLock = new TargetLock();
            targetLock.Cycle(player, context);
            Assert.IsTrue(targetLock.Active);

            enemy.Phase = CarPhase.Frozen;
            targetLock.Refine(player, context, Step);
            Assert.IsFalse(targetLock.Active);

            enemy.Phase = CarPhase.Normal;
            targetLock.AutoAcquire(player, context);
            enemy.Position = new Vector2(0f, TargetLock.DropRange + 5f);
            targetLock.Refine(player, context, Step);
            Assert.IsFalse(targetLock.Active);

            enemy.Position = new Vector2(0f, 14f);
            targetLock.AutoAcquire(player, context);
            context.Cars.Remove(enemy);
            targetLock.Refine(player, context, Step);
            Assert.IsFalse(targetLock.Active);
        }

        [Test]
        public void RefineReleasesTheTargetWhenThePlayerIsDeadOrContextIsMissing()
        {
            MatchContext context = Context(out CarState player);
            Enemy(context, new Vector2(0f, 14f));
            TargetLock targetLock = new TargetLock();
            targetLock.AutoAcquire(player, context);

            targetLock.Refine(player, null, Step);
            Assert.IsFalse(targetLock.Active);

            targetLock.AutoAcquire(player, context);
            player.IsAlive = false;
            targetLock.Refine(player, context, Step);
            Assert.IsFalse(targetLock.Active);
        }

        [Test]
        public void NegativeOrInvalidDeltaTimeDoesNotCorruptTheTimers()
        {
            MatchContext context = Context(out CarState player);
            CarState first = Enemy(context, new Vector2(0f, 25f));
            TargetLock targetLock = new TargetLock();
            targetLock.AutoAcquire(player, context);
            Enemy(context, new Vector2(0f, 5f));

            targetLock.Refine(player, context, -100f);
            targetLock.Refine(player, context, float.NaN);
            targetLock.Refine(player, context, float.PositiveInfinity);
            targetLock.Refine(player, context, float.NegativeInfinity);
            targetLock.Refine(player, context, 0.5f);
            Assert.AreEqual(first.Id, targetLock.TargetId, "minimum hold must still be 0.8 s");

            targetLock.Refine(player, context, 0.4f);
            Assert.AreNotEqual(first.Id, targetLock.TargetId, "hold expired, better target wins");
        }

        [Test]
        public void NegativeDeltaTimeDoesNotShortenOrExtendTheManualHold()
        {
            MatchContext context = Context(out CarState player);
            CarState picked = Enemy(context, new Vector2(0f, 30f));
            TargetLock targetLock = new TargetLock();
            targetLock.Cycle(player, context);
            Enemy(context, new Vector2(0f, 5f));

            targetLock.Refine(player, context, -50f);
            targetLock.Refine(player, context, 2.5f);
            Assert.AreEqual(picked.Id, targetLock.TargetId);

            targetLock.Refine(player, context, 0.6f);
            Assert.AreNotEqual(picked.Id, targetLock.TargetId);
        }

        [Test]
        public void TryGetAngleStopsAtTheDropRangeButKeepsAimingBeyondAcquisitionRange()
        {
            MatchContext context = Context(out CarState player);
            CarState enemy = Enemy(context, new Vector2(0f, 30f));
            TargetLock targetLock = new TargetLock();
            targetLock.AutoAcquire(player, context);

            enemy.Position = new Vector2(0f, TargetLock.Range + 8f);
            Assert.IsTrue(targetLock.TryGetAngle(player, context, out float stillLocked));

            enemy.Position = new Vector2(0f, TargetLock.DropRange + 1f);
            Assert.IsFalse(targetLock.TryGetAngle(player, context, out float outOfRange));
            Assert.AreEqual(0f, outOfRange);
            Assert.IsTrue(targetLock.Active, "TryGetAngle must not mutate the lock; Validate releases it");
        }
    }
}
