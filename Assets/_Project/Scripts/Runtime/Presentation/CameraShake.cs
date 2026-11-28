using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class CameraShake
    {
        private float trauma;

        public float Trauma => trauma;
        public float Strength => trauma * trauma;

        public void Add(float amount)
        {
            trauma = Mathf.Clamp01(trauma + amount);
        }

        public void Step(float deltaTime, float decayPerSecond)
        {
            trauma = Mathf.Max(0f, trauma - decayPerSecond * deltaTime);
        }

        public Vector2 Offset(float time, float frequency, float maxOffset)
        {
            float amount = Strength * maxOffset;
            return new Vector2(Noise(time, frequency, 0f), Noise(time, frequency, 17f)) * amount;
        }

        public float Roll(float time, float frequency, float maxDegrees)
        {
            return Noise(time, frequency, 41f) * Strength * maxDegrees;
        }

        private static float Noise(float time, float frequency, float seed)
        {
            return Mathf.PerlinNoise(seed, time * frequency) * 2f - 1f;
        }
    }
}
