using MautKaKuva.Data;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class DatabaseBuilder
    {
        public static GameDatabase Build()
        {
            GameConfig config = AssetUtil.LoadOrCreate<GameConfig>(ProjectPaths.Config);
            CarTuningData player = CreateTuning(ProjectPaths.PlayerTuning, 12f, 20f, 150f);
            CarTuningData enemy = CreateTuning(ProjectPaths.EnemyTuning, 11f, 18f, 140f);
            CameraProfileData[] cameras = CreateCameras();
            return CreateDatabase(config, player, enemy, cameras, CreateAiProfiles(), CreateFootball(), CreateTeamBattle(), VehicleDatabaseBuilder.Build(), CreateTrails());
        }

        private static CarTuningData CreateTuning(string path, float speed, float acceleration, float turnRate)
        {
            bool isNew = AssetDatabase.LoadAssetAtPath<CarTuningData>(path) == null;
            CarTuningData tuning = AssetUtil.LoadOrCreate<CarTuningData>(path);

            if (isNew)
            {
                SerializedObject so = SerializedUtil.Open(tuning);
                SerializedUtil.SetFloat(so, "maxSpeed", speed);
                SerializedUtil.SetFloat(so, "acceleration", acceleration);
                SerializedUtil.SetFloat(so, "turnRate", turnRate);
                SerializedUtil.Apply(so);
            }

            return tuning;
        }

        private static CameraProfileData[] CreateCameras()
        {
            return new[]
            {
                CreateCamera("top_down", "Top Down", false, new Vector3(0f, 36f, 0f), 0f, 45f),
                CreateCamera("chase_high", "Chase High", true, new Vector3(0f, 15f, -13f), 0f, 55f),
                CreateCamera("chase_low", "Chase Low", true, new Vector3(0f, 6.5f, -11f), 1.2f, 60f),
                CreateCamera("chase_close", "Chase Close", true, new Vector3(0f, 3.6f, -7.5f), 1f, 64f),
                CreateCamera("hood_cam", "Hood Cam", true, new Vector3(0f, 2.0f, -0.6f), 10f, 80f, false, true)
            };
        }

        public static CameraProfileData[] CreateFootballCameras()
        {
            return new[]
            {
                CreateCamera("ball_cam", "Ball Cam", false, new Vector3(0f, 10f, -16f), 0f, 62f, true),
                CreateCamera("chase_high", "Chase High", true, new Vector3(0f, 15f, -13f), 0f, 55f),
                CreateCamera("top_down", "Top Down", false, new Vector3(0f, 36f, 0f), 0f, 45f),
                CreateCamera("chase_close", "Chase Close", true, new Vector3(0f, 3.6f, -7.5f), 1f, 64f),
                CreateCamera("hood_cam", "Hood Cam", true, new Vector3(0f, 2.0f, -0.6f), 10f, 80f, false, true)
            };
        }

        private static CameraProfileData CreateCamera(string id, string label, bool rotates, Vector3 offset, float lookHeight, float fov, bool ballCam = false, bool firstPerson = false)
        {
            string path = ProjectPaths.Cameras + "/" + id + ".asset";
            bool isNew = AssetDatabase.LoadAssetAtPath<CameraProfileData>(path) == null;
            CameraProfileData profile = AssetUtil.LoadOrCreate<CameraProfileData>(path);

            if (isNew)
            {
                SerializedObject so = SerializedUtil.Open(profile);
                SerializedUtil.SetString(so, "displayName", label);
                SerializedUtil.SetBool(so, "rotatesWithCar", rotates);
                SerializedUtil.SetVector3(so, "offset", offset);
                SerializedUtil.SetFloat(so, "lookHeight", lookHeight);
                SerializedUtil.SetFloat(so, "fieldOfView", fov);
                SerializedUtil.SetFloat(so, "followSharpness", firstPerson ? 60f : (ballCam ? 5f : 8f));
                SerializedUtil.SetBool(so, "ballCam", ballCam);
                SerializedUtil.SetBool(so, "firstPerson", firstPerson);
                SerializedUtil.Apply(so);
            }

            return profile;
        }

        private static TrailCatalog CreateTrails()
        {
            string[] names = { "Fire", "Ice", "Electric", "Water", "Nature", "Earth", "Cosmos", "Void", "Dark", "Sound" };
            Color[] colors =
            {
                new Color(1f, 0.5f, 0.1f), new Color(0.5f, 0.9f, 1f), new Color(1f, 0.95f, 0.3f), new Color(0.2f, 0.5f, 1f), new Color(0.35f, 0.85f, 0.3f),
                new Color(0.6f, 0.4f, 0.2f), new Color(0.6f, 0.35f, 0.95f), new Color(0.9f, 0.3f, 0.8f), new Color(0.4f, 0.4f, 0.45f), new Color(0.95f, 0.95f, 0.95f)
            };
            Object[] prefabs = new Object[names.Length];

            for (int i = 0; i < names.Length; i++)
            {
                prefabs[i] = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Vefects/Trails VFX URP/VFX/Particles/VFX_Trail_" + names[i] + ".prefab");
            }

            TrailCatalog catalog = AssetUtil.LoadOrCreate<TrailCatalog>(ProjectPaths.Data + "/TrailCatalog.asset");
            SerializedObject so = SerializedUtil.Open(catalog);
            SerializedUtil.SetReferences(so, "trails", prefabs);
            SerializedProperty nameArray = so.FindProperty("names");
            SerializedProperty colorArray = so.FindProperty("colors");
            nameArray.arraySize = names.Length;
            colorArray.arraySize = colors.Length;

            for (int i = 0; i < names.Length; i++)
            {
                nameArray.GetArrayElementAtIndex(i).stringValue = names[i].ToUpperInvariant();
                colorArray.GetArrayElementAtIndex(i).colorValue = colors[i];
            }

            SerializedUtil.Apply(so);
            AssetUtil.Save(catalog);
            return catalog;
        }

        private static TeamBattleData CreateTeamBattle()
        {
            TeamBattleData data = AssetUtil.LoadOrCreate<TeamBattleData>(ProjectPaths.TeamBattle);
            SerializedObject so = SerializedUtil.Open(data);
            SerializedUtil.SetReference(so, "weapon", AssetDatabase.LoadAssetAtPath<WeaponData>(ProjectPaths.TeamBattleWeapon));
            SerializedUtil.Apply(so);
            AssetUtil.Save(data);
            return data;
        }

        private static FootballData CreateFootball()
        {
            bool isNew = AssetDatabase.LoadAssetAtPath<CarTuningData>(ProjectPaths.FootballCarTuning) == null;
            CarTuningData tuning = AssetUtil.LoadOrCreate<CarTuningData>(ProjectPaths.FootballCarTuning);

            if (isNew)
            {
                SerializedObject tuningSo = SerializedUtil.Open(tuning);
                SerializedUtil.SetFloat(tuningSo, "maxSpeed", 15f);
                SerializedUtil.SetFloat(tuningSo, "acceleration", 26f);
                SerializedUtil.SetFloat(tuningSo, "turnRate", 170f);
                SerializedUtil.SetFloat(tuningSo, "mass", 1.2f);
                SerializedUtil.SetFloat(tuningSo, "grip", 8f);
                SerializedUtil.Apply(tuningSo);
                AssetUtil.Save(tuning);
            }

            FootballData football = AssetUtil.LoadOrCreate<FootballData>(ProjectPaths.Football);
            SerializedObject so = SerializedUtil.Open(football);
            SerializedUtil.SetReference(so, "carTuning", tuning);
            SerializedUtil.Apply(so);
            AssetUtil.Save(football);
            return football;
        }

        private static AiProfileData[] CreateAiProfiles()
        {
            AiProfileData easy = AssetUtil.LoadOrCreate<AiProfileData>(ProjectPaths.AiEasy);
            bool hardIsNew = AssetDatabase.LoadAssetAtPath<AiProfileData>(ProjectPaths.AiHard) == null;
            AiProfileData hard = AssetUtil.LoadOrCreate<AiProfileData>(ProjectPaths.AiHard);

            if (hardIsNew)
            {
                ApplyHardAi(hard);
            }

            return new[] { easy, hard };
        }

        private static void ApplyHardAi(AiProfileData hard)
        {
            SerializedObject so = SerializedUtil.Open(hard);
            SerializedUtil.SetFloat(so, "reactionSeconds", 0.15f);
            SerializedUtil.SetFloat(so, "aimErrorDegrees", 3f);
            SerializedUtil.SetFloat(so, "aggression", 0.9f);
            SerializedUtil.SetFloat(so, "courage", 0.12f);
            SerializedUtil.SetFloat(so, "attackSeconds", 3f);
            SerializedUtil.SetFloat(so, "restSeconds", 1.2f);
            SerializedUtil.SetFloat(so, "preferredRange", 8f);
            SerializedUtil.SetFloat(so, "steerRate", 7f);
            SerializedUtil.SetFloat(so, "wobble", 0.15f);
            SerializedUtil.SetFloat(so, "towWillingness", 0.9f);
            SerializedUtil.Apply(so);
            AssetUtil.Save(hard);
        }

        private static GameDatabase CreateDatabase(GameConfig config, CarTuningData player, CarTuningData enemy, CameraProfileData[] cameras, AiProfileData[] ai, FootballData football, TeamBattleData teamBattle, VehicleCatalog vehicles, TrailCatalog trails)
        {
            GameDatabase database = AssetUtil.LoadOrCreate<GameDatabase>(ProjectPaths.Database);
            SerializedObject so = SerializedUtil.Open(database);
            SerializedUtil.SetReference(so, "config", config);
            SerializedUtil.SetReference(so, "playerTuning", player);
            SerializedUtil.SetReference(so, "enemyTuning", enemy);
            SerializedUtil.SetReference(so, "levels", AssetDatabase.LoadAssetAtPath<LevelCatalog>(ProjectPaths.LevelCatalog));
            SerializedUtil.SetReference(so, "weapons", AssetDatabase.LoadAssetAtPath<WeaponCatalog>(ProjectPaths.WeaponCatalog));
            SerializedUtil.SetReferences(so, "cameraProfiles", cameras);
            SerializedUtil.SetReference(so, "aiEasy", ai[0]);
            SerializedUtil.SetReference(so, "aiHard", ai[1]);
            SerializedUtil.SetReference(so, "football", football);
            SerializedUtil.SetReference(so, "teamBattle", teamBattle);
            SerializedUtil.SetReference(so, "vehicles", vehicles);
            SerializedUtil.SetReference(so, "trails", trails);
            SerializedUtil.Apply(so);
            AssetUtil.Save(database);
            return database;
        }
    }
}
