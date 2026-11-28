using System.Globalization;
using System.Linq;
using MautKaKuva.Data;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class CsvAssetExporter
    {
        public static void ExportAll()
        {
            AssetUtil.EnsureFolder(ProjectPaths.Csv);
            ExportWeapons();
            ExportLevels();
            AssetDatabase.Refresh();
        }

        private static string Text(float value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        private static void ExportWeapons()
        {
            CsvTable table = new CsvTable("id", "displayName", "kind", "damage", "cost", "ammo", "fireInterval", "projectileSpeed", "range", "cooldown", "duration", "speedMultiplier", "unlockLevel");
            WeaponCatalog catalog = AssetDatabase.LoadAssetAtPath<WeaponCatalog>(ProjectPaths.WeaponCatalog);

            foreach (WeaponData w in catalog.Weapons)
            {
                table.AddRow(w.WeaponId, w.DisplayName, w.Kind.ToString(), Text(w.DamagePercent), Text(w.HealthCost), w.Ammo.ToString(), Text(w.FireInterval), Text(w.ProjectileSpeed), Text(w.Range), Text(w.Cooldown), Text(w.Duration), Text(w.SpeedMultiplier), w.UnlockAtLevel.ToString());
            }

            table.Save(ProjectPaths.Csv + "/weapons.csv");
        }

        private static void ExportLevels()
        {
            CsvTable table = new CsvTable("level", "enemies", "kills", "enemyHealth", "difficulty", "boss", "bossName", "enemiesFight", "hazards", "enemyWeapons");
            LevelCatalog catalog = AssetDatabase.LoadAssetAtPath<LevelCatalog>(ProjectPaths.LevelCatalog);
            SerializedObject so = new SerializedObject(catalog);
            SerializedProperty list = so.FindProperty("levels");

            for (int i = 0; i < list.arraySize; i++)
            {
                LevelData level = (LevelData)list.GetArrayElementAtIndex(i).objectReferenceValue;
                table.AddRow(LevelRow(level));
            }

            table.Save(ProjectPaths.Csv + "/levels.csv");
        }

        private static string[] LevelRow(LevelData level)
        {
            string hazards = string.Join("|", level.Hazards.Select(h => h.HazardId));
            string weapons = string.Join("|", level.EnemyWeapons.Select(w => w.WeaponId));
            return new[]
            {
                level.LevelNumber.ToString(), level.EnemyCount.ToString(), level.KillsRequired.ToString(),
                Text(level.EnemyHealth), Text(level.Difficulty), level.IsBoss ? "1" : "0", level.BossName,
                level.EnemiesFightEachOther ? "1" : "0", hazards, weapons
            };
        }
    }
}
