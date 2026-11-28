using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class HitStop
    {
        private float remaining;
        private float scale = 1f;

        public float TimeScale => remaining > 0f ? scale : 1f;

        public void Trigger(float seconds, float timeScale)
        {
            if (seconds <= remaining)
            {
                return;
            }

            remaining = seconds;
            scale = timeScale;
        }

        public void Step(float unscaledDeltaTime)
        {
            remaining = Mathf.Max(0f, remaining - unscaledDeltaTime);
        }

        public void Cancel()
        {
            remaining = 0f;
        }
    }
}
