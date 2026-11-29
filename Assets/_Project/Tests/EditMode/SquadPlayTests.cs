using MautKaKuva.Ai;
using MautKaKuva.Data;
using MautKaKuva.Flow;
using MautKaKuva.Simulation;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class SquadPlayTests
    {
        private const float Step = 0.02f;

        private static MatchContext Context()
        {
            MatchContext context = TestData.Context();
            TeamBattleData data = ScriptableObject.CreateInstance<TeamBattleData>();
            context.TeamBattle = new TeamBattleState(data);
            context.TeamBattle.Phase = TeamBattlePhase.Playing;
            return context;
        }

        private static CarState Car(MatchContext context, CarTeam team, Vector2 position)
        {
            CarState car = TestData.Car(context, team, position, 100f);
            car.Heading = 0f;
            return car;
        }

        [Test]
        public void NearestHealthyAlliesAreChosenToGuardAFrozenAlly()
        {
            MatchContext context = Context();
            CarState frozen = Car(context, CarTeam.Player, Vector2.zero);
            CarState near = Car(context, CarTeam.Player, new Vector2(10f, 0f));
            CarState middle = Car(context, CarTeam.Player, new Vector2(20f, 0f));
            CarState far = Car(context, CarTeam.Player, new Vector2(40f, 0f));
            context.Freezer.Freeze(frozen, 15f, false);

            Assert.AreEqual(frozen, AiPerception.FindFrozenAllyToGuard(near, context, 2));
            Assert.AreEqual(frozen, AiPerception.FindFrozenAllyToGuard(middle, context, 2));
            Assert.IsNull(AiPerception.FindFrozenAllyToGuard(far, context, 2));
        }

        [Test]
        public void EnemyCarsNeverGuardAnotherTeamsFrozenCar()
        {
            MatchContext context = Context();
            CarState frozen = Car(context, CarTeam.Player, Vector2.zero);
            CarState enemy = Car(context, CarTeam.Enemy, new Vector2(10f, 0f));
            context.Freezer.Freeze(frozen, 15f, false);

            Assert.IsNull(AiPerception.FindFrozenAllyToGuard(enemy, context, 2));
        }

        [Test]
        public void HookedAllyPointsInterceptorsAtTheTower()
        {
            MatchContext context = Context();
            CarState ally = Car(context, CarTeam.Player, new Vector2(0f, 0f));
            CarState rescuer = Car(context, CarTeam.Player, new Vector2(15f, 0f));
            CarState tower = Car(context, CarTeam.Enemy, new Vector2(5f, 0f));
            context.Freezer.Freeze(ally, 15f, false);
            tower.TowingId = ally.Id;
            ally.TowedById = tower.Id;

            Assert.AreEqual(tower, AiPerception.FindTowerOfHookedAlly(rescuer, context, 3));
        }

        [Test]
        public void ThreatSearchFindsOnlyHostilesNearThePoint()
        {
            MatchContext context = Context();
            CarState guard = Car(context, CarTeam.Player, Vector2.zero);
            CarState near = Car(context, CarTeam.Enemy, new Vector2(10f, 0f));
            Car(context, CarTeam.Enemy, new Vector2(60f, 0f));
            Car(context, CarTeam.Player, new Vector2(11f, 1f));

            CarState found = AiPerception.NearestThreatTo(guard, context, new Vector2(12f, 0f), 15f);

            Assert.AreEqual(near, found);
        }

        [Test]
        public void GuardOrbitsAFrozenAllyWhenNoThreatIsNear()
        {
            MatchContext context = Context();
            CarState frozen = Car(context, CarTeam.Player, new Vector2(0f, 0f));
            CarState guard = Car(context, CarTeam.Player, new Vector2(18f, 0f));
            Car(context, CarTeam.Enemy, new Vector2(0f, 70f));
            context.Freezer.Freeze(frozen, 15f, false);
            AiTuning tuning = AiTuning.FromDifficulty(1f);
            tuning.Teamwork = 1f;
            EnemyAiInputSource brain = new EnemyAiInputSource(new System.Random(3), tuning, new AiCoordinator(2));
            float closest = float.MaxValue;

            for (int i = 0; i < 400; i++)
            {
                guard.Input = brain.Read(guard, context, Step);
                CarDynamics.Step(guard, Step);
                closest = Mathf.Min(closest, (guard.Position - frozen.Position).magnitude);
            }

            Assert.AreEqual(AiStateId.Guard, brain.CurrentState);
            Assert.Less(closest, 9f);
        }

        [Test]
        public void GuardEngagesAnEnemyThatApproachesTheFrozenCar()
        {
            MatchContext context = Context();
            CarState frozen = Car(context, CarTeam.Player, Vector2.zero);
            CarState guard = Car(context, CarTeam.Player, new Vector2(8f, 0f));
            CarState enemy = Car(context, CarTeam.Enemy, new Vector2(-14f, 0f));
            context.Freezer.Freeze(frozen, 15f, false);
            AiTuning tuning = AiTuning.FromDifficulty(1f);
            tuning.Teamwork = 1f;
            EnemyAiInputSource brain = new EnemyAiInputSource(new System.Random(4), tuning, new AiCoordinator(2));

            for (int i = 0; i < 60; i++)
            {
                guard.Input = brain.Read(guard, context, Step);
                CarDynamics.Step(guard, Step);
            }

            Assert.AreEqual(AiStateId.Guard, brain.CurrentState);
            Assert.AreEqual(enemy.Id, brain.TargetId);
        }

        [Test]
        public void InterceptorChasesTheHookingCar()
        {
            MatchContext context = Context();
            CarState ally = Car(context, CarTeam.Player, new Vector2(0f, 0f));
            CarState rescuer = Car(context, CarTeam.Player, new Vector2(-25f, 0f));
            CarState tower = Car(context, CarTeam.Enemy, new Vector2(10f, 0f));
            context.Freezer.Freeze(ally, 15f, false);
            tower.TowingId = ally.Id;
            ally.TowedById = tower.Id;
            AiTuning tuning = AiTuning.FromDifficulty(1f);
            tuning.Teamwork = 1f;
            EnemyAiInputSource brain = new EnemyAiInputSource(new System.Random(5), tuning, new AiCoordinator(2));
            float start = (rescuer.Position - tower.Position).magnitude;

            for (int i = 0; i < 100; i++)
            {
                rescuer.Input = brain.Read(rescuer, context, Step);
                CarDynamics.Step(rescuer, Step);
            }

            Assert.AreEqual(AiStateId.Intercept, brain.CurrentState);
            Assert.Less((rescuer.Position - tower.Position).magnitude, start);
        }

        [Test]
        public void ZeroTeamworkNeverGuards()
        {
            MatchContext context = Context();
            CarState frozen = Car(context, CarTeam.Player, Vector2.zero);
            CarState guard = Car(context, CarTeam.Player, new Vector2(10f, 0f));
            context.Freezer.Freeze(frozen, 15f, false);
            AiTuning tuning = AiTuning.FromDifficulty(1f);
            tuning.Teamwork = 0f;
            EnemyAiInputSource brain = new EnemyAiInputSource(new System.Random(6), tuning, new AiCoordinator(2));

            for (int i = 0; i < 200; i++)
            {
                guard.Input = brain.Read(guard, context, Step);
                CarDynamics.Step(guard, Step);
            }

            Assert.AreNotEqual(AiStateId.Guard, brain.CurrentState);
        }

        [Test]
        public void TeamworkSavesMoreHookedAlliesAcrossBotMatches()
        {
            int[] with = CountOutcomes(1f);
            int[] without = CountOutcomes(0f);

            Debug.Log("OUTCOMES teamwork hooks " + with[0] + " destroyed " + with[1] + " broken " + with[2] + " | none hooks " + without[0] + " destroyed " + without[1] + " broken " + without[2]);
            Assert.GreaterOrEqual(with[2], without[2]);
        }

        private int[] CountOutcomes(float teamwork)
        {
            GameConfig config = AssetDatabase.LoadAssetAtPath<GameConfig>("Assets/_Project/Data/GameConfig.asset");
            CarTuningData tuning = AssetDatabase.LoadAssetAtPath<CarTuningData>("Assets/_Project/Data/PlayerCarTuning.asset");
            WeaponData gun = AssetDatabase.LoadAssetAtPath<WeaponData>("Assets/_Project/Data/Weapons/machine_gun_medium.asset");
            TeamBattleData data = ScriptableObject.CreateInstance<TeamBattleData>();
            SerializedObject so = new SerializedObject(data);
            so.FindProperty("weapon").objectReferenceValue = gun;
            so.ApplyModifiedPropertiesWithoutUndo();
            int hooks = 0;
            int destroyed = 0;
            int broken = 0;

            for (int seed = 1; seed <= 10; seed++)
            {
                MatchSimulation match = new TeamBattleMatchBuilder(config, data, tuning).Build(null, seed, 0.8f, null, teamwork);
                match.Context.Events.TowStarted += (tower, towed) => hooks++;
                match.Context.Events.CarDestroyed += (car, killer) => destroyed++;
                match.Context.Events.TetherBroken += (tower, towed, breaker) => broken++;

                for (int i = 0; i < 25000 && match.Context.Result == MatchResult.Running; i++)
                {
                    match.Tick(Step);
                }
            }

            return new[] { hooks, destroyed, broken };
        }
    }
}
