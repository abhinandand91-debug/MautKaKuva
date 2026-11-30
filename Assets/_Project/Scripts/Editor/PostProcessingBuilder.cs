using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MautKaKuva.EditorTools
{
    public static class PostProcessingBuilder
    {
        private const string ProfilePath = ProjectPaths.Root + "/Settings/MautPost.asset";

        public static void AddGlobalVolume()
        {
            GameObject go = new GameObject("Post Volume");
            Volume volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.weight = 1f;
            volume.sharedProfile = LoadOrCreateProfile();
        }

        public static VolumeProfile LoadOrCreateProfile()
        {
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);

            if (profile == null)
            {
                AssetUtil.EnsureFolder(ProjectPaths.Root + "/Settings");
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, ProfilePath);
            }

            Configure(profile);
            EditorUtility.SetDirty(profile);
            return profile;
        }

        private static void Configure(VolumeProfile profile)
        {
            Bloom bloom = GetOrAdd<Bloom>(profile);
            bloom.intensity.Override(0.45f);
            bloom.threshold.Override(0.88f);
            bloom.scatter.Override(0.55f);
            bloom.downscale.Override(BloomDownscaleMode.Quarter);
            bloom.maxIterations.Override(4);
            bloom.highQualityFiltering.Override(false);
            Vignette vignette = GetOrAdd<Vignette>(profile);
            vignette.intensity.Override(0.27f);
            vignette.smoothness.Override(0.45f);
            ColorAdjustments adjustments = GetOrAdd<ColorAdjustments>(profile);
            adjustments.contrast.Override(12f);
            adjustments.saturation.Override(16f);
            adjustments.postExposure.Override(0.12f);
            Tonemapping tonemapping = GetOrAdd<Tonemapping>(profile);
            tonemapping.mode.Override(TonemappingMode.ACES);
            adjustments.colorFilter.Override(new Color(1f, 0.97f, 0.92f));
        }

        private static T GetOrAdd<T>(VolumeProfile profile) where T : VolumeComponent
        {
            if (profile.TryGet(out T existing))
            {
                existing.active = true;
                return existing;
            }

            T created = profile.Add<T>(true);
            return created;
        }
    }
}
