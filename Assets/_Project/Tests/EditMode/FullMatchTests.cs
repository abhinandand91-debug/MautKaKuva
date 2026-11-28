using MautKaKuva.Ai;
using MautKaKuva.Data;
using MautKaKuva.Flow;
using MautKaKuva.Simulation;
using NUnit.Framework;
using UnityEditor;

namespace MautKaKuva.Tests
{
    public sealed class FullMatchTests
    {
        private const string DatabasePath = "Assets/_Project/Data/GameDatabase.asset";
        private const float Step = 0.02f;
        private const int MaxTicks = 50 * 240;

        private static MatchSimulation BuildMatch(GameDatabase database, int levelNumber)
        {
            Loadout loadout = new Loadout(database.Config.LoadoutSlots);
            loadout.Toggle(database.Weapons.Weapons[0], database.Config.PlayerMaxHealth);
            loadout.Toggle(database.Weapons.Weapons[1], database.Config.PlayerMaxHealth);
            ICarInputSource botPlayer = new EnemyAiInputSource(new System.Random(3), 0.8f);
            return new MatchBuilder(database).Build(database.Levels.GetLevel(levelNumber), loadout, botPlayer, 11);
        }

        [Test]
        public void DatabaseHoldsAllThirtyLevels()
        {
            GameDatabase database = AssetDatabase.LoadAssetAtPath<GameDatabase>(DatabasePath);
            Assert.AreEqual(30, database.Levels.Count);
            Assert.Greater(database.Weapons.Weapons.Count, 10);
        }

        [Test]
        public void EveryLevelRunsWithoutErrors()
        {
            GameDatabase database = AssetDatabase.LoadAssetAtPath<GameDatabase>(DatabasePath);

            for (int level = 1; level <= database.Levels.Count; level++)
            {
                RunMatch(BuildMatch(database, level));
            }
        }

        [Test]
        public void BotPlayerCanFinishLevelOne()
        {
            GameDatabase database = AssetDatabase.LoadAssetAtPath<GameDatabase>(DatabasePath);
            MatchSimulation match = BuildMatch(database, 1);
            RunMatch(match);
            Assert.AreNotEqual(MatchResult.Running, match.Context.Result);
        }

        private void RunMatch(MatchSimulation match)
        {
            for (int tick = 0; tick < MaxTicks && match.Context.Result == MatchResult.Running; tick++)
            {
                match.Tick(Step);
            }
        }
    }
}
