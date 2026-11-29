using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace MautKaKuva.Quality
{
    public static class GraphicsQuality
    {
        private const string PreferenceKey = "mkk.graphics";
        private const int Auto = -1;
        private const int LowMemoryMb = 3500;
        private const int MediumMemoryMb = 6000;
        private const int LowCoreCount = 6;

        public static GraphicsTier Current { get; private set; } = GraphicsTier.Medium;

        public static bool IsAuto => Preference == Auto;

        public static int Preference => PlayerPrefs.GetInt(PreferenceKey, Auto);

        public static GraphicsTier Detect(int memoryMegabytes, int cores)
        {
            if (memoryMegabytes > 0 && memoryMegabytes < LowMemoryMb || cores < LowCoreCount)
            {
                return GraphicsTier.Low;
            }

            return memoryMegabytes < MediumMemoryMb ? GraphicsTier.Medium : GraphicsTier.High;
        }

        public static void Apply()
        {
            GraphicsTier tier = Preference == Auto ? DetectDevice() : (GraphicsTier)Mathf.Clamp(Preference, 0, 2);
            Current = tier;
            QualitySettings.SetQualityLevel(LevelFor(tier), true);
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = FrameRateFor(tier);
            ApplyToCameras();
        }

        public static void ApplyToCameras()
        {
            bool post = Current != GraphicsTier.Low;

            foreach (Camera camera in Camera.allCameras)
            {
                UniversalAdditionalCameraData data = camera.GetUniversalAdditionalCameraData();
                data.renderPostProcessing = post;
            }
        }

        public static void Cycle()
        {
            int next = Preference + 1;
            PlayerPrefs.SetInt(PreferenceKey, next > 2 ? Auto : next);
            PlayerPrefs.Save();
            Apply();
        }

        public static string Label()
        {
            string tier = Current.ToString().ToUpperInvariant();
            return IsAuto ? "AUTO (" + tier + ")" : tier;
        }

        public static int LevelFor(GraphicsTier tier)
        {
            switch (tier)
            {
                case GraphicsTier.Low:
                    return 1;
                case GraphicsTier.Medium:
                    return 2;
                default:
                    return 4;
            }
        }

        public static int FrameRateFor(GraphicsTier tier)
        {
            return tier == GraphicsTier.Low ? 30 : 60;
        }

        private static GraphicsTier DetectDevice()
        {
#if UNITY_EDITOR
            return GraphicsTier.High;
#else
            return Detect(SystemInfo.systemMemorySize, SystemInfo.processorCount);
#endif
        }
    }
}
