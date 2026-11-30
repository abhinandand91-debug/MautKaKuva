using MautKaKuva.Ai;
using MautKaKuva.Data;
using MautKaKuva.Simulation;
using MautKaKuva.Vehicles;
using UnityEngine;

namespace MautKaKuva.Flow
{
    public sealed class MatchBuilder
    {
        private const int MaxAttackers = 2;
        private const float BossAggressionBonus = 0.1f;

        private readonly GameDatabase database;

        public MatchBuilder(GameDatabase database)
        {
            this.database = database;
        }

        public MatchSimulation Build(LevelData level, Loadout loadout, ICarInputSource playerInput, int seed, ResolvedVehicle vehicle = null)
        {
            MatchContext context = new MatchContext(database.Config, level);
            InputSystem inputSystem = new InputSystem();
            AddPads(context);
            AddPlayer(context, inputSystem, loadout, playerInput, vehicle);
            AddEnemies(context, inputSystem, seed, new AiCoordinator(MaxAttackers));
            return new MatchSimulation(context, CreateSystems(inputSystem));
        }

        private ISimulationSystem[] CreateSystems(InputSystem inputSystem)
        {
            return new ISimulationSystem[]
            {
                inputSystem,
                new CarTimerSystem(),
                new TurretSystem(),
                new WeaponSystem(),
                new FlameSystem(),
                new MovementSystem(),
                new CollisionSystem(),
                new TowSystem(),
                new ProjectileSystem(),
                new BombSystem(),
                new PadSystem(),
                new FreezeSystem(),
                new PlayerLifeSystem(),
                new MatchRulesSystem(),
                new CleanupSystem()
            };
        }

        private void AddPads(MatchContext context)
        {
            GameConfig config = context.Config;
            int count = context.Level.IsBoss ? 4 : 3;

            for (int i = 0; i < count; i++)
            {
                Vector2 position = ArenaLayout.PadPosition(i, count, config.ArenaRadius * config.PadRingFraction);
                HazardData hazard = HazardFor(context.Level, i);
                context.Pads.Add(new PadState(context.NextId(), position, config.PadRadius, hazard));
            }
        }

        private HazardData HazardFor(LevelData level, int padIndex)
        {
            if (level.Hazards == null || level.Hazards.Length == 0)
            {
                return null;
            }

            return level.Hazards[padIndex % level.Hazards.Length];
        }

        private void AddPlayer(MatchContext context, InputSystem inputSystem, Loadout loadout, ICarInputSource playerInput, ResolvedVehicle vehicle)
        {
            float healthScale = vehicle != null ? vehicle.MaxHealth / 100f : 1f;
            float maxHealth = context.Config.PlayerMaxHealth * healthScale;
            float startHealth = maxHealth - loadout.TotalCost();
            CarTuningData tuning = vehicle != null ? vehicle.Tuning : database.PlayerTuning;
            CarState player = new CarState(context.NextId(), CarTeam.Player, tuning, maxHealth, startHealth);

            if (vehicle != null)
            {
                player.VehicleId = vehicle.Data.VehicleId;
                player.DamageScale = vehicle.DamageScale;
            }

            player.Position = ArenaLayout.PlayerPosition(context.Config.ArenaRadius);
            player.PreviousPosition = player.Position;
            EquipAll(player, loadout.Items);
            RegisterCar(context, player);
            context.PlayerCarId = player.Id;
            context.PlayerSpawn = player.Position;
            inputSystem.Register(player.Id, playerInput);
        }

        private AiTuning TuningFor(LevelData level)
        {
            AiTuning easy = database.AiEasy != null ? AiTuning.FromProfile(database.AiEasy) : AiTuning.Easy();
            AiTuning hard = database.AiHard != null ? AiTuning.FromProfile(database.AiHard) : AiTuning.Hard();
            AiTuning tuning = AiTuning.Lerp(easy, hard, level.Difficulty);

            if (level.IsBoss)
            {
                tuning.Aggression = Mathf.Clamp01(tuning.Aggression + BossAggressionBonus);
            }

            return tuning;
        }

        private void AddEnemies(MatchContext context, InputSystem inputSystem, int seed, AiCoordinator coordinator)
        {
            LevelData level = context.Level;

            for (int i = 0; i < level.EnemyCount; i++)
            {
                CarState enemy = CreateEnemy(context, i);
                RegisterCar(context, enemy);
                System.Random random = new System.Random(seed + enemy.Id);
                inputSystem.Register(enemy.Id, new EnemyAiInputSource(random, TuningFor(level), coordinator));
            }
        }

        private CarState CreateEnemy(MatchContext context, int index)
        {
            LevelData level = context.Level;
            CarState enemy = new CarState(context.NextId(), CarTeam.Enemy, database.EnemyTuning, level.EnemyHealth, level.EnemyHealth);
            enemy.Position = ArenaLayout.EnemyPosition(index, level.EnemyCount, context.Config.ArenaRadius * 0.75f);
            enemy.PreviousPosition = enemy.Position;
            enemy.Heading = Utils.AngleUtil.HeadingOf(-enemy.Position);
            enemy.PreviousHeading = enemy.Heading;
            EquipAll(enemy, level.EnemyWeapons);
            return enemy;
        }

        private void EquipAll(CarState car, System.Collections.Generic.IEnumerable<WeaponData> weapons)
        {
            if (weapons == null)
            {
                return;
            }

            foreach (WeaponData weapon in weapons)
            {
                car.Weapons.Add(new EquippedWeapon(weapon));
            }
        }

        private void RegisterCar(MatchContext context, CarState car)
        {
            context.Cars.Add(car);
            context.Events.RaiseCarSpawned(car);
        }
    }
}
