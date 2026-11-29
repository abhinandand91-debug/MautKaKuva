using GraphicsTier = MautKaKuva.Quality.GraphicsTier;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MautKaKuva.EditorTools
{
    public static class UrpSetup
    {
        private const string Folder = ProjectPaths.Root + "/Settings";
        private const string RendererPath = Folder + "/MautRenderer.asset";

        public static UniversalRenderPipelineAsset Apply()
        {
            AssetUtil.EnsureFolder(Folder);
            UniversalRendererData renderer = LoadOrCreateRenderer();
            UniversalRenderPipelineAsset low = Tier(renderer, GraphicsTier.Low);
            UniversalRenderPipelineAsset medium = Tier(renderer, GraphicsTier.Medium);
            UniversalRenderPipelineAsset high = Tier(renderer, GraphicsTier.High);
            GraphicsSettings.defaultRenderPipeline = medium;
            AssignToQualityLevels(low, medium, high);
            AssetDatabase.SaveAssets();
            return medium;
        }

        private static UniversalRendererData LoadOrCreateRenderer()
        {
            UniversalRendererData renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);

            if (renderer == null)
            {
                renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(renderer, RendererPath);
            }

            return renderer;
        }

        private static UniversalRenderPipelineAsset Tier(UniversalRendererData renderer, GraphicsTier tier)
        {
            string path = Folder + "/" + (tier == GraphicsTier.Medium ? "MautURP" : "MautURP_" + tier) + ".asset";
            UniversalRenderPipelineAsset asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);

            if (asset == null)
            {
                asset = UniversalRenderPipelineAsset.Create(renderer);
                AssetDatabase.CreateAsset(asset, path);
            }

            Tune(asset, tier);
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static void Tune(UniversalRenderPipelineAsset asset, GraphicsTier tier)
        {
            SerializedObject so = new SerializedObject(asset);
            bool low = tier == GraphicsTier.Low;
            bool high = tier == GraphicsTier.High;
            Set(so, "m_SupportsHDR", 0);
            Set(so, "m_MSAA", low ? 1 : 2);
            Set(so, "m_RenderScale", low ? 0.8f : (high ? 1f : 0.9f));
            Set(so, "m_RequireDepthTexture", high ? 1 : 0);
            Set(so, "m_RequireOpaqueTexture", high ? 1 : 0);
            Set(so, "m_MainLightShadowsSupported", low ? 0 : 1);
            Set(so, "m_MainLightShadowmapResolution", high ? 2048 : 1024);
            Set(so, "m_ShadowDistance", high ? 55f : 40f);
            Set(so, "m_ShadowCascadeCount", 1);
            Set(so, "m_SoftShadowsSupported", high ? 1 : 0);
            Set(so, "m_AdditionalLightsRenderingMode", 0);
            Set(so, "m_SupportsLightCookies", 0);
            Set(so, "m_UseSRPBatcher", 1);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Set(SerializedObject so, string field, float value)
        {
            SerializedProperty property = so.FindProperty(field);

            if (property == null)
            {
                Debug.LogWarning("URP asset field not found: " + field);
                return;
            }

            if (property.propertyType == SerializedPropertyType.Float)
            {
                property.floatValue = value;
            }
            else if (property.propertyType == SerializedPropertyType.Boolean)
            {
                property.boolValue = value > 0f;
            }
            else
            {
                property.intValue = Mathf.RoundToInt(value);
            }
        }

        private static void AssignToQualityLevels(RenderPipelineAsset low, RenderPipelineAsset medium, RenderPipelineAsset high)
        {
            int original = QualitySettings.GetQualityLevel();

            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = i <= 1 ? low : (i <= 3 ? medium : high);
            }

            QualitySettings.SetQualityLevel(original, false);
        }
    }
}
