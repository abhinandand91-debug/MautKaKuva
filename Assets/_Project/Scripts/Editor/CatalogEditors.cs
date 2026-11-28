using MautKaKuva.Data;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    [CustomEditor(typeof(LevelCatalog))]
    public sealed class LevelCatalogEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            if (GUILayout.Button("Refresh From Level Assets"))
            {
                CatalogRefresher.RefreshLevels();
            }
        }
    }

    [CustomEditor(typeof(WeaponCatalog))]
    public sealed class WeaponCatalogEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            if (GUILayout.Button("Refresh From Weapon Assets"))
            {
                CatalogRefresher.RefreshWeapons();
            }
        }
    }
}
