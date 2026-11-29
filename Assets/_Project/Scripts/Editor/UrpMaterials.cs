using UnityEditor;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class UrpMaterials
    {
        private const string LitShader = "Universal Render Pipeline/Lit";
        private const string VefectsFolder = "Assets/Vefects";

        public static void Audit()
        {
            System.Collections.Generic.Dictionary<string, int> counts = new System.Collections.Generic.Dictionary<string, int>();
            string offenders = string.Empty;

            foreach (string guid in AssetDatabase.FindAssets("t:Material", new[] { "Assets" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
                string shader = material != null && material.shader != null ? material.shader.name : "NONE";
                counts[shader] = counts.ContainsKey(shader) ? counts[shader] + 1 : 1;

                if (!shader.StartsWith("Universal") && !shader.StartsWith("Sprites") && !shader.StartsWith("Unlit") && !shader.StartsWith("Shader Graphs") && !shader.StartsWith("Vefects") && !path.StartsWith(VefectsFolder))
                {
                    offenders += "\n  " + shader + "  <-  " + path;
                }
            }

            string summary = "MATERIAL SHADERS";

            foreach (System.Collections.Generic.KeyValuePair<string, int> pair in counts)
            {
                summary += "\n  " + pair.Value + "  " + pair.Key;
            }

            Debug.Log(summary + "\nOFFENDERS" + offenders);
        }

        public static int ConvertAll()
        {
            int converted = RepairBroken();

            foreach (string guid in AssetDatabase.FindAssets("t:Material", new[] { "Assets" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);

                if (path.StartsWith(VefectsFolder))
                {
                    continue;
                }

                Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

                if (material != null && material.shader != null && material.shader.name.StartsWith("Standard"))
                {
                    Convert(material);
                    converted++;
                }
            }

            AssetDatabase.SaveAssets();
            return converted;
        }

        private static int RepairBroken()
        {
            int repaired = 0;

            foreach (string guid in AssetDatabase.FindAssets("t:Material", new[] { "Assets" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

                if (material == null || material.shader == null || !material.shader.name.StartsWith("Hidden/InternalError") || path.StartsWith(VefectsFolder))
                {
                    continue;
                }

                RepairOne(material);
                repaired++;
            }

            return repaired;
        }

        private static void RepairOne(Material material)
        {
            Color color = material.HasProperty("_BaseColor") ? material.GetColor("_BaseColor") : Color.white;
            Texture map = material.HasProperty("_BaseColorMap") ? material.GetTexture("_BaseColorMap") : null;
            Texture normal = material.HasProperty("_NormalMap") ? material.GetTexture("_NormalMap") : null;
            float metallic = material.HasProperty("_Metallic") ? material.GetFloat("_Metallic") : 0f;
            float smoothness = material.HasProperty("_Smoothness") ? material.GetFloat("_Smoothness") : 0.3f;
            Color emissive = material.HasProperty("_EmissiveColor") ? material.GetColor("_EmissiveColor") : Color.black;
            material.shader = Shader.Find(LitShader);
            material.SetColor("_BaseColor", color);
            material.SetTexture("_BaseMap", map);
            material.SetTexture("_BumpMap", normal);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);
            material.enableInstancing = true;

            if (normal != null)
            {
                material.EnableKeyword("_NORMALMAP");
            }

            if (emissive.maxColorComponent > 0.01f)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emissive);
            }

            EditorUtility.SetDirty(material);
        }

        public static void Convert(Material material)
        {
            Color color = material.GetColor("_Color");
            Texture main = material.GetTexture("_MainTex");
            Vector2 scale = material.GetTextureScale("_MainTex");
            Vector2 offset = material.GetTextureOffset("_MainTex");
            float metallic = material.HasProperty("_Metallic") ? material.GetFloat("_Metallic") : 0f;
            float smoothness = material.GetFloat("_Glossiness");
            Texture bump = material.GetTexture("_BumpMap");
            float bumpScale = material.GetFloat("_BumpScale");
            bool emission = material.IsKeywordEnabled("_EMISSION");
            Color emissionColor = material.GetColor("_EmissionColor");
            Texture emissionMap = material.GetTexture("_EmissionMap");
            float mode = material.GetFloat("_Mode");
            float cutoff = material.GetFloat("_Cutoff");
            material.shader = Shader.Find(LitShader);
            material.SetColor("_BaseColor", color);
            material.SetTexture("_BaseMap", main);
            material.SetTextureScale("_BaseMap", scale);
            material.SetTextureOffset("_BaseMap", offset);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);
            ApplyNormal(material, bump, bumpScale);
            ApplyEmission(material, emission, emissionColor, emissionMap);
            ApplySurface(material, mode, cutoff);
            material.enableInstancing = true;
            EditorUtility.SetDirty(material);
        }

        public static void MakeTransparent(Material material)
        {
            ApplySurface(material, 3f, 0.5f);
        }

        private static void ApplyNormal(Material material, Texture bump, float bumpScale)
        {
            material.SetTexture("_BumpMap", bump);
            material.SetFloat("_BumpScale", bumpScale);

            if (bump != null)
            {
                material.EnableKeyword("_NORMALMAP");
            }
        }

        private static void ApplyEmission(Material material, bool emission, Color color, Texture map)
        {
            if (!emission)
            {
                material.DisableKeyword("_EMISSION");
                return;
            }

            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color);
            material.SetTexture("_EmissionMap", map);
        }

        private static void ApplySurface(Material material, float mode, float cutoff)
        {
            bool cutout = mode == 1f;
            bool transparent = mode >= 2f;
            material.SetFloat("_Surface", transparent ? 1f : 0f);
            material.SetFloat("_AlphaClip", cutout ? 1f : 0f);
            material.SetFloat("_Cutoff", cutoff);
            SetKeyword(material, "_ALPHATEST_ON", cutout);
            SetKeyword(material, "_SURFACE_TYPE_TRANSPARENT", transparent);

            if (transparent)
            {
                material.SetFloat("_Blend", 0f);
                material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                material.SetFloat("_ZWrite", 0f);
                material.SetOverrideTag("RenderType", "Transparent");
                material.renderQueue = 3000;
                return;
            }

            material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.One);
            material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.Zero);
            material.SetFloat("_ZWrite", 1f);
            material.SetOverrideTag("RenderType", cutout ? "TransparentCutout" : "Opaque");
            material.renderQueue = cutout ? 2450 : -1;
        }

        private static void SetKeyword(Material material, string keyword, bool enabled)
        {
            if (enabled)
            {
                material.EnableKeyword(keyword);
            }
            else
            {
                material.DisableKeyword(keyword);
            }
        }
    }
}
