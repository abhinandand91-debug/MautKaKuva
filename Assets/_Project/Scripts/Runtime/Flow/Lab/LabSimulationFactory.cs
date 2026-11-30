using System.Collections.Generic;
using MautKaKuva.Ai;
using MautKaKuva.Data;
using MautKaKuva.Simulation;
using MautKaKuva.Vehicles;
using UnityEngine;

namespace MautKaKuva.Flow.Lab
{
    public sealed class LabSimulationFactory
    {
        private const float DummyHealth = 160f;
        private const float DummyRing = 0.55f;

        private readonly GameDatabase database;

        public LabSimulationFactory(GameDatabase database)
        {
            this.database = database;
        }

        public ResolvedVehicle Resolve(LabSelection selection)
        {
            VehicleData data = database.Vehicles.Vehicles[selection.VehicleIndex];
            return VehicleUpgrades.Resolve(data, selection.Upgrades);
        }

        public List<WeaponData> Weapons(LabSelection selection)
        {
            List<WeaponData> list = new List<WeaponData>();

            for (int slot = 0; slot < LabSelection.WeaponSlots; slot++)
            {
                int index = selection.WeaponIndex[slot];

                if (index >= 0 && index < database.Weapons.Weapons.Count)
                {
                    list.Add(database.Weapons.Weapons[index]);
                }
            }

            return list;
        }

        public MatchSimulation Build(LabSelection selection, ICarInputSource playerInput, int seed)
        {
            LevelData level = ScriptableObject.CreateInstance<LevelData>();
            MatchContext context = new MatchContext(database.Config, level);
            InputSystem input = new InputSystem();
            AddPlayer(context, input, selection, playerInput);
            AddDummies(context, input, selection, seed);
            return new MatchSimulation(context, CreateSystems(input));
        }

        private ISimulationSystem[] CreateSystems(InputSystem input)
        {
            return new ISimulationSystem[]
            {
                input,
                new CarTimerSystem(),
                new TurretSystem(),
                new WeaponSystem(),
                new FlameSystem(),
                new MovementSystem(),
                new CollisionSystem(),
                new TowSystem(),
                new ProjectileSystem(),
                new BombSystem(),
                new FreezeSystem(),
                new CleanupSystem()
            };
        }

        private void AddPlayer(MatchContext context, InputSystem input, LabSelection selection, ICarInputSource playerInput)
        {
            ResolvedVehicle vehicle = Resolve(selection);
            CarState player = new CarState(context.NextId(), CarTeam.Player, vehicle.Tuning, vehicle.MaxHealth, vehicle.MaxHealth);
            player.VehicleId = vehicle.Data.VehicleId;
            player.DamageScale = vehicle.DamageScale;
            player.Position = new Vector2(0f, -context.Config.ArenaRadius * 0.5f);
            player.PreviousPosition = player.Position;
            player.Heading = 0f;
            player.PreviousHeading = 0f;

            foreach (WeaponData weapon in Weapons(selection))
            {
                player.Weapons.Add(new EquippedWeapon(weapon));
            }

            Register(context, player);
            context.PlayerCarId = player.Id;
            context.PlayerSpawn = player.Position;
            input.Register(player.Id, playerInput);
        }

        private void AddDummies(MatchContext context, InputSystem input, LabSelection selection, int seed)
        {
            AiCoordinator coordinator = new AiCoordinator(2);

            for (int i = 0; i < selection.DummyCount; i++)
            {
                CarState dummy = new CarState(context.NextId(), CarTeam.Enemy, database.EnemyTuning, DummyHealth, DummyHealth);
                dummy.Position = DummyPosition(context, i, selection.DummyCount);
                dummy.PreviousPosition = dummy.Position;
                dummy.Heading = Utils.AngleUtil.HeadingOf(-dummy.Position);
                dummy.PreviousHeading = dummy.Heading;
                Register(context, dummy);
                ICarInputSource source = selection.DummiesFight ? (ICarInputSource)new EnemyAiInputSource(new System.Random(seed + dummy.Id), AiTuning.Easy(), coordinator) : new IdleInput();
                input.Register(dummy.Id, source);
            }
        }

        private static Vector2 DummyPosition(MatchContext context, int index, int count)
        {
            float angle = (index + 0.5f) / Mathf.Max(1, count) * 140f - 70f;
            Vector2 direction = Utils.AngleUtil.Forward(angle);
            return direction * context.Config.ArenaRadius * DummyRing;
        }

        private static void Register(MatchContext context, CarState car)
        {
            context.Cars.Add(car);
            context.Events.RaiseCarSpawned(car);
        }

        private sealed class IdleInput : ICarInputSource
        {
            public CarInput Read(CarState car, MatchContext context, float deltaTime)
            {
                return new CarInput();
            }
        }
    }
}
