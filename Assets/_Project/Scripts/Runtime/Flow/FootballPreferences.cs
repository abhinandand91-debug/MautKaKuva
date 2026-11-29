using UnityEngine;

namespace MautKaKuva.Flow
{
    public sealed class FootballPreferences
    {
        private const string TeamKey = "mkk.fb.team";
        private const string TimeKey = "mkk.fb.time";
        private const string DifficultyKey = "mkk.fb.difficulty";

        private static readonly float[] Minutes = { 2f, 3f, 5f };
        private static readonly float[] Difficulties = { 0.2f, 0.5f, 0.85f };
        private static readonly string[] DifficultyNames = { "EASY", "NORMAL", "HARD" };

        public int TeamSize { get; private set; } = 2;
        public int TimeIndex { get; private set; } = 1;
        public int DifficultyIndex { get; private set; } = 1;

        public string TeamLabel => TeamSize + " VS " + TeamSize;
        public string TimeLabel => Minutes[TimeIndex] + " MIN";
        public string DifficultyLabel => DifficultyNames[DifficultyIndex];

        public static FootballPreferences Load()
        {
            FootballPreferences preferences = new FootballPreferences();
            preferences.TeamSize = Mathf.Clamp(PlayerPrefs.GetInt(TeamKey, 2), 1, 3);
            preferences.TimeIndex = Mathf.Clamp(PlayerPrefs.GetInt(TimeKey, 1), 0, Minutes.Length - 1);
            preferences.DifficultyIndex = Mathf.Clamp(PlayerPrefs.GetInt(DifficultyKey, 1), 0, Difficulties.Length - 1);
            return preferences;
        }

        public void CycleTeam()
        {
            TeamSize = TeamSize % 3 + 1;
            Save();
        }

        public void CycleTime()
        {
            TimeIndex = (TimeIndex + 1) % Minutes.Length;
            Save();
        }

        public void CycleDifficulty()
        {
            DifficultyIndex = (DifficultyIndex + 1) % Difficulties.Length;
            Save();
        }

        public FootballOptions ToOptions()
        {
            return new FootballOptions
            {
                TeamSize = TeamSize,
                MatchSeconds = Minutes[TimeIndex] * 60f,
                Difficulty = Difficulties[DifficultyIndex]
            };
        }

        private void Save()
        {
            PlayerPrefs.SetInt(TeamKey, TeamSize);
            PlayerPrefs.SetInt(TimeKey, TimeIndex);
            PlayerPrefs.SetInt(DifficultyKey, DifficultyIndex);
            PlayerPrefs.Save();
        }
    }
}
