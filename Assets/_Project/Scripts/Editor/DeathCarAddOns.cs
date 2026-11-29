using UnityEditor;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class DeathCarAddOns
    {
        private const string AddOnFolder = "Assets/DeathCarAssets/Prefabs/AddOn/";
        private const string WeaponFolder = "Assets/DeathCarAssets/Prefabs/Weapons/";
        private const float TurretSize = 1.15f;

        public static GameObject Blade(Transform car, bool heavy, float frontZ, float halfWidth)
        {
            GameObject holder = new GameObject("Blade");
            holder.transform.SetParent(car, false);
            GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(AddOnFolder + (heavy ? "Ram_1" : "Spiked_Bumper_3") + ".prefab");

            if (asset == null)
            {
                return holder;
            }

            GameObject piece = (GameObject)PrefabUtility.InstantiatePrefab(asset, holder.transform);
            PrefabUtility.UnpackPrefabInstance(piece, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            Bounds bounds = BoundsOf(piece);
            float scale = halfWidth * 2f * 0.95f / Mathf.Max(0.1f, bounds.size.x);
            piece.transform.localScale = Vector3.one * scale;
            bounds = BoundsOf(piece);
            piece.transform.position += new Vector3(-bounds.center.x, 0.25f - bounds.min.y, frontZ - 0.1f - bounds.center.z);
            return holder;
        }

        public static GameObject Turret(Transform car, float roofHeight, int variant)
        {
            GameObject holder = new GameObject("Gun");
            holder.transform.SetParent(car, false);
            GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(WeaponFolder + "Weapon_" + variant + ".prefab");

            if (asset == null)
            {
                return holder;
            }

            GameObject piece = (GameObject)PrefabUtility.InstantiatePrefab(asset, holder.transform);
            PrefabUtility.UnpackPrefabInstance(piece, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            HideBullets(piece);
            Bounds bounds = BoundsOf(piece);
            float largest = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
            piece.transform.localScale = Vector3.one * (TurretSize / Mathf.Max(0.1f, largest));
            bounds = BoundsOf(piece);
            piece.transform.position += new Vector3(-bounds.center.x, roofHeight - bounds.min.y, -0.1f - bounds.center.z);
            return holder;
        }

        private static void HideBullets(GameObject piece)
        {
            foreach (Renderer renderer in piece.GetComponentsInChildren<Renderer>())
            {
                if (renderer.name.ToLowerInvariant().Contains("bullet"))
                {
                    renderer.gameObject.SetActive(false);
                }
            }
        }

        private static Bounds BoundsOf(GameObject piece)
        {
            Bounds bounds = new Bounds(piece.transform.position, Vector3.zero);
            bool first = true;

            foreach (Renderer renderer in piece.GetComponentsInChildren<Renderer>())
            {
                if (!renderer.gameObject.activeInHierarchy)
                {
                    continue;
                }

                if (first)
                {
                    bounds = renderer.bounds;
                    first = false;
                }
                else
                {
                    bounds.Encapsulate(renderer.bounds);
                }
            }

            return bounds;
        }
    }
}
