using UnityEngine;

namespace MautKaKuva.Data
{
    [CreateAssetMenu(menuName = "MautKaKuva/Level", fileName = "Level")]
    public sealed class LevelData : ScriptableObject
    {
        [SerializeField] private int levelNumber = 1;
        [SerializeField] private int enemyCount = 1;
        [SerializeField] private int killsRequired = 1;
        [SerializeField] private float enemyHealth = 100f;
        [SerializeField, Range(0f, 1f)] private float difficulty = 0.5f;
        [SerializeField] private bool isBoss;
        [SerializeField] private string bossName;
        [SerializeField] private bool enemiesFightEachOther = true;
        [SerializeField] private HazardData[] hazards;
        [SerializeField] private WeaponData[] enemyWeapons;

        public int LevelNumber => levelNumber;
        public int EnemyCount => enemyCount;
        public int KillsRequired => killsRequired;
        public float EnemyHealth => enemyHealth;
        public float Difficulty => difficulty;
        public bool IsBoss => isBoss;
        public string BossName => bossName;
        public bool EnemiesFightEachOther => enemiesFightEachOther;
        public HazardData[] Hazards => hazards;
        public WeaponData[] EnemyWeapons => enemyWeapons;
    }
}
