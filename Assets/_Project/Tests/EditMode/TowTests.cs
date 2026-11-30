using MautKaKuva.Simulation;
using NUnit.Framework;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class TowTests
    {
        private const float Step = 0.02f;

        private static MatchContext Context(out CarState player, out CarState enemy, Vector2 enemyPosition)
        {
            MatchContext context = TestData.Context();
            player = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            context.PlayerCarId = player.Id;
            enemy = TestData.Car(context, CarTeam.Enemy, enemyPosition, 20f);
            new CarFreezer(context).Freeze(enemy, 6f, true);
            return context;
        }

        [Test]
        public void TouchingFrozenCarAttachesIt()
        {
            MatchContext context = Context(out CarState player, out CarState enemy, new Vector2(0f, 2.6f));

            new TowSystem().Tick(context, Step);

            Assert.AreEqual(enemy.Id, player.TowingId);
            Assert.AreEqual(player.Id, enemy.TowedById);
        }

        [Test]
        public void FarFrozenCarIsNotAttached()
        {
            MatchContext context = Context(out CarState player, out CarState enemy, new Vector2(0f, 8f));

            new TowSystem().Tick(context, Step);

            Assert.IsFalse(player.IsTowing);
            Assert.IsFalse(enemy.IsTowed);
        }

        [Test]
        public void TowerIsSlowedWhileTowing()
        {
            MatchContext context = Context(out CarState player, out CarState enemy, new Vector2(0f, 2.6f));

            new TowSystem().Tick(context, Step);

            Assert.AreEqual(context.Config.TowSpeedFactor, player.SpeedMultiplier(), 0.001f);
        }

        [Test]
        public void RopeDragsFrozenCarAlong()
        {
            MatchContext context = Context(out CarState player, out CarState enemy, new Vector2(0f, 2.6f));
            TowSystem system = new TowSystem();
            system.Tick(context, Step);

            player.Position = new Vector2(0f, -10f);

            for (int i = 0; i < 60; i++)
            {
                system.Tick(context, Step);
            }

            float distance = (enemy.Position - player.Position).magnitude;
            Assert.AreEqual(context.Config.RopeLength, distance, 0.05f);
        }

        [Test]
        public void TowedCarEscapingReleasesTheRope()
        {
            MatchContext context = Context(out CarState player, out CarState enemy, new Vector2(0f, 2.6f));
            TowSystem system = new TowSystem();
            system.Tick(context, Step);

            enemy.Phase = CarPhase.Normal;
            system.Tick(context, Step);

            Assert.IsFalse(player.IsTowing);
            Assert.IsFalse(enemy.IsTowed);
            Assert.AreEqual(1f, player.SpeedMultiplier(), 0.001f);
        }

        [Test]
        public void HardHitOnTowerDropsTheCar()
        {
            MatchContext context = Context(out CarState player, out CarState enemy, new Vector2(0f, 2.6f));
            TowSystem system = new TowSystem();
            system.Tick(context, Step);

            player.Health -= player.MaxHealth * 0.5f;
            system.Tick(context, Step);

            Assert.IsFalse(enemy.IsTowed);
            Assert.IsTrue(player.TowCooldown.IsRunning);
        }

        [Test]
        public void DeliveringToPadKillsAndRewardsTower()
        {
            MatchContext context = Context(out CarState player, out CarState enemy, new Vector2(0f, -2.6f));
            context.Pads.Add(new PadState(context.NextId(), new Vector2(0f, 12f), 2.5f, null));
            TowSystem tow = new TowSystem();
            PadSystem pads = new PadSystem();
            tow.Tick(context, Step);

            for (int i = 0; i < 120 && enemy.Phase == CarPhase.Frozen; i++)
            {
                player.Position += new Vector2(0f, 0.3f);
                tow.Tick(context, Step);
                pads.Tick(context, Step);
            }

            pads.Tick(context, context.Config.PadKillDelay + 0.1f);

            Assert.IsFalse(enemy.IsAlive);
            Assert.AreEqual(1, context.Score.Kills);
        }

        [Test]
        public void FrozenPlayerCanBeTowedByEnemy()
        {
            MatchContext context = TestData.Context();
            CarState enemy = TestData.Car(context, CarTeam.Enemy, Vector2.zero, 100f);
            CarState player = TestData.Car(context, CarTeam.Player, new Vector2(0f, 2.6f), 100f);
            context.PlayerCarId = player.Id;
            new CarFreezer(context).Freeze(player, 6f, false);

            new TowSystem().Tick(context, Step);

            Assert.AreEqual(player.Id, enemy.TowingId);
        }

        [Test]
        public void TowedCarRidesBehindTheTowerWithoutSlowingIt()
        {
            MatchContext context = TestData.Context();
            CarState player = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            CarState enemy = TestData.Car(context, CarTeam.Enemy, new Vector2(0f, 3f), 100f);
            enemy.Phase = CarPhase.Frozen;
            TowSystem system = new TowSystem();
            system.Tick(context, Step);
            player.Heading = 90f;
            player.Velocity = new Vector2(8f, 0f);

            for (int i = 0; i < 100; i++)
            {
                player.Position += player.Velocity * Step;
                system.Tick(context, Step);
            }

            Vector2 behind = player.Position - MautKaKuva.Utils.AngleUtil.Forward(player.Heading) * context.Config.RopeLength;
            Assert.Less((enemy.Position - behind).magnitude, 0.3f);
            Assert.AreEqual(1f, player.SpeedMultiplier(), 0.001f);
            Assert.AreEqual(10f, context.Config.FreezeDuration, 0.001f);
        }
    }
}
