using MautKaKuva.Presentation;
using UnityEngine;

namespace MautKaKuva.Data
{
    [CreateAssetMenu(menuName = "MautKaKuva/Vehicle", fileName = "Vehicle")]
    public sealed class VehicleData : ScriptableObject
    {
        [SerializeField] private string vehicleId = "buggy";
        [SerializeField] private string displayName = "Street Buggy";
        [SerializeField] private VehicleKind kind;
        [SerializeField, TextArea] private string description;
        [SerializeField] private CarTuningData tuning;
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private int price;
        [SerializeField] private int upgradeCostScale = 100;
        [SerializeField] private Color accent = new Color(0.2f, 0.5f, 1f);
        [SerializeField] private CarView viewPrefab;
        [SerializeField] private GameObject previewPrefab;
        [SerializeField] private GameObject modelPrefab;

        public string VehicleId => vehicleId;
        public string DisplayName => displayName;
        public VehicleKind Kind => kind;
        public string Description => description;
        public CarTuningData Tuning => tuning;
        public float MaxHealth => maxHealth;
        public int Price => price;
        public int UpgradeCostScale => upgradeCostScale;
        public Color Accent => accent;
        public CarView ViewPrefab => viewPrefab;
        public GameObject PreviewPrefab => previewPrefab;
        public GameObject ModelPrefab => modelPrefab;
    }
}
