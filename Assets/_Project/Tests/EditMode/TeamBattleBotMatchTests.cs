using MautKaKuva.Ai;
using MautKaKuva.Data;
using MautKaKuva.Flow;
using MautKaKuva.Simulation;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class TeamBattleBotMatchTests
    {
        private const float Step = 0.02f;
        private const float MaxSeconds = 520f;

        private int freezes;
        private int tows;
        private int breaks;
        private int destroyed;
        private int recovered;
        private int blueFrozen;
        private float blueDealt;
        private float redDealt;
        private int blueTows;
        private int blueBroken;

        private MatchSimulation Build(int seed)
        {
            GameConfig config = AssetDatabase.LoadAssetAtPath<GameConfig>("Assets/_Project/Data/GameConfig.asset");
            CarTuningData tuning = AssetDatabase.LoadAssetAtPath<CarTuningData>("Assets/_Project/Data/PlayerCarTuning.asset");
            WeaponData gun = AssetDatabase.LoadAssetAtPath<WeaponData>("Assets/_Project/Data/Weapons/machine_gun_medium.asset");
            TeamBattleData data = ScriptableObject.CreateInstance<TeamBattleData>();
            SerializedObject so = new SerializedObject(data);
            so.FindProperty("weapon").objectReferenceValue = gun;
            so.ApplyModifiedPropertiesWithoutUndo();
            TeamBattleMatchBuilder builder = new TeamBattleMatchBuilder(config, data, tuning);
            ICarInputSource human = new EnemyAiInputSource(new System.Random(seed), AiTuning.FromDifficulty(0.6f), new AiCoordinator(2));
            return builder.Build(null, seed, 0.6f);
        }

        private void Watch(MatchContext context)
        {
            freezes = tows = breaks = destroyed = recovered = blueFrozen = blueTows = blueBroken = 0;
            blueDealt = redDealt = 0f;
            context.Events.CarFrozen += car => { freezes++; blueFrozen += car.Team == CarTeam.Player ? 1 : 0; };
            context.Events.TowStarted += (a, b) => { tows++; blueTows += a.Team == CarTeam.Player ? 1 : 0; };
            context.Events.TetherBroken += (a, b, c) => { breaks++; blueBroken += a.Team == CarTeam.Player ? 1 : 0; };
            context.Events.CarDestroyed += (car, killer) => destroyed++;
            context.Events.CarRecovered += car => recovered++;
            context.Events.DamageDealt += (car, amount, attacker) =>
            {
                CarState from = context.FindCar(attacker);
                if (from == null) { return; }
                if (from.Team == CarTeam.Player) { blueDealt += amount; } else { redDealt += amount; }
            };
        }

        [Test]
        public void BotMatchFinishesWithSaneState([NUnit.Framework.Range(1, 16)] int seed)
        {
            MatchSimulation match = Build(seed);
            MatchContext context = match.Context;
            Watch(context);
            int steps = Mathf.CeilToInt(MaxSeconds / Step);

            for (int i = 0; i < steps && context.Result == MatchResult.Running; i++)
            {
                match.Tick(Step);
                AssertSane(context);
            }

            TeamBattleState state = context.TeamBattle;
            Debug.Log("BOTMATCH seed " + seed + " result " + context.Result + " phase " + state.Phase + " blue " + state.BlueScore + " red " + state.RedScore
                + " freezes " + freezes + " tows " + tows + " breaks " + breaks + " destroyed " + destroyed + " recovered " + recovered
                + " blueFrozen " + blueFrozen + " blueTows " + blueTows + " blueTowerBroken " + blueBroken + " dmgBlue " + blueDealt.ToString("F0") + " dmgRed " + redDealt.ToString("F0") + " clock " + state.ClockRemaining.ToString("F0"));
            Assert.AreNotEqual(MatchResult.Running, context.Result);
            Assert.Greater(freezes, 0);
        }

        private static void AssertSane(MatchContext context)
        {
            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState car = context.Cars[i];
                Assert.IsFalse(float.IsNaN(car.Position.x) || float.IsNaN(car.Position.y), "NaN position");
                Assert.LessOrEqual(car.Position.magnitude, context.Config.ArenaRadius + 1f, "left arena");
            }
        }
    }
}
