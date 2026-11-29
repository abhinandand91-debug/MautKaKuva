using MautKaKuva.Data;
using MautKaKuva.Utils;

namespace MautKaKuva.Simulation
{
    public sealed class TeamBattleState
    {
        public CountdownTimer PhaseTimer;

        public TeamBattleData Data { get; }
        public TeamBattlePhase Phase { get; set; } = TeamBattlePhase.Prep;
        public float ClockRemaining { get; set; }
        public bool HasWinner { get; set; }
        public CarTeam Winner { get; set; }
        public int BlueScore { get; set; }
        public int RedScore { get; set; }
        public int BlueEliminations { get; set; }
        public int RedEliminations { get; set; }

        public TeamBattleState(TeamBattleData data)
        {
            Data = data;
            ClockRemaining = data.MatchSeconds;
            PhaseTimer.Start(data.PrepSeconds);
        }

        public bool IsPlayable => Phase == TeamBattlePhase.Playing || Phase == TeamBattlePhase.Overtime;

        public int ScoreOf(CarTeam team)
        {
            return team == CarTeam.Player ? BlueScore : RedScore;
        }

        public int EliminationsOf(CarTeam team)
        {
            return team == CarTeam.Player ? BlueEliminations : RedEliminations;
        }

        public void AddScore(CarTeam team, int points)
        {
            if (team == CarTeam.Player)
            {
                BlueScore += points;
            }
            else
            {
                RedScore += points;
            }
        }

        public void AddElimination(CarTeam byTeam)
        {
            if (byTeam == CarTeam.Player)
            {
                BlueEliminations++;
            }
            else
            {
                RedEliminations++;
            }
        }
    }
}
