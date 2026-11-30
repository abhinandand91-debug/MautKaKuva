using MautKaKuva.Ai;
using MautKaKuva.Data;
using MautKaKuva.Simulation;
using MautKaKuva.Vehicles;
using UnityEngine;

namespace MautKaKuva.Flow
{
    public sealed class TeamBattleMatchBuilder
    {
        private const int MaxAttackersPerTarget = 2;
        private const float SpawnRingFraction = 0.78f;
        private const float SpawnArcDegrees = 24f;
        private const float BlueSpawnAngle = 180f;
        private const float RedSpawnAngle = 0f;
        private const float ZoneStartAngle = 90f;

        private readonly GameConfig baseConfig;
        private readonly TeamBattleData data;
        private readonly CarTuningData tuning;
        private readonly VehicleCatalog catalog;

        public TeamBattleMatchBuilder(GameDatabase database)
        {
            baseConfig = database.Config;
            data = database.TeamBattle;
            tuning = database.PlayerTuning;
            catalog = database.Vehicles;
        }

        public TeamBattleMatchBuilder(GameConfig config, TeamBattleData teamBattleData, CarTuningData carTuning)
        {
            baseConfig = config;
            data = teamBattleData;
            tuning = carTuning;
        }

        public MatchSimulation Build(ICarInputSource playerInput, int seed, float difficulty, ResolvedVehicle playerVehicle = null, float teamwork = -1f)
        {
            GameConfig config = baseConfig.CloneWithArena(data.ArenaRadius);
            MatchContext context = new MatchContext(config, ScriptableObject.CreateInstance<LevelData>());
            context.TeamBattle = new TeamBattleState(data);
            InputSystem input = new InputSystem();
            AddZones(context);
            AddSquads(context, input, playerInput, seed, difficulty, playerVehicle, teamwork);
            new TeamBattleScoring(context);
            return new MatchSimulation(context, CreateSystems(input));
        }

        private ISimulationSystem[] CreateSystems(InputSystem input)
        {
            return new ISimulationSystem[]
            {
                input,
                new TeamBattleGateSystem(),
                new CarTimerSystem(),
                new TurretSystem(),
                new WeaponSystem(),
                new MovementSystem(),
                new CollisionSystem(),
                new CaptureSystem(),
                new ProjectileSystem(),
                new PadSystem(),
                new TeamBattleFreezeSystem(),
                new TeamBattleRulesSystem(),
                new CleanupSystem()
            };
        }

        private void AddZones(MatchContext context)
        {
            float ring = context.Config.ArenaRadius * data.ZoneRingFraction;

            for (int i = 0; i < data.ZoneCount; i++)
            {
                float angle = ZoneStartAngle + 360f / data.ZoneCount * i;
                context.Pads.Add(new PadState(context.NextId(), ArenaLayout.OnRing(angle, ring), data.ZoneRadius, null));
            }
        }

        private void AddSquads(MatchContext context, InputSystem input, ICarInputSource human, int seed, float difficulty, ResolvedVehicle playerVehicle, float teamwork)
        {
            VehicleData[] roster = BuildRoster(seed);
            System.Random orderRandom = new System.Random(seed * 7919 + 13);
            AiTuning aiTuning = AiTuning.FromDifficulty(difficulty);

            if (teamwork >= 0f)
            {
                aiTuning.Teamwork = teamwork;
            }

            AiCoordinator blueCoordinator = new AiCoordinator(MaxAttackersPerTarget);
            AiCoordinator redCoordinator = new AiCoordinator(MaxAttackersPerTarget);
            float ring = context.Config.ArenaRadius * SpawnRingFraction;

            for (int i = 0; i < data.SquadSize; i++)
            {
                ResolvedVehicle blueVehicle = i == 0 && human != null ? playerVehicle : BotVehicle(roster, i);
                ResolvedVehicle redVehicle = BotVehicle(roster, i);
                bool blueFirst = orderRandom.Next(2) == 0;
                CarState blue = null;
                CarState red = null;

                if (blueFirst)
                {
                    blue = CreateCar(context, CarTeam.Player, BlueSpawnAngle, ring, i, blueVehicle);
                    red = CreateCar(context, CarTeam.Enemy, RedSpawnAngle, ring, i, redVehicle);
                }
                else
                {
                    red = CreateCar(context, CarTeam.Enemy, RedSpawnAngle, ring, i, redVehicle);
                    blue = CreateCar(context, CarTeam.Player, BlueSpawnAngle, ring, i, blueVehicle);
                }

                RegisterInput(context, input, blue, i == 0 ? human : null, seed, aiTuning, blueCoordinator);
                RegisterInput(context, input, red, null, seed, aiTuning, redCoordinator);
            }
        }

        private void RegisterInput(MatchContext context, InputSystem input, CarState car, ICarInputSource human, int seed, AiTuning aiTuning, AiCoordinator coordinator)
        {
            if (human != null)
            {
                context.PlayerCarId = car.Id;
                context.PlayerSpawn = car.Position;
                input.Register(car.Id, human);
                return;
            }

            input.Register(car.Id, new EnemyAiInputSource(new System.Random(seed + car.Id), aiTuning, coordinator));
        }

        private VehicleData[] BuildRoster(int seed)
        {
            if (catalog == null || catalog.Vehicles == null || catalog.Vehicles.Length == 0)
            {
                return new VehicleData[0];
            }

            VehicleData[] roster = (VehicleData[])catalog.Vehicles.Clone();
            System.Random random = new System.Random(seed);

            for (int i = roster.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (roster[i], roster[j]) = (roster[j], roster[i]);
            }

            return roster;
        }

        private static ResolvedVehicle BotVehicle(VehicleData[] roster, int index)
        {
            if (roster.Length == 0)
            {
                return null;
            }

            return VehicleUpgrades.Resolve(roster[index % roster.Length], null);
        }

        private CarState CreateCar(MatchContext context, CarTeam team, float centerAngle, float ring, int index, ResolvedVehicle vehicle)
        {
            CarTuningData carTuning = vehicle != null ? vehicle.Tuning : tuning;
            float health = vehicle != null ? vehicle.MaxHealth : data.MaxHealth;
            CarState car = new CarState(context.NextId(), team, carTuning, health, health);

            if (vehicle != null)
            {
                car.VehicleId = vehicle.Data.VehicleId;
                car.DamageScale = vehicle.DamageScale;
            }

            float offset = data.SquadSize > 1 ? Mathf.Lerp(-SpawnArcDegrees, SpawnArcDegrees, index / (float)(data.SquadSize - 1)) : 0f;
            car.Position = ArenaLayout.OnRing(centerAngle + offset, ring);
            car.PreviousPosition = car.Position;
            car.Heading = Utils.AngleUtil.HeadingOf(-car.Position);
            car.PreviousHeading = car.Heading;

            if (data.Weapon != null)
            {
                car.Weapons.Add(new EquippedWeapon(data.Weapon));
            }

            context.Cars.Add(car);
            context.Events.RaiseCarSpawned(car);
            return car;
        }
    }
}
