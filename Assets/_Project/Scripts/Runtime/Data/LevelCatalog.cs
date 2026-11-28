using System.Collections.Generic;
using UnityEngine;

namespace MautKaKuva.Data
{
    [CreateAssetMenu(menuName = "MautKaKuva/Level Catalog", fileName = "LevelCatalog")]
    public sealed class LevelCatalog : ScriptableObject
    {
        [SerializeField] private List<LevelData> levels = new List<LevelData>();

        public int Count => levels.Count;

        public LevelData GetLevel(int levelNumber)
        {
            int index = Mathf.Clamp(levelNumber - 1, 0, levels.Count - 1);
            return levels[index];
        }
    }
}
