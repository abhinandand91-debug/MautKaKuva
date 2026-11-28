using System.Collections.Generic;
using System.Linq;
using MautKaKuva.Data;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class CatalogRefresher
    {
        public static void RefreshAll()
        {
            RefreshWeapons();
            RefreshLevels();
        }

        public static void RefreshWeapons()
        {
            WeaponCatalog catalog = AssetUtil.LoadOrCreate<WeaponCatalog>(ProjectPaths.WeaponCatalog);
            List<WeaponData> weapons = FindAll<WeaponData>(ProjectPaths.Weapons);
            weapons = weapons.OrderBy(w => w.UnlockAtLevel).ThenBy(w => w.HealthCost).ToList();
            Assign(catalog, "weapons", weapons.ToArray());
        }

        public static void RefreshLevels()
        {
            LevelCatalog catalog = AssetUtil.LoadOrCreate<LevelCatalog>(ProjectPaths.LevelCatalog);
            List<LevelData> levels = FindAll<LevelData>(ProjectPaths.Levels);
            levels = levels.OrderBy(l => l.LevelNumber).ToList();
            Assign(catalog, "levels", levels.ToArray());
        }

        private static void Assign(Object catalog, string field, Object[] items)
        {
            SerializedObject so = SerializedUtil.Open(catalog);
            SerializedUtil.SetReferences(so, field, items);
            SerializedUtil.Apply(so);
            AssetUtil.Save(catalog);
        }

        private static List<T> FindAll<T>(string folder) where T : Object
        {
            List<T> result = new List<T>();
            string[] guids = AssetDatabase.FindAssets("t:" + typeof(T).Name, new[] { folder });

            foreach (string guid in guids)
            {
                result.Add(AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)));
            }

            return result;
        }
    }
}
