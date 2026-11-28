using MautKaKuva.Simulation;
using NUnit.Framework;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class SimulationTests
    {
        private const float Step = 0.02f;

        [Test]
        public void EnemyBelowThresholdFreezes()
        {
            MatchContext context = TestData.Context();
            CarState enemy = TestData.Car(context, CarTeam.Enemy, Vector2.zero, 15f);
            new FreezeSystem().Tick(context, Step);
            Assert.AreEqual(CarPhase.Frozen, enemy.Phase);
        }

        [Test]
        public void EnemyAboveThresholdStaysNormal()
        {
            MatchContext context = TestData.Context();
            CarState enemy = TestData.Car(context, CarTeam.Enemy, Vector2.zero, 60f);
            new FreezeSystem().Tick(context, Step);
            Assert.AreEqual(CarPhase.Normal, enemy.Phase);
        }

        [Test]
        public void FrozenEnemyEscapesAfterDurationAndHeals()
        {
            MatchContext context = TestData.Context();
            CarState enemy = TestData.Car(context, CarTeam.Enemy, Vector2.zero, 15f);
            FreezeSystem system = new FreezeSystem();
            system.Tick(context, Step);
            system.Tick(context, context.Config.FreezeDuration + 0.1f);
            Assert.AreEqual(CarPhase.Normal, enemy.Phase);
            Assert.AreEqual(40f, enemy.Health, 0.01f);
        }

        [Test]
        public void FrozenEnemyOnPadIsDestroyedAndPlayerRewarded()
        {
            MatchContext context = TestData.Context();
            CarState player = TestData.Car(context, CarTeam.Player, new Vector2(20f, 20f), 100f);
            context.PlayerCarId = player.Id;
            CarState enemy = TestData.Car(context, CarTeam.Enemy, Vector2.zero, 10f);
            context.Pads.Add(new PadState(context.NextId(), Vector2.zero, 2.5f, null));
            player.Health = 50f;
            new FreezeSystem().Tick(context, Step);
            enemy.LastPusherId = player.Id;
            PadSystem pads = new PadSystem();
            pads.Tick(context, Step);
            pads.Tick(context, context.Config.PadKillDelay + 0.1f);
            Assert.IsFalse(enemy.IsAlive);
            Assert.AreEqual(1, context.Score.Kills);
            Assert.AreEqual(80f, player.Health, 0.01f);
        }

        [Test]
        public void EnemyCannotDieFromDamage()
        {
            MatchContext context = TestData.Context();
            CarState enemy = TestData.Car(context, CarTeam.Enemy, Vector2.zero, 10f);
            context.Damage.Apply(enemy, 500f, 99);
            Assert.AreEqual(1f, enemy.Health, 0.01f);
        }

        [Test]
        public void FrozenCarTakesNoDamage()
        {
            MatchContext context = TestData.Context();
            CarState enemy = TestData.Car(context, CarTeam.Enemy, Vector2.zero, 10f);
            enemy.Phase = CarPhase.Frozen;
            context.Damage.Apply(enemy, 5f, 99);
            Assert.AreEqual(10f, enemy.Health, 0.01f);
        }

        [Test]
        public void PlayerLosesLifeAndRespawnsAtZeroHealth()
        {
            MatchContext context = TestData.Context();
            CarState player = TestData.Car(context, CarTeam.Player, new Vector2(5f, 5f), 100f);
            context.PlayerCarId = player.Id;
            context.PlayerSpawn = Vector2.zero;
            player.Health = 0f;
            new PlayerLifeSystem().Tick(context, Step);
            Assert.AreEqual(2, context.PlayerLives);
            Assert.AreEqual(100f, player.Health, 0.01f);
            Assert.AreEqual(Vector2.zero, player.Position);
        }

        [Test]
        public void MatchEndsLostWhenNoLivesLeft()
        {
            MatchContext context = TestData.Context();
            TestData.Car(context, CarTeam.Enemy, Vector2.zero, 100f);
            context.PlayerLives = 0;
            new MatchRulesSystem().Tick(context, Step);
            Assert.AreEqual(MatchResult.Lost, context.Result);
        }

        [Test]
        public void MatchEndsWonWhenAllEnemiesGone()
        {
            MatchContext context = TestData.Context();
            context.PlayerLives = 3;
            new MatchRulesSystem().Tick(context, Step);
            Assert.AreEqual(MatchResult.Won, context.Result);
        }
    }
}
