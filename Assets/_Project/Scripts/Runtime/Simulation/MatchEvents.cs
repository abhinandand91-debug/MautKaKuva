using System;

namespace MautKaKuva.Simulation
{
    public sealed class MatchEvents
    {
        public event Action<CarState> CarSpawned;
        public event Action<CarState> CarFrozen;
        public event Action<CarState> CarEscaped;
        public event Action<CarState, int> CarDestroyed;
        public event Action<CarState, float, int> DamageDealt;
        public event Action<CarState, int> PlayerDied;
        public event Action<CarState> PlayerRespawned;
        public event Action<ProjectileState> ProjectileSpawned;
        public event Action<ProjectileState> ProjectileRemoved;
        public event Action<ProjectileState, CarState, ProjectileOutcome> ProjectileHit;
        public event Action<BombState> BombSpawned;
        public event Action<BombState> BombRemoved;
        public event Action<PadState, CarState> PadKillStarted;
        public event Action<CarState, CarState> TowStarted;
        public event Action<CarState, CarState> TowEnded;
        public event Action<CarState, CarState, int> TetherBroken;
        public event Action<CarState> CarRecovered;
        public event Action<CarState, CarState, float> CarsCollided;
        public event Action<TeamBattlePhase> TeamBattlePhaseChanged;
        public event Action<CarTeam, int> GoalScored;
        public event Action KickoffStarted;
        public event Action KickoffCountdownStarted;
        public event Action<CarState, float> BallHit;
        public event Action<BoostPadState, CarState> BoostPadTaken;
        public event Action<MatchResult> MatchEnded;

        public void RaiseCarSpawned(CarState car)
        {
            CarSpawned?.Invoke(car);
        }

        public void RaiseTetherBroken(CarState tower, CarState towed, int breakerId)
        {
            TetherBroken?.Invoke(tower, towed, breakerId);
        }

        public void RaiseTeamBattlePhaseChanged(TeamBattlePhase phase)
        {
            TeamBattlePhaseChanged?.Invoke(phase);
        }

        public void RaiseCarsCollided(CarState first, CarState second, float impulse)
        {
            CarsCollided?.Invoke(first, second, impulse);
        }

        public void RaiseCarRecovered(CarState car)
        {
            CarRecovered?.Invoke(car);
        }

        public void RaiseCarFrozen(CarState car)
        {
            CarFrozen?.Invoke(car);
        }

        public void RaiseCarEscaped(CarState car)
        {
            CarEscaped?.Invoke(car);
        }

        public void RaiseCarDestroyed(CarState car, int killerId)
        {
            CarDestroyed?.Invoke(car, killerId);
        }

        public void RaiseDamageDealt(CarState car, float amount, int attackerId)
        {
            DamageDealt?.Invoke(car, amount, attackerId);
        }

        public void RaisePlayerDied(CarState car, int livesLeft)
        {
            PlayerDied?.Invoke(car, livesLeft);
        }

        public void RaisePlayerRespawned(CarState car)
        {
            PlayerRespawned?.Invoke(car);
        }

        public void RaiseProjectileSpawned(ProjectileState projectile)
        {
            ProjectileSpawned?.Invoke(projectile);
        }

        public void RaiseProjectileHit(ProjectileState projectile, CarState car, ProjectileOutcome outcome)
        {
            ProjectileHit?.Invoke(projectile, car, outcome);
        }

        public void RaiseProjectileRemoved(ProjectileState projectile)
        {
            ProjectileRemoved?.Invoke(projectile);
        }

        public void RaiseBombSpawned(BombState bomb)
        {
            BombSpawned?.Invoke(bomb);
        }

        public void RaiseBombRemoved(BombState bomb)
        {
            BombRemoved?.Invoke(bomb);
        }

        public void RaisePadKillStarted(PadState pad, CarState victim)
        {
            PadKillStarted?.Invoke(pad, victim);
        }

        public void RaiseTowStarted(CarState tower, CarState towed)
        {
            TowStarted?.Invoke(tower, towed);
        }

        public void RaiseTowEnded(CarState tower, CarState towed)
        {
            TowEnded?.Invoke(tower, towed);
        }

        public void RaiseGoalScored(CarTeam team, int scorerId)
        {
            GoalScored?.Invoke(team, scorerId);
        }

        public void RaiseKickoffStarted()
        {
            KickoffStarted?.Invoke();
        }

        public void RaiseKickoffCountdownStarted()
        {
            KickoffCountdownStarted?.Invoke();
        }

        public void RaiseBallHit(CarState car, float speed)
        {
            BallHit?.Invoke(car, speed);
        }

        public void RaiseBoostPadTaken(BoostPadState pad, CarState car)
        {
            BoostPadTaken?.Invoke(pad, car);
        }

        public void RaiseMatchEnded(MatchResult result)
        {
            MatchEnded?.Invoke(result);
        }
    }
}
