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
                material.color = color;
                return material;
            }

            AssetUtil.EnsureFolder(ProjectPaths.Materials);
            material = new Material(Shader.Find("Standard"));
            material.color = color;
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        public static Material GetOrCreateTransparent(string name, Color color)
        {
            Material material = GetOrCreate(name, color);
            material.SetFloat("_Mode", 3f);
            material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.SetInt("_ZWrite", 0);
            material.EnableKeyword("_ALPHABLEND_ON");
            material.renderQueue = 3000;
            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
