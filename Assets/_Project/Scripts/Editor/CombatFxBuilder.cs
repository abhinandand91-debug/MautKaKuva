using UnityEditor;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class CombatFxBuilder
    {
        private const string Folder = ProjectPaths.Root + "/Resources";
        private const string MaterialPath = Folder + "/CombatFxParticle.mat";

        public static void Build()
        {
            AssetUtil.EnsureFolder(Folder);
            Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);

            if (material == null)
            {
                material = new Material(Shader.Find("Sprites/Default"));
                AssetDatabase.CreateAsset(material, MaterialPath);
            }

            material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(ProjectPaths.CircleSprite);
            EditorUtility.SetDirty(material);
            AssetDatabase.SaveAssets();
        }
    }
}
