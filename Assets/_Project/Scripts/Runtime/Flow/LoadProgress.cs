using UnityEngine;

namespace MautKaKuva.Flow
{
    public static class LoadProgress
    {
        public const float SceneReadyProgress = 0.9f;

        public static float Target(float asyncProgress, float elapsedSeconds, float minSeconds)
        {
            float real = Mathf.Clamp01(asyncProgress / SceneReadyProgress);
            float byTime = minSeconds <= 0f ? 1f : Mathf.Clamp01(elapsedSeconds / minSeconds);
            return Mathf.Min(real, byTime);
        }

        public static bool IsFinished(float shownProgress, float asyncProgress)
        {
            return shownProgress >= 1f && asyncProgress >= SceneReadyProgress;
        }
    }
}
