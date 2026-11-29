using UnityEngine;

namespace MautKaKuva.Data
{
    [CreateAssetMenu(menuName = "MautKaKuva/Game Database", fileName = "GameDatabase")]
    public sealed class GameDatabase : ScriptableObject
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private CarTuningData playerTuning;
        [SerializeField] private CarTuningData enemyTuning;
        [SerializeField] private LevelCatalog levels;
        [SerializeField] private WeaponCatalog weapons;
        [SerializeField] private CameraProfileData[] cameraProfiles;
        [SerializeField] private AiProfileData aiEasy;
        [SerializeField] private AiProfileData aiHard;
        [SerializeField] private FootballData football;
        [SerializeField] private TeamBattleData teamBattle;
        [SerializeField] private VehicleCatalog vehicles;
        [SerializeField] private TrailCatalog trails;

        public GameConfig Config => config;
        public CarTuningData PlayerTuning => playerTuning;
        public CarTuningData EnemyTuning => enemyTuning;
        public LevelCatalog Levels => levels;
        public WeaponCatalog Weapons => weapons;
        public CameraProfileData[] CameraProfiles => cameraProfiles;
        public AiProfileData AiEasy => aiEasy;
        public AiProfileData AiHard => aiHard;
        public FootballData Football => football;
        public TeamBattleData TeamBattle => teamBattle;
        public VehicleCatalog Vehicles => vehicles;
        public TrailCatalog Trails => trails;
    }
}
