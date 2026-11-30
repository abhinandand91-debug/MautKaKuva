using System.Collections.Generic;
using MautKaKuva.Data;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class MatchContext
    {
        private int nextEntityId;

        public GameConfig Config { get; }
        public LevelData Level { get; }
        public MatchEvents Events { get; } = new MatchEvents();
        public MatchScore Score { get; } = new MatchScore();
        public DamageApplier Damage { get; }
        public CarFreezer Freezer { get; }
        public List<CarState> Cars { get; } = new List<CarState>();
        public List<ProjectileState> Projectiles { get; } = new List<ProjectileState>();
        public List<BombState> Bombs { get; } = new List<BombState>();
        public List<PadState> Pads { get; } = new List<PadState>();

        public FootballState Football { get; set; }
        public TeamBattleState TeamBattle { get; set; }
        public MatchResult Result { get; set; } = MatchResult.Running;
        public int PlayerCarId { get; set; } = -1;
        public int PlayerLives { get; set; }
        public Vector2 PlayerSpawn { get; set; }

        public MatchContext(GameConfig config, LevelData level)
        {
            Config = config;
            Level = level;
            Damage = new DamageApplier(this);
            Freezer = new CarFreezer(this);
            PlayerLives = config.LivesPerLevel;
        }

        public int NextId()
        {
            nextEntityId++;
            return nextEntityId;
        }

        public CarState FindCar(int carId)
        {
            for (int i = 0; i < Cars.Count; i++)
            {
                if (Cars[i].Id == carId)
                {
                    return Cars[i];
                }
            }

            return null;
        }

        public bool InputGated { get; set; }

        public CarState Player => FindCar(PlayerCarId);

        public bool AreHostile(CarTeam first, CarTeam second)
        {
            if (first != second)
            {
                return true;
            }

            if (TeamBattle != null)
            {
                return false;
            }

            if (first == CarTeam.Player)
            {
                return false;
            }

            return Level.EnemiesFightEachOther;
        }

        public int CountAliveEnemies()
        {
            int count = 0;

            for (int i = 0; i < Cars.Count; i++)
            {
                if (Cars[i].IsAlive && Cars[i].Team == CarTeam.Enemy)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
