using MautKaKuva.Data;
using MautKaKuva.Simulation;
using NUnit.Framework;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class TeamBattleTests
    {
        private const float Step = 0.02f;

        private ISimulationSystem[] systems;

        private MatchContext Setup(out CarState blue, out CarState red)
        {
            MatchContext context = TestData.Context();
            TeamBattleData data = ScriptableObject.CreateInstance<TeamBattleData>();
            context.TeamBattle = new TeamBattleState(data);
            context.TeamBattle.Phase = TeamBattlePhase.Playing;
            new TeamBattleScoring(context);
            blue = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            red = TestData.Car(context, CarTeam.Enemy, new Vector2(40f, 0f), 100f);
            context.PlayerCarId = blue.Id;
            systems = new ISimulationSystem[]
            {
                new CaptureSystem(),
                new PadSystem(),
                new TeamBattleFreezeSystem(),
                new TeamBattleRulesSystem(),
                new CleanupSystem()
            };
            return context;
        }

        private void Run(MatchContext context, float seconds)
        {
            int steps = Mathf.CeilToInt(seconds / Step);

            for (int i = 0; i < steps; i++)
            {
                for (int s = 0; s < systems.Length; s++)
                {
                    systems[s].Tick(context, Step);
                }
            }
        }

        private static void FreezeNow(MatchContext context, CarState car, int attackerId)
        {
            car.LastAttackerId = attackerId;
            car.Health = 10f;
        }

        [Test]
        public void LowHealthFreezesCarAndScoresAttackerTeam()
        {
            MatchContext context = Setup(out CarState blue, out CarState red);
            FreezeNow(context, red, blue.Id);

            Run(context, Step * 2f);

            Assert.AreEqual(CarPhase.Frozen, red.Phase);
            Assert.AreEqual(context.TeamBattle.Data.FreezeSeconds, red.FreezeLength, 0.01f);
            Assert.AreEqual(context.TeamBattle.Data.FreezeScore, context.TeamBattle.BlueScore);
        }

        [Test]
        public void FrozenCarCannotBeDamaged()
        {
            MatchContext context = Setup(out CarState blue, out CarState red);
            FreezeNow(context, red, blue.Id);
            Run(context, Step * 2f);
            float health = red.Health;

            context.Damage.Apply(red, 50f, blue.Id);

            Assert.AreEqual(health, red.Health, 0.001f);
        }

        [Test]
        public void HostileCarInsideCircleAttachesAutomatically()
        {
            MatchContext context = Setup(out CarState blue, out CarState red);
            red.Position = new Vector2(5f, 0f);
            FreezeNow(context, red, blue.Id);

            Run(context, Step * 4f);

            Assert.AreEqual(red.Id, blue.TowingId);
            Assert.AreEqual(blue.Id, red.TowedById);
            Assert.AreEqual(context.TeamBattle.Data.TowSpeedFactor, blue.SpeedScale, 0.001f);
        }

        [Test]
        public void HostileCarOutsideCircleDoesNotAttach()
        {
            MatchContext context = Setup(out CarState blue, out CarState red);
            red.Position = new Vector2(12f, 0f);
            FreezeNow(context, red, blue.Id);

            Run(context, Step * 4f);

            Assert.IsFalse(blue.IsTowing);
        }

        [Test]
        public void TeammateNeverAttachesToFrozenAlly()
        {
            MatchContext context = Setup(out CarState blue, out CarState red);
            CarState ally = TestData.Car(context, CarTeam.Player, new Vector2(3f, 0f), 100f);
            FreezeNow(context, ally, red.Id);

            Run(context, Step * 4f);

            Assert.IsFalse(blue.IsTowing);
        }

        [Test]
        public void TowedCarDeliveredToZoneIsDestroyedAndScored()
        {
            MatchContext context = Setup(out CarState blue, out CarState red);
            context.Pads.Add(new PadState(context.NextId(), new Vector2(0f, 0f), 6f, null));
            TestData.Car(context, CarTeam.Enemy, new Vector2(60f, 0f), 100f);
            red.Position = new Vector2(2f, 0f);
            FreezeNow(context, red, blue.Id);

            Run(context, 2f);

            Assert.IsFalse(red.IsAlive);
            Assert.AreEqual(1, context.TeamBattle.BlueEliminations);
            Assert.AreEqual(context.TeamBattle.Data.FreezeScore + context.TeamBattle.Data.DestroyScore, context.TeamBattle.BlueScore);
        }

        [Test]
        public void FrozenCarInZoneWithoutTowIsNotDestroyed()
        {
            MatchContext context = Setup(out CarState blue, out CarState red);
            blue.Position = new Vector2(-60f, 0f);
            context.Pads.Add(new PadState(context.NextId(), red.Position, 6f, null));
            FreezeNow(context, red, blue.Id);

            Run(context, 3f);

            Assert.IsTrue(red.IsAlive);
        }

        [Test]
        public void CountdownEndRecoversWithHealthAndProtection()
        {
            MatchContext context = Setup(out CarState blue, out CarState red);
            blue.Position = new Vector2(-60f, 0f);
            FreezeNow(context, red, blue.Id);

            Run(context, context.TeamBattle.Data.FreezeSeconds + 0.5f);

            Assert.AreEqual(CarPhase.Normal, red.Phase);
            Assert.AreEqual(context.TeamBattle.Data.RecoveryHealth, red.Health, 0.01f);
            Assert.IsTrue(red.Invulnerable.IsRunning);
        }

        [Test]
        public void CountdownEndReleasesTether()
        {
            MatchContext context = Setup(out CarState blue, out CarState red);
            red.Position = new Vector2(4f, 0f);
            FreezeNow(context, red, blue.Id);
            Run(context, Step * 4f);
            Assert.IsTrue(blue.IsTowing);

            Run(context, context.TeamBattle.Data.FreezeSeconds + 0.5f);

            Assert.IsFalse(blue.IsTowing);
            Assert.AreEqual(1f, blue.SpeedScale, 0.001f);
        }

        [Test]
        public void StressBreaksTetherAndRewardsTeammateBreaker()
        {
            MatchContext context = Setup(out CarState blue, out CarState red);
            CarState redTwo = TestData.Car(context, CarTeam.Enemy, new Vector2(30f, 5f), 100f);
            CarState blueAlly = TestData.Car(context, CarTeam.Player, new Vector2(-30f, 0f), 100f);
            red.Position = new Vector2(1f, 0f);
            blue.Position = new Vector2(-4f, 0f);
            FreezeNow(context, blue, red.Id);
            Run(context, Step * 3f);
            Assert.IsTrue(red.IsTowing);
            int scoreBefore = context.TeamBattle.BlueScore;

            red.TetherStress = context.TeamBattle.Data.TetherMaxStress + 1f;
            red.LastAttackerId = blueAlly.Id;
            Run(context, Step * 2f);

            Assert.IsFalse(red.IsTowing);
            Assert.AreEqual(CarPhase.Frozen, blue.Phase);
            int reward = context.TeamBattle.Data.BreakTetherScore + context.TeamBattle.Data.SaveTeammateScore;
            Assert.AreEqual(scoreBefore + reward, context.TeamBattle.BlueScore);
            Assert.IsNotNull(redTwo);
        }

        [Test]
        public void TowerDamageBuildsStress()
        {
            MatchContext context = Setup(out CarState blue, out CarState red);
            red.Position = new Vector2(4f, 0f);
            FreezeNow(context, red, blue.Id);
            Run(context, Step * 4f);
            Assert.IsTrue(blue.IsTowing);

            blue.Health -= 20f;
            Run(context, Step * 2f);

            Assert.Greater(blue.TetherStress, 10f);
        }

        [Test]
        public void EliminatingWholeSquadEndsMatchAsWin()
        {
            MatchContext context = Setup(out CarState blue, out CarState red);

            red.IsAlive = false;
            Run(context, Step * 2f);

            Assert.AreEqual(MatchResult.Won, context.Result);
            Assert.IsTrue(context.TeamBattle.HasWinner);
        }

        [Test]
        public void ClockEndStartsOvertimeThenScoreDecides()
        {
            MatchContext context = Setup(out CarState blue, out CarState red);
            context.TeamBattle.ClockRemaining = 0.05f;
            context.TeamBattle.BlueScore = 300;
            context.TeamBattle.RedScore = 100;

            Run(context, 0.2f);
            Assert.AreEqual(TeamBattlePhase.Overtime, context.TeamBattle.Phase);

            Run(context, context.TeamBattle.Data.OvertimeSeconds + 0.5f);

            Assert.AreEqual(MatchResult.Won, context.Result);
        }

        [Test]
        public void EqualScoreFallsBackToSurvivorsThenDraws()
        {
            MatchContext context = Setup(out CarState blue, out CarState red);
            CarState blueTwo = TestData.Car(context, CarTeam.Player, new Vector2(-30f, 0f), 100f);
            context.TeamBattle.ClockRemaining = 0.01f;

            Run(context, 0.1f);
            Run(context, context.TeamBattle.Data.OvertimeSeconds + 0.5f);

            Assert.AreEqual(MatchResult.Won, context.Result);
            Assert.IsNotNull(blueTwo);
        }

        [Test]
        public void PhasesRunPrepThenCountdownThenPlaying()
        {
            MatchContext context = Setup(out CarState blue, out CarState red);
            context.TeamBattle.Phase = TeamBattlePhase.Prep;
            context.TeamBattle.PhaseTimer.Start(context.TeamBattle.Data.PrepSeconds);

            Run(context, context.TeamBattle.Data.PrepSeconds + 0.1f);
            Assert.AreEqual(TeamBattlePhase.Countdown, context.TeamBattle.Phase);

            Run(context, context.TeamBattle.Data.CountdownSeconds + 0.1f);
            Assert.AreEqual(TeamBattlePhase.Playing, context.TeamBattle.Phase);
        }

        [Test]
        public void SameTeamIsNeverHostileEvenForEnemyTeam()
        {
            MatchContext context = Setup(out CarState blue, out CarState red);
            context.Level.GetType();

            Assert.IsFalse(context.AreHostile(CarTeam.Enemy, CarTeam.Enemy));
            Assert.IsFalse(context.AreHostile(CarTeam.Player, CarTeam.Player));
            Assert.IsTrue(context.AreHostile(CarTeam.Player, CarTeam.Enemy));
        }

        [Test]
        public void GateBlocksInputOutsidePlayablePhases()
        {
            MatchContext context = Setup(out CarState blue, out CarState red);
            context.TeamBattle.Phase = TeamBattlePhase.Countdown;
            blue.Input = new CarInput { Throttle = 1f, Slot0 = true };

            new TeamBattleGateSystem().Tick(context, Step);

            Assert.AreEqual(0f, blue.Input.Throttle);
            Assert.IsFalse(blue.Input.Slot0);
        }
    }
}
