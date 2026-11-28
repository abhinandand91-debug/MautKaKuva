using UnityEngine;

namespace MautKaKuva.Data
{
    [CreateAssetMenu(menuName = "MautKaKuva/Hazard", fileName = "Hazard")]
    public sealed class HazardData : ScriptableObject
    {
        [SerializeField] private string hazardId;
        [SerializeField] private string displayName;
        [SerializeField] private Color color = Color.red;
        [SerializeField] private float killDelay = 1f;

        public string HazardId => hazardId;
        public string DisplayName => displayName;
        public Color Color => color;
        public float KillDelay => killDelay;
    }
}
