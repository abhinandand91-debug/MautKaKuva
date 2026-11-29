using UnityEngine;

namespace MautKaKuva.Data
{
    [CreateAssetMenu(menuName = "MautKaKuva/Trail Catalog", fileName = "TrailCatalog")]
    public sealed class TrailCatalog : ScriptableObject
    {
        [SerializeField] private GameObject[] trails;
        [SerializeField] private string[] names;
        [SerializeField] private Color[] colors;

        public GameObject[] Trails => trails;
        public string[] Names => names;
        public Color[] Colors => colors;

        public GameObject Get(int trailIndex)
        {
            int index = trailIndex - 1;
            return trails != null && index >= 0 && index < trails.Length ? trails[index] : null;
        }
    }
}
