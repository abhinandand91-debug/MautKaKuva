using MautKaKuva.Ai;
using MautKaKuva.Data;
using MautKaKuva.Flow;
using MautKaKuva.Simulation;
using NUnit.Framework;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class FootballTests
    {
        private const float Step = 0.02f;
        private const float Tolerance = 0.001f;

        private sealed class ScriptedInput : ICarInputSource
        {
            public CarInput Input;

            public CarInput Read(CarState car, MatchContext context, float deltaTime)
            {
                return Input;
            }
        }

        private static FootballData NewData()
        {
            return ScriptableObject.CreateInstance<FootballData>();
        }

        private static MatchSimulation NewMatch(ICarInputSource player, int teamSize = 2)
        {
            FootballMatchBuilder builder = new FootballMatchBuilder(TestData.Config(), NewData(), TestData.Tuning());
            FootballOptions options = new FootballOptions { TeamSize = teamSize };
            return builder.Build(options, player, 7);
        }

        private static void Run(MatchSimulation match, float seconds)
        {
            int ticks = Mathf.RoundToInt(seconds / Step);

            for (int i = 0; i < ticks; i++)
            {
                match.Tick(Step);
            }
        }

        private static void StartPlaying(MatchSimulation match)
        {
            Run(match, match.Context.Football.Data.CountdownSeconds + 0.1f);
        }

        private static BallState PlaceBall(MatchSimulation match, Vector2 position, Vector2 velocity)
        {
            BallState ball = match.Context.Football.Ball;
            ball.Position = position;
            ball.PreviousPosition = position;
            ball.Velocity = velocity;
            return ball;
        }

        [Test]
        public void BallSlowsDownByDrag()
        {
            BallState ball = new BallState(1.6f, 0.8f);
            ball.Velocity = new Vector2(10f, 0f);

            BallPhysics.Step(ball, NewData(), 30f, 1f);

            Assert.Less(ball.Velocity.x, 10f);
            Assert.Greater(ball.Velocity.x, 0f);
        }

        [Test]
        public void BallBouncesOffRoundWall()
        {
            BallState ball = new BallState(1.6f, 0.8f);
            ball.Position = new Vector2(28.3f, 0f);
            ball.Velocity = new Vector2(10f, 0f);

            BallPhysics.Step(ball, NewData(), 30f, Step);

            Assert.Less(ball.Velocity.x, 0f);
            Assert.LessOrEqual(ball.Position.magnitude, 28.4f + Tolerance);
        }

        [Test]
        public void BallPassesThroughGoalMouth()
        {
            BallState ball = new BallState(1.6f, 0.8f);
            ball.Position = new Vector2(0f, 28.3f);
            ball.Velocity = new Vector2(0f, 10f);

            BallPhysics.Step(ball, NewData(), 30f, Step);

            Assert.Greater(ball.Velocity.y, 9f);
            Assert.Greater(ball.Position.y, 28.4f);
        }

        [Test]
        public void ScoredGoalDetectsBothSides()
        {
            FootballData data = NewData();
            BallState north = new BallState(1.6f, 0.8f) { Position = new Vector2(0f, 30.2f) };
            BallState south = new BallState(1.6f, 0.8f) { Position = new Vector2(0f, -30.2f) };

            Assert.AreEqual(BallPhysics.NorthGoal, BallPhysics.ScoredGoal(north, data, 30f));
            Assert.AreEqual(BallPhysics.SouthGoal, BallPhysics.ScoredGoal(south, data, 30f));
        }

        [Test]
        public void NoGoalBeforeLineOrOutsideMouth()
        {
            FootballData data = NewData();
            BallState before = new BallState(1.6f, 0.8f) { Position = new Vector2(0f, 29f) };
            BallState wide = new BallState(1.6f, 0.8f) { Position = new Vector2(10f, 30.2f) };

            Assert.AreEqual(-1, BallPhysics.ScoredGoal(before, data, 30f));
            Assert.AreEqual(-1, BallPhysics.ScoredGoal(wide, data, 30f));
        }

        [Test]
        public void BackWallStopsBallInsideNet()
        {
            BallState ball = new BallState(1.6f, 0.8f);
            ball.Position = new Vector2(0f, 35.2f);
            ball.Velocity = new Vector2(0f, 20f);

            BallPhysics.Step(ball, NewData(), 30f, Step);

            Assert.LessOrEqual(ball.Position.y, 35.4f + Tolerance);
            Assert.LessOrEqual(ball.Velocity.y, 0f);
        }

        [Test]
        public void GoalSideWallKeepsBallInsideNet()
        {
            BallState ball = new BallState(1.6f, 0.8f);
            ball.Position = new Vector2(4.8f, 31f);
            ball.Velocity = new Vector2(8f, 0f);

            BallPhysics.Step(ball, NewData(), 30f, Step);

            Assert.LessOrEqual(Mathf.Abs(ball.Position.x), 6.5f - 1.6f + Tolerance);
        }

        [Test]
        public void CarKicksBallForward()
        {
            CarState car = TestData.Car(TestData.Context(), CarTeam.Player, Vector2.zero, 100f);
            car.Velocity = new Vector2(0f, 10f);
            BallState ball = new BallState(1.6f, 0.8f) { Position = new Vector2(0f, 2.5f) };

            bool hit = CarBallPhysics.Resolve(car, ball, NewData(), 1.3f, out float speed);

            Assert.IsTrue(hit);
            Assert.Greater(ball.Velocity.y, 10f);
            Assert.Greater(speed, 1f);
            Assert.Less(car.Velocity.y, 10f);
        }

        [Test]
        public void SeparatingBallGetsNoImpulse()
        {
            CarState car = TestData.Car(TestData.Context(), CarTeam.Player, Vector2.zero, 100f);
            BallState ball = new BallState(1.6f, 0.8f) { Position = new Vector2(0f, 2.5f), Velocity = new Vector2(0f, 5f) };

            bool hit = CarBallPhysics.Resolve(car, ball, NewData(), 1.3f, out float speed);

            Assert.IsFalse(hit);
            Assert.AreEqual(5f, ball.Velocity.y, Tolerance);
        }

        [Test]
        public void BoostedCarKicksHarder()
        {
            FootballData data = NewData();
            CarState plain = TestData.Car(TestData.Context(), CarTeam.Player, Vector2.zero, 100f);
            CarState boosted = TestData.Car(TestData.Context(), CarTeam.Player, Vector2.zero, 100f);
            plain.Velocity = boosted.Velocity = new Vector2(0f, 10f);
            boosted.BoostActive = true;
            BallState first = new BallState(1.6f, 0.8f) { Position = new Vector2(0f, 2.5f) };
            BallState second = new BallState(1.6f, 0.8f) { Position = new Vector2(0f, 2.5f) };

            CarBallPhysics.Resolve(plain, first, data, 1.3f, out float a);
            CarBallPhysics.Resolve(boosted, second, data, 1.3f, out float b);

            Assert.Greater(second.Velocity.y, first.Velocity.y);
        }

        [Test]
        public void CountdownLeadsToPlayingAndRaisesKickoff()
        {
            MatchSimulation match = NewMatch(new ScriptedInput());
            bool kickoff = false;
            match.Context.Events.KickoffStarted += () => kickoff = true;

            Run(match, 3.2f);

            Assert.AreEqual(FootballPhase.Playing, match.Context.Football.Phase);
            Assert.IsTrue(kickoff);
        }

        [Test]
        public void InputIsIgnoredDuringCountdown()
        {
            ScriptedInput input = new ScriptedInput { Input = new CarInput { Throttle = 1f } };
            MatchSimulation match = NewMatch(input);

            Run(match, 1f);

            Assert.AreEqual(0f, match.Context.Player.Speed, Tolerance);
        }

        [Test]
        public void GoalScoresPausesAndResetsToKickoff()
        {
            MatchSimulation match = NewMatch(new ScriptedInput());
            StartPlaying(match);
            PlaceBall(match, new Vector2(0f, 30.5f), Vector2.zero);

            match.Tick(Step);

            FootballState state = match.Context.Football;
            Assert.AreEqual(1, state.BlueScore);
            Assert.AreEqual(FootballPhase.GoalPause, state.Phase);

            Run(match, state.Data.GoalPauseSeconds + 0.3f);

            Assert.AreEqual(FootballPhase.Countdown, state.Phase);
            Assert.AreEqual(0f, state.Ball.Position.magnitude, Tolerance);
        }

        [Test]
        public void SouthGoalScoresForOrange()
        {
            MatchSimulation match = NewMatch(new ScriptedInput());
            StartPlaying(match);
            PlaceBall(match, new Vector2(0f, -30.5f), Vector2.zero);

            match.Tick(Step);

            Assert.AreEqual(1, match.Context.Football.OrangeScore);
        }

        [Test]
        public void ClockExpiryEndsMatchWithWinner()
        {
            MatchSimulation match = NewMatch(new ScriptedInput());
            StartPlaying(match);
            match.Context.Football.BlueScore = 1;
            match.Context.Football.ClockRemaining = 0.05f;

            Run(match, 0.2f);

            Assert.AreEqual(FootballPhase.Ended, match.Context.Football.Phase);
            Assert.AreEqual(MatchResult.Won, match.Context.Result);
        }

        [Test]
        public void TieGoesToOvertimeAndGoldenGoalWins()
        {
            MatchSimulation match = NewMatch(new ScriptedInput());
            StartPlaying(match);
            match.Context.Football.ClockRemaining = 0.05f;
            Run(match, 0.2f);
            Assert.IsTrue(match.Context.Football.Overtime);

            PlaceBall(match, new Vector2(0f, -30.5f), Vector2.zero);
            match.Tick(Step);
            Run(match, match.Context.Football.Data.GoalPauseSeconds + 0.2f);

            Assert.AreEqual(FootballPhase.Ended, match.Context.Football.Phase);
            Assert.AreEqual(MatchResult.Lost, match.Context.Result);
        }

        [Test]
        public void BoostDrainsAndStopsAtZero()
        {
            ScriptedInput input = new ScriptedInput { Input = new CarInput { Slot0 = true } };
            MatchSimulation match = NewMatch(input);
            StartPlaying(match);
            CarState car = match.Context.Player;
            car.Boost = 1f;

            Run(match, 0.5f);

            Assert.AreEqual(0f, car.Boost, Tolerance);
            Assert.IsFalse(car.BoostActive);
        }

        [Test]
        public void DashSpendsBoostAndStartsCooldown()
        {
            ScriptedInput input = new ScriptedInput();
            MatchSimulation match = NewMatch(input);
            StartPlaying(match);
            CarState car = match.Context.Player;
            car.Boost = 60f;
            input.Input = new CarInput { Slot1 = true };

            match.Tick(Step);

            Assert.AreEqual(35f, car.Boost, 0.5f);
            Assert.IsTrue(car.DashCooldown.IsRunning);
            Assert.Greater(car.Velocity.magnitude, 5f);
        }

        [Test]
        public void PadRefillsBoostThenRespawns()
        {
            MatchSimulation match = NewMatch(new ScriptedInput());
            StartPlaying(match);
            CarState car = match.Context.Player;
            BoostPadState pad = match.Context.Football.Pads[4];
            car.Boost = 10f;
            car.Position = pad.Position;

            new BoostSystem().Tick(match.Context, Step);

            Assert.AreEqual(40f, car.Boost, Tolerance);
            Assert.IsFalse(pad.IsAvailable);
            pad.Respawn.Tick(pad.RespawnSeconds + 0.1f);
            Assert.IsTrue(pad.IsAvailable);
        }

        [Test]
        public void BuilderCreatesTeamsAndPads()
        {
            MatchSimulation match = NewMatch(new ScriptedInput(), 2);
            int blue = 0;

            foreach (CarState car in match.Context.Cars)
            {
                blue += car.Team == CarTeam.Player ? 1 : 0;
            }

            Assert.AreEqual(4, match.Context.Cars.Count);
            Assert.AreEqual(2, blue);
            Assert.AreEqual(10, match.Context.Football.Pads.Count);
            Assert.IsNotNull(match.Context.Player);
        }

        [Test]
        public void KickoffPlacesTeamsOnOwnSides()
        {
            MatchSimulation match = NewMatch(new ScriptedInput(), 2);
            match.Tick(Step);

            foreach (CarState car in match.Context.Cars)
            {
                float side = car.Team == CarTeam.Player ? -1f : 1f;
                Assert.Greater(car.Position.y * side, 0f);
            }
        }

        [Test]
        public void RolesFollowDistanceToBall()
        {
            Assert.AreEqual(FootballRole.Striker, FootballRoles.RoleFor(0, 2));
            Assert.AreEqual(FootballRole.Defender, FootballRoles.RoleFor(1, 2));
            Assert.AreEqual(FootballRole.Support, FootballRoles.RoleFor(1, 3));
            Assert.AreEqual(FootballRole.Defender, FootballRoles.RoleFor(2, 3));
        }

        [Test]
        public void AiMatchKeepsBallInsideAndTouchesIt()
        {
            AiTuning tuning = AiTuning.FromDifficulty(0.8f);
            MatchSimulation match = NewMatch(new FootballAiInputSource(new System.Random(5), tuning));
            int touches = 0;
            match.Context.Events.BallHit += (car, speed) => touches++;

            Run(match, 90f);

            BallState ball = match.Context.Football.Ball;
            Assert.IsFalse(float.IsNaN(ball.Position.x) || float.IsNaN(ball.Position.y));
            Assert.LessOrEqual(ball.Position.magnitude, 37f);
            Assert.Greater(touches, 5);
            Debug.Log("Football AI 90s: touches " + touches + ", score " + match.Context.Football.BlueScore + "-" + match.Context.Football.OrangeScore);
        }
    }
}
