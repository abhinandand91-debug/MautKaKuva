using UnityEngine;

namespace MautKaKuva.Presentation
{
    public static class PlaceholderSounds
    {
        private const int SampleRate = 22050;

        public static AudioClip Create(CombatCue cue)
        {
            float length = LengthFor(cue);
            int samples = Mathf.CeilToInt(length * SampleRate);
            float[] data = new float[samples];
            System.Random noise = new System.Random((int)cue + 11);
            float phase = 0f;

            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)samples;
                float envelope = Mathf.Pow(1f - t, 2.2f);
                float frequency = FrequencyAt(cue, t);
                phase += frequency / SampleRate;
                float tone = Mathf.Sin(phase * Mathf.PI * 2f);
                float hiss = (float)(noise.NextDouble() * 2.0 - 1.0);
                data[i] = (tone * ToneMix(cue) + hiss * (1f - ToneMix(cue))) * envelope * 0.6f;
            }

            AudioClip clip = AudioClip.Create("placeholder_" + cue, samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static float LengthFor(CombatCue cue)
        {
            switch (cue)
            {
                case CombatCue.Destroy:
                    return 0.6f;
                case CombatCue.FreezeOn:
                case CombatCue.FreezeOff:
                    return 0.35f;
                case CombatCue.BoostOn:
                    return 0.45f;
                case CombatCue.FireGun:
                    return 0.08f;
                case CombatCue.LockOn:
                case CombatCue.LockLost:
                    return 0.12f;
                default:
                    return 0.16f;
            }
        }

        private static float FrequencyAt(CombatCue cue, float t)
        {
            switch (cue)
            {
                case CombatCue.FireGun:
                    return 220f - 120f * t;
                case CombatCue.FireFreeze:
                    return 900f - 400f * t;
                case CombatCue.HitDamage:
                    return 180f - 80f * t;
                case CombatCue.HitFreeze:
                    return 1200f + 500f * t;
                case CombatCue.HitBlocked:
                    return 1500f;
                case CombatCue.FreezeOn:
                    return 400f + 900f * t;
                case CombatCue.BoostOn:
                    return 160f + 700f * t * t;
                case CombatCue.FreezeOff:
                    return 900f - 400f * t;
                case CombatCue.Destroy:
                    return 90f - 50f * t;
                case CombatCue.Collision:
                    return 140f - 60f * t;
                case CombatCue.LockOn:
                    return 700f + 300f * t;
                default:
                    return 700f - 300f * t;
            }
        }

        private static float ToneMix(CombatCue cue)
        {
            switch (cue)
            {
                case CombatCue.FireGun:
                case CombatCue.Destroy:
                case CombatCue.Collision:
                case CombatCue.BoostOn:
                    return 0.45f;
                default:
                    return 0.9f;
            }
        }
    }
}
