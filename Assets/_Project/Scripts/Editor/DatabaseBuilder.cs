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
            return CreateDatabase(config, player, enemy, cameras);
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
                CreateCamera("chase_low", "Chase Low", true, new Vector3(0f, 6.5f, -11f), 1.2f, 60f)
            };
        }

        private static CameraProfileData CreateCamera(string id, string label, bool rotates, Vector3 offset, float lookHeight, float fov)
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
                SerializedUtil.SetFloat(so, "followSharpness", 8f);
                SerializedUtil.Apply(so);
            }

            return profile;
        }

        private static GameDatabase CreateDatabase(GameConfig config, CarTuningData player, CarTuningData enemy, CameraProfileData[] cameras)
        {
            GameDatabase database = AssetUtil.LoadOrCreate<GameDatabase>(ProjectPaths.Database);
            SerializedObject so = SerializedUtil.Open(database);
            SerializedUtil.SetReference(so, "config", config);
            SerializedUtil.SetReference(so, "playerTuning", player);
            SerializedUtil.SetReference(so, "enemyTuning", enemy);
            SerializedUtil.SetReference(so, "levels", AssetDatabase.LoadAssetAtPath<LevelCatalog>(ProjectPaths.LevelCatalog));
            SerializedUtil.SetReference(so, "weapons", AssetDatabase.LoadAssetAtPath<WeaponCatalog>(ProjectPaths.WeaponCatalog));
            SerializedUtil.SetReferences(so, "cameraProfiles", cameras);
            SerializedUtil.Apply(so);
            AssetUtil.Save(database);
            return database;
        }
    }
}
