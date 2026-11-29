using UnityEditor;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class MaterialFactory
    {
        public static Material GetOrCreate(string name, Color color)
        {
            string path = ProjectPaths.Materials + "/" + name + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (material != null)
            {
                EnsureUrp(material);
                material.color = color;
                material.enableInstancing = true;
                return material;
            }

            AssetUtil.EnsureFolder(ProjectPaths.Materials);
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.color = color;
            material.enableInstancing = true;
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void EnsureUrp(Material material)
        {
            if (material.shader != null && material.shader.name.StartsWith("Standard"))
            {
                UrpMaterials.Convert(material);
            }
        }

        public static Material GetOrCreateTextured(string name, string texturePath, Vector2 tiling, float glossiness)
        {
            Material material = GetOrCreate(name, Color.white);
            material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            material.mainTextureScale = tiling;
            material.SetFloat("_Smoothness", glossiness);
            material.SetFloat("_Metallic", 0f);
            EditorUtility.SetDirty(material);
            return material;
        }

        public static Material GetOrCreateWithShader(string name, string shaderName, string texturePath, Color color)
        {
            Material material = GetOrCreate(name, color);
            material.shader = Shader.Find(shaderName);
            material.color = color;
            material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            EditorUtility.SetDirty(material);
            return material;
        }

        public static Material GetOrCreateTransparent(string name, Color color)
        {
            Material material = GetOrCreate(name, color);
            UrpMaterials.MakeTransparent(material);
            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
