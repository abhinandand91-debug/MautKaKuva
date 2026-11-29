using System.Collections.Generic;
using MautKaKuva.Data;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class FootballState
    {
        public CountdownTimer PhaseTimer;

        public FootballData Data { get; }
        public BallState Ball { get; }
        public List<BoostPadState> Pads { get; } = new List<BoostPadState>();
        public FootballPhase Phase { get; set; } = FootballPhase.Countdown;
        public float ClockRemaining { get; set; }
        public float OvertimeElapsed { get; set; }
        public bool Overtime { get; set; }
        public bool EndAfterPause { get; set; }
        public bool CountdownAnnounced { get; set; }
        public CarTeam LastScorerTeam { get; set; }
        public int BlueScore { get; set; }
        public int OrangeScore { get; set; }

        public FootballState(FootballData data, float matchSeconds)
        {
            Data = data;
            Ball = new BallState(data.BallRadius, data.BallMass);
            ClockRemaining = matchSeconds;
            PhaseTimer.Start(data.CountdownSeconds);
        }

        public static Vector2 GoalAxis(CarTeam defendingTeam)
        {
            return defendingTeam == CarTeam.Player ? Vector2.down : Vector2.up;
        }

        public Vector2 GoalCenter(CarTeam defendingTeam, float arenaRadius)
        {
            return GoalAxis(defendingTeam) * arenaRadius;
        }

        public int ScoreOf(CarTeam team)
        {
            return team == CarTeam.Player ? BlueScore : OrangeScore;
        }

        public bool IsPlayable => Phase == FootballPhase.Playing;
    }
}
