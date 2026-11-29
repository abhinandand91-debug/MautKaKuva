using MautKaKuva.Ai;
using MautKaKuva.Data;
using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.Flow
{
    public sealed class FootballMatchBuilder
    {
        private const float MaxHealth = 100f;

        private readonly GameConfig config;
        private readonly FootballData data;
        private readonly CarTuningData fallbackTuning;

        public FootballMatchBuilder(GameDatabase database)
        {
            config = database.Config;
            data = database.Football;
            fallbackTuning = database.PlayerTuning;
        }

        public FootballMatchBuilder(GameConfig config, FootballData data, CarTuningData tuning)
        {
            this.config = config;
            this.data = data;
            fallbackTuning = tuning;
        }

        public MatchSimulation Build(FootballOptions options, ICarInputSource playerInput, int seed)
        {
            MatchContext context = new MatchContext(config, ScriptableObject.CreateInstance<LevelData>());
            context.Football = new FootballState(data, options.MatchSeconds);
            InputSystem input = new InputSystem();
            AddCars(context, input, options, playerInput, seed);
            context.Football.Pads.AddRange(FootballLayout.CreatePads(context, data));
            FootballLayout.ResetCars(context);
            return new MatchSimulation(context, CreateSystems(input));
        }

        private ISimulationSystem[] CreateSystems(InputSystem input)
        {
            return new ISimulationSystem[]
            {
                input,
                new FootballGateSystem(),
                new CarTimerSystem(),
                new BoostSystem(),
                new MovementSystem(),
                new CollisionSystem(),
                new CarBallSystem(),
                new BallSystem(),
                new GoalSystem(),
                new KickoffSystem(),
                new FootballRulesSystem()
            };
        }

        private void AddCars(MatchContext context, InputSystem input, FootballOptions options, ICarInputSource playerInput, int seed)
        {
            AiTuning tuning = AiTuning.FromDifficulty(options.Difficulty);

            for (int i = 0; i < options.TeamSize; i++)
            {
                bool isHuman = i == 0;
                CarState blue = AddCar(context, CarTeam.Player);

                if (isHuman)
                {
                    context.PlayerCarId = blue.Id;
                    input.Register(blue.Id, playerInput);
                }
                else
                {
                    input.Register(blue.Id, new FootballAiInputSource(new System.Random(seed + blue.Id), tuning));
                }

                CarState orange = AddCar(context, CarTeam.Enemy);
                input.Register(orange.Id, new FootballAiInputSource(new System.Random(seed + orange.Id), tuning));
            }
        }

        private CarState AddCar(MatchContext context, CarTeam team)
        {
            CarTuningData tuning = data.CarTuning != null ? data.CarTuning : fallbackTuning;
            CarState car = new CarState(context.NextId(), team, tuning, MaxHealth, MaxHealth);
            context.Cars.Add(car);
            context.Events.RaiseCarSpawned(car);
            return car;
        }
    }
}
