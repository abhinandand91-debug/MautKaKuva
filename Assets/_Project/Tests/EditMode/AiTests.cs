using System.Collections.Generic;
using MautKaKuva.Ai;
using MautKaKuva.Simulation;
using NUnit.Framework;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class AiTests
    {
        private const float Step = 0.02f;

        private sealed class Harness
        {
            public readonly MatchContext Context = TestData.Context();
            public readonly List<EnemyAiInputSource> Brains = new List<EnemyAiInputSource>();
            public readonly List<CarState> Enemies = new List<CarState>();
            public CarState Player;
            private readonly InputSystem input = new InputSystem();
            private readonly ISimulationSystem[] systems;

            public Harness()
            {
                systems = new ISimulationSystem[]
                {
                    input,
                    new CarTimerSystem(),
                    new MovementSystem(),
                    new CollisionSystem(),
                    new TowSystem(),
                    new PadSystem(),
                    new FreezeSystem()
                };
            }

            public void AddPlayer(Vector2 position)
            {
                Player = TestData.Car(Context, CarTeam.Player, position, 100f);
                Context.PlayerCarId = Player.Id;
            }

            public EnemyAiInputSource AddEnemy(Vector2 position, int seed, AiTuning tuning, AiCoordinator coordinator)
            {
                CarState enemy = TestData.Car(Context, CarTeam.Enemy, position, 100f);
                EnemyAiInputSource brain = new EnemyAiInputSource(new System.Random(seed), tuning, coordinator);
                input.Register(enemy.Id, brain);
                Brains.Add(brain);
                Enemies.Add(enemy);
                return brain;
            }

            public void Tick()
            {
                for (int i = 0; i < systems.Length; i++)
                {
                    systems[i].Tick(Context, Step);
                }
            }
        }

        [Test]
        public void CoordinatorCapsAttackersPerTarget()
        {
            AiCoordinator coordinator = new AiCoordinator(2);

            Assert.IsTrue(coordinator.TryAcquire(1, 9));
            Assert.IsTrue(coordinator.TryAcquire(2, 9));
            Assert.IsFalse(coordinator.TryAcquire(3, 9));
        }

        [Test]
        public void CoordinatorFreesSlotOnRelease()
        {
            AiCoordinator coordinator = new AiCoordinator(1);
            coordinator.TryAcquire(1, 9);

            coordinator.Release(1);

            Assert.IsTrue(coordinator.TryAcquire(2, 9));
        }

        [Test]
        public void CoordinatorAllowsDifferentTargets()
        {
            AiCoordinator coordinator = new AiCoordinator(1);

            Assert.IsTrue(coordinator.TryAcquire(1, 9));
            Assert.IsTrue(coordinator.TryAcquire(2, 8));
        }

        [Test]
        public void StuckDetectorFlagsNoProgress()
        {
            StuckDetector detector = new StuckDetector();
            bool stuck = false;

            for (int i = 0; i < 100; i++)
            {
                stuck |= detector.Step(Vector2.zero, Step, true);
            }

            Assert.IsTrue(stuck);
        }

        [Test]
        public void StuckDetectorIgnoresMovingCar()
        {
            StuckDetector detector = new StuckDetector();
            bool stuck = false;

            for (int i = 0; i < 200; i++)
            {
                stuck |= detector.Step(new Vector2(i * 0.2f, 0f), Step, true);
            }

            Assert.IsFalse(stuck);
        }

        [Test]
        public void TuningBlendsBetweenEasyAndHard()
        {
            AiTuning easy = AiTuning.FromDifficulty(0f);
            AiTuning hard = AiTuning.FromDifficulty(1f);
            AiTuning middle = AiTuning.FromDifficulty(0.5f);

            Assert.Greater(easy.ReactionSeconds, hard.ReactionSeconds);
            Assert.Greater(hard.Aggression, easy.Aggression);
            Assert.AreEqual((easy.SteerRate + hard.SteerRate) * 0.5f, middle.SteerRate, 0.001f);
        }

        [Test]
        public void EnemyClosesInOnPlayer()
        {
            Harness harness = new Harness();
            harness.AddPlayer(new Vector2(0f, -15f));
            harness.AddEnemy(new Vector2(0f, 15f), 1, AiTuning.FromDifficulty(0.8f), new AiCoordinator(2));
            float closest = float.MaxValue;

            for (int i = 0; i < 50 * 12; i++)
            {
                harness.Tick();
                closest = Mathf.Min(closest, (harness.Enemies[0].Position - harness.Player.Position).magnitude);
            }

            Assert.Less(closest, 6f);
        }

        [Test]
        public void EnemyRestsBetweenAttacks()
        {
            Harness harness = new Harness();
            harness.AddPlayer(new Vector2(0f, -10f));
            EnemyAiInputSource brain = harness.AddEnemy(new Vector2(0f, 10f), 2, AiTuning.FromDifficulty(1f), new AiCoordinator(2));
            int attackTicks = 0;
            bool rested = false;
            int total = 50 * 40;

            for (int i = 0; i < total; i++)
            {
                harness.Tick();
                attackTicks += brain.CurrentState == AiStateId.Attack ? 1 : 0;
                rested |= brain.CurrentState == AiStateId.Disengage;
            }

            Assert.IsTrue(rested);
            Assert.Less(attackTicks / (float)total, 0.7f);
        }

        [Test]
        public void NoMoreThanTwoEnemiesAttackTogether()
        {
            Harness harness = new Harness();
            harness.AddPlayer(Vector2.zero);
            AiCoordinator coordinator = new AiCoordinator(2);

            for (int i = 0; i < 5; i++)
            {
                harness.AddEnemy(ArenaLayout.OnRing(72f * i, 14f), 10 + i, AiTuning.FromDifficulty(1f), coordinator);
            }

            int worst = 0;

            for (int i = 0; i < 50 * 20; i++)
            {
                harness.Tick();
                worst = Mathf.Max(worst, CountAttackers(harness));
            }

            Assert.LessOrEqual(worst, 2);
        }

        [Test]
        public void EnemyTowsFrozenPlayerToPad()
        {
            Harness harness = new Harness();
            harness.AddPlayer(new Vector2(10f, 0f));
            AiTuning tuning = AiTuning.FromDifficulty(1f);
            tuning.TowWillingness = 1f;
            harness.AddEnemy(new Vector2(0f, 0f), 3, tuning, new AiCoordinator(2));
            harness.Context.Pads.Add(new PadState(harness.Context.NextId(), new Vector2(-14f, 0f), 2.5f, null));
            harness.Context.Freezer.Freeze(harness.Player, 20f, false);

            for (int i = 0; i < 50 * 20 && harness.Player.IsAlive; i++)
            {
                harness.Tick();
            }

            Assert.IsFalse(harness.Player.IsAlive);
        }

        [Test]
        public void SameSeedGivesSameResult()
        {
            Vector2 first = RunOnce(5);
            Vector2 second = RunOnce(5);

            Assert.AreEqual(first, second);
        }

        [Test]
        public void PositionsStayFinite()
        {
            Harness harness = new Harness();
            harness.AddPlayer(Vector2.zero);

            for (int i = 0; i < 4; i++)
            {
                harness.AddEnemy(ArenaLayout.OnRing(90f * i, 20f), i, AiTuning.FromDifficulty(0.5f), new AiCoordinator(2));
            }

            for (int i = 0; i < 50 * 15; i++)
            {
                harness.Tick();
            }

            foreach (CarState enemy in harness.Enemies)
            {
                Assert.IsFalse(float.IsNaN(enemy.Position.x) || float.IsNaN(enemy.Position.y));
                Assert.LessOrEqual(enemy.Position.magnitude, 30f);
            }
        }

        private static Vector2 RunOnce(int seed)
        {
            Harness harness = new Harness();
            harness.AddPlayer(new Vector2(0f, -12f));
            harness.AddEnemy(new Vector2(5f, 12f), seed, AiTuning.FromDifficulty(0.6f), new AiCoordinator(2));

            for (int i = 0; i < 50 * 8; i++)
            {
                harness.Tick();
            }

            return harness.Enemies[0].Position;
        }

        private static int CountAttackers(Harness harness)
        {
            Dictionary<int, int> perTarget = new Dictionary<int, int>();
            int worst = 0;

            foreach (EnemyAiInputSource brain in harness.Brains)
            {
                if (brain.CurrentState != AiStateId.Attack)
                {
                    continue;
                }

                perTarget.TryGetValue(brain.TargetId, out int count);
                perTarget[brain.TargetId] = count + 1;
                worst = Mathf.Max(worst, count + 1);
            }

            return worst;
        }
    }
}
