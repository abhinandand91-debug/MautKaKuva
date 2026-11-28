using MautKaKuva.Data;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class CsvAssetImporter
    {
        public static void ImportAll()
        {
            WriteDefaultCsvIfMissing();
            ImportHazards();
            ImportWeapons();
            ImportLevels();
            CatalogRefresher.RefreshAll();
            AssetDatabase.SaveAssets();
        }

        public static void WriteDefaultCsvIfMissing()
        {
            AssetUtil.EnsureFolder(ProjectPaths.Csv);
            WriteIfMissing("weapons.csv", DefaultDataTables.Weapons());
            WriteIfMissing("hazards.csv", DefaultDataTables.Hazards());
            WriteIfMissing("levels.csv", DefaultDataTables.Levels());
            AssetDatabase.Refresh();
        }

        public static T LoadById<T>(string folder, string id) where T : Object
        {
            return AssetDatabase.LoadAssetAtPath<T>(folder + "/" + id + ".asset");
        }

        private static void WriteIfMissing(string fileName, CsvTable table)
        {
            string path = ProjectPaths.Csv + "/" + fileName;

            if (!File.Exists(path))
            {
                table.Save(path);
            }
        }

        private static CsvTable Load(string fileName)
        {
            return CsvTable.Load(ProjectPaths.Csv + "/" + fileName);
        }

        private static void ImportHazards()
        {
            CsvTable table = Load("hazards.csv");

            foreach (string[] row in table.Rows)
            {
                string id = table.Get(row, "id");
                HazardData asset = AssetUtil.LoadOrCreate<HazardData>(ProjectPaths.Hazards + "/" + id + ".asset");
                SerializedObject so = SerializedUtil.Open(asset);
                SerializedUtil.SetString(so, "hazardId", id);
                SerializedUtil.SetString(so, "displayName", table.Get(row, "displayName"));
                SerializedUtil.SetColor(so, "color", ParseColor(table.Get(row, "color")));
                SerializedUtil.SetFloat(so, "killDelay", table.GetFloat(row, "killDelay"));
                SerializedUtil.Apply(so);
            }
        }

        private static Color ParseColor(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out Color color);
            return color;
        }

        private static void ImportWeapons()
        {
            CsvTable table = Load("weapons.csv");

            foreach (string[] row in table.Rows)
            {
                string id = table.Get(row, "id");
                WeaponData asset = AssetUtil.LoadOrCreate<WeaponData>(ProjectPaths.Weapons + "/" + id + ".asset");
                ApplyWeaponRow(asset, table, row, id);
            }
        }

        private static void ApplyWeaponRow(WeaponData asset, CsvTable table, string[] row, string id)
        {
            SerializedObject so = SerializedUtil.Open(asset);
            SerializedUtil.SetString(so, "weaponId", id);
            SerializedUtil.SetString(so, "displayName", table.Get(row, "displayName"));
            SerializedUtil.SetEnum(so, "kind", (int)System.Enum.Parse(typeof(WeaponKind), table.Get(row, "kind")));
            SerializedUtil.SetFloat(so, "damagePercent", table.GetFloat(row, "damage"));
            SerializedUtil.SetFloat(so, "healthCost", table.GetFloat(row, "cost"));
            SerializedUtil.SetInt(so, "unlockAtLevel", table.GetInt(row, "unlockLevel"));
            SerializedUtil.SetInt(so, "ammo", table.GetInt(row, "ammo"));
            SerializedUtil.SetFloat(so, "fireInterval", table.GetFloat(row, "fireInterval"));
            SerializedUtil.SetFloat(so, "projectileSpeed", table.GetFloat(row, "projectileSpeed"));
            SerializedUtil.SetFloat(so, "range", table.GetFloat(row, "range"));
            SerializedUtil.SetFloat(so, "cooldown", table.GetFloat(row, "cooldown"));
            SerializedUtil.SetFloat(so, "duration", table.GetFloat(row, "duration"));
            SerializedUtil.SetFloat(so, "speedMultiplier", table.GetFloat(row, "speedMultiplier"));
            SerializedUtil.Apply(so);
        }

        private static void ImportLevels()
        {
            CsvTable table = Load("levels.csv");

            foreach (string[] row in table.Rows)
            {
                int number = table.GetInt(row, "level");
                string path = ProjectPaths.Levels + "/Level_" + number.ToString("00") + ".asset";
                LevelData asset = AssetUtil.LoadOrCreate<LevelData>(path);
                ApplyLevelRow(asset, table, row);
            }
        }

        private static void ApplyLevelRow(LevelData asset, CsvTable table, string[] row)
        {
            SerializedObject so = SerializedUtil.Open(asset);
            SerializedUtil.SetInt(so, "levelNumber", table.GetInt(row, "level"));
            SerializedUtil.SetInt(so, "enemyCount", table.GetInt(row, "enemies"));
            SerializedUtil.SetInt(so, "killsRequired", table.GetInt(row, "kills"));
            SerializedUtil.SetFloat(so, "enemyHealth", table.GetFloat(row, "enemyHealth"));
            SerializedUtil.SetFloat(so, "difficulty", table.GetFloat(row, "difficulty"));
            SerializedUtil.SetBool(so, "isBoss", table.GetBool(row, "boss"));
            SerializedUtil.SetString(so, "bossName", table.Get(row, "bossName"));
            SerializedUtil.SetBool(so, "enemiesFightEachOther", table.GetBool(row, "enemiesFight"));
            SerializedUtil.SetReferences(so, "hazards", LoadList<HazardData>(ProjectPaths.Hazards, table.Get(row, "hazards")));
            SerializedUtil.SetReferences(so, "enemyWeapons", LoadList<WeaponData>(ProjectPaths.Weapons, table.Get(row, "enemyWeapons")));
            SerializedUtil.Apply(so);
        }

        private static Object[] LoadList<T>(string folder, string ids) where T : Object
        {
            List<Object> result = new List<Object>();

            foreach (string id in ids.Split('|'))
            {
                T asset = LoadById<T>(folder, id.Trim());

                if (asset != null)
                {
                    result.Add(asset);
                }
            }

            return result.ToArray();
        }
    }
}
