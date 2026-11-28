using UnityEngine;

namespace MautKaKuva.Persistence
{
    public sealed class PlayerPrefsProgressStore : IProgressStore
    {
        private const string HighestLevelKey = "mkk.highestUnlockedLevel";

        public int HighestUnlockedLevel => PlayerPrefs.GetInt(HighestLevelKey, 1);

        public void UnlockLevel(int levelNumber)
        {
            if (levelNumber <= HighestUnlockedLevel)
            {
                return;
            }

            PlayerPrefs.SetInt(HighestLevelKey, levelNumber);
            PlayerPrefs.Save();
        }
    }
}
