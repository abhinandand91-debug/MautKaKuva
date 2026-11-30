using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace MautKaKuva.EditorTools
{
    public static class LookPass
    {
        public const string ThirdParty = "Assets/ThirdParty";
        public const string MaterialFolder = ThirdParty + "/Materials";
        private const string SandFolder = ThirdParty + "/AmbientCG/Ground080/Ground080_1K-JPG_";
        private const string ConcreteFolder = ThirdParty + "/AmbientCG/Concrete034/Concrete034_1K-JPG_";
        private const string SkyTexture = ThirdParty + "/PolyHaven/venice_sunset_1k.hdr";
        private const string SkyMaterialPath = ProjectPaths.Root + "/Art/VeniceSunset.mat";

        public static readonly Color SunColor = new Color(1f, 0.72f, 0.47f);
        public static readonly Color FogColor = new Color(0.93f, 0.66f, 0.45f);

        public static void Prepare()
        {
            AssetUtil.EnsureFolder(MaterialFolder);
            ConfigureTexture(SandFolder + "Color.jpg", false, false);
            ConfigureTexture(SandFolder + "NormalGL.jpg", true, false);
            ConfigureTexture(ConcreteFolder + "Color.jpg", false, false);
            ConfigureTexture(ConcreteFolder + "NormalGL.jpg", true, false);
            ConfigureSkyTexture();
            RemapKenneyMaterials();
            BuildSurfaceMaterials();
            BuildSkyMaterial();
            BuildHazeMaterial();
            AssetDatabase.SaveAssets();
        }

        public static Material Sand
        {
            get { return AssetDatabase.LoadAssetAtPath<Material>(MaterialFolder + "/Look_Sand.mat"); }
        }

        public static Material Concrete
        {
            get { return AssetDatabase.LoadAssetAtPath<Material>(MaterialFolder + "/Look_Concrete.mat"); }
        }

        public static Material Haze
        {
            get { return AssetDatabase.LoadAssetAtPath<Material>(MaterialFolder + "/Look_Haze.mat"); }
        }

        public static Material Sky
        {
            get { return AssetDatabase.LoadAssetAtPath<Material>(SkyMaterialPath); }
        }

        public static void ApplyLighting(Light sun)
        {
            sun.color = SunColor;
            sun.intensity = 1.35f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.8f;
            sun.transform.rotation = Quaternion.Euler(26f, -125f, 0f);
            Material sky = Sky;

            if (sky != null)
            {
                RenderSettings.skybox = sky;
            }

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.52f, 0.6f, 0.82f);
            RenderSettings.ambientEquatorColor = new Color(0.95f, 0.66f, 0.46f);
            RenderSettings.ambientGroundColor = new Color(0.34f, 0.27f, 0.24f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = FogColor;
            RenderSettings.fogStartDistance = 70f;
            RenderSettings.fogEndDistance = 230f;
        }

        private static void ConfigureTexture(string path, bool normalMap, bool srgbOff)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;

            if (importer == null)
            {
                return;
            }

            importer.textureType = normalMap ? TextureImporterType.NormalMap : TextureImporterType.Default;
            importer.sRGBTexture = !normalMap && !srgbOff;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.mipmapEnabled = true;
            importer.anisoLevel = 4;
            importer.maxTextureSize = 1024;
            importer.SaveAndReimport();
        }

        private static void ConfigureSkyTexture()
        {
            TextureImporter importer = AssetImporter.GetAtPath(SkyTexture) as TextureImporter;

            if (importer == null)
            {
                return;
            }

            importer.textureShape = TextureImporterShape.Texture2D;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.mipmapEnabled = false;
            importer.maxTextureSize = 1024;
            importer.SaveAndReimport();
        }

        private static void BuildSurfaceMaterials()
        {
            MakeSurface("Look_Sand", SandFolder, new Color(1f, 0.93f, 0.82f), new Vector2(12f, 12f), 0.12f);
            MakeSurface("Look_Concrete", ConcreteFolder, new Color(0.95f, 0.82f, 0.68f), new Vector2(1.5f, 1f), 0.18f);
        }

        private static void MakeSurface(string name, string texturePrefix, Color tint, Vector2 tiling, float smoothness)
        {
            string path = MaterialFolder + "/" + name + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, path);
            }

            Texture2D color = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePrefix + "Color.jpg");
            Texture2D normal = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePrefix + "NormalGL.jpg");
            material.SetColor("_BaseColor", tint);
            material.SetTexture("_BaseMap", color);
            material.SetTextureScale("_BaseMap", tiling);
            material.SetTexture("_BumpMap", normal);
            material.SetTextureScale("_BumpMap", tiling);
            material.SetFloat("_BumpScale", 0.8f);
            material.EnableKeyword("_NORMALMAP");
            material.SetFloat("_Smoothness", smoothness);
            material.SetFloat("_Metallic", 0f);
            material.enableInstancing = true;
            EditorUtility.SetDirty(material);
        }

        private static void BuildHazeMaterial()
        {
            string texturePath = ProjectPaths.Root + "/Art/HorizonHaze.png";
            Texture2D gradient = new Texture2D(4, 64, TextureFormat.RGBA32, false);

            for (int y = 0; y < 64; y++)
            {
                float t = y / 63f;
                float alpha = t < 0.22f ? 1f : Mathf.Clamp01(1f - (t - 0.22f) / 0.38f);
                Color color = Color.Lerp(FogColor, new Color(1f, 0.82f, 0.62f), t);
                color.a = alpha * 0.92f;

                for (int x = 0; x < 4; x++)
                {
                    gradient.SetPixel(x, y, color);
                }
            }

            System.IO.File.WriteAllBytes(texturePath, gradient.EncodeToPNG());
            Object.DestroyImmediate(gradient);
            AssetDatabase.ImportAsset(texturePath, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(texturePath) as TextureImporter;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
            string path = MaterialFolder + "/Look_Haze.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (material == null)
            {
                material = new Material(Shader.Find("Sprites/Default"));
                AssetDatabase.CreateAsset(material, path);
            }

            material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            material.color = Color.white;
            EditorUtility.SetDirty(material);
        }

        private static void BuildSkyMaterial()
        {
            Texture2D hdr = AssetDatabase.LoadAssetAtPath<Texture2D>(SkyTexture);

            if (hdr == null)
            {
                return;
            }

            Material material = AssetDatabase.LoadAssetAtPath<Material>(SkyMaterialPath);

            if (material == null)
            {
                material = new Material(Shader.Find("Skybox/Panoramic"));
                AssetDatabase.CreateAsset(material, SkyMaterialPath);
            }

            material.SetTexture("_MainTex", hdr);
            material.SetFloat("_Mapping", 1f);
            material.SetFloat("_ImageType", 0f);
            material.SetFloat("_Exposure", 1.05f);
            material.SetFloat("_Rotation", 40f);
            EditorUtility.SetDirty(material);
        }

        private static void RemapKenneyMaterials()
        {
            Dictionary<string, Material> made = new Dictionary<string, Material>();

            foreach (string guid in AssetDatabase.FindAssets("t:Model", new[] { ThirdParty + "/Kenney" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;

                if (importer == null)
                {
                    continue;
                }

                string kit = System.IO.Path.GetFileName(System.IO.Path.GetDirectoryName(path));
                bool changed = RemapModel(importer, path, kit, made);
                importer.importCameras = false;
                importer.importLights = false;

                if (changed)
                {
                    importer.SaveAndReimport();
                }
            }
        }

        private static bool RemapModel(ModelImporter importer, string path, string kit, Dictionary<string, Material> made)
        {
            bool changed = false;

            foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                Material embedded = asset as Material;

                if (embedded == null)
                {
                    continue;
                }

                AssetImporter.SourceAssetIdentifier id = new AssetImporter.SourceAssetIdentifier(typeof(Material), embedded.name);

                if (importer.GetExternalObjectMap().ContainsKey(id))
                {
                    continue;
                }

                importer.AddRemap(id, MappedMaterial(kit + "_" + embedded.name, embedded, made));
                changed = true;
            }

            return changed;
        }

        private static Material MappedMaterial(string name, Material source, Dictionary<string, Material> made)
        {
            if (made.TryGetValue(name, out Material existing))
            {
                return existing;
            }

            string path = MaterialFolder + "/" + name + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                Color color = source.HasProperty("_BaseColor") ? source.GetColor("_BaseColor") : (source.HasProperty("_Color") ? source.GetColor("_Color") : Color.white);
                Texture texture = source.HasProperty("_BaseMap") ? source.GetTexture("_BaseMap") : (source.HasProperty("_MainTex") ? source.GetTexture("_MainTex") : null);
                material.SetColor("_BaseColor", color);
                material.SetTexture("_BaseMap", texture);
                material.SetFloat("_Smoothness", 0.25f);
                material.enableInstancing = true;
                AssetDatabase.CreateAsset(material, path);
            }

            made[name] = material;
            return material;
        }
    }
}
