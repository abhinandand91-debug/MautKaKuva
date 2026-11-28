using MautKaKuva.Data;
using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public static class TestData
    {
        public static GameConfig Config()
        {
            return ScriptableObject.CreateInstance<GameConfig>();
        }

        public static CarTuningData Tuning()
        {
            return ScriptableObject.CreateInstance<CarTuningData>();
        }

        public static LevelData Level()
        {
            return ScriptableObject.CreateInstance<LevelData>();
        }

        public static MatchContext Context()
        {
            return new MatchContext(Config(), Level());
        }

        public static CarState Car(MatchContext context, CarTeam team, Vector2 position, float health)
        {
            CarState car = new CarState(context.NextId(), team, Tuning(), 100f, health);
            car.Position = position;
            car.PreviousPosition = position;
            context.Cars.Add(car);
            return car;
        }
    }
}
