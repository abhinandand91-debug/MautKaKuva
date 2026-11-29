using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class ProceduralNoise
    {
        public static float Fbm(float x, float y, int octaves, int period)
        {
            float total = 0f;
            float amplitude = 0.5f;
            float sum = 0f;
            int frequency = 1;

            for (int i = 0; i < octaves; i++)
            {
                total += Value(x * frequency, y * frequency, period * frequency) * amplitude;
                sum += amplitude;
                amplitude *= 0.5f;
                frequency *= 2;
            }

            return total / sum;
        }

        public static float Value(float x, float y, int period)
        {
            int ix = Mathf.FloorToInt(x);
            int iy = Mathf.FloorToInt(y);
            float fx = Smooth(x - ix);
            float fy = Smooth(y - iy);
            float top = Mathf.Lerp(Hash(ix, iy, period), Hash(ix + 1, iy, period), fx);
            float bottom = Mathf.Lerp(Hash(ix, iy + 1, period), Hash(ix + 1, iy + 1, period), fx);
            return Mathf.Lerp(top, bottom, fy);
        }

        public static float Hash01(int x, int y, int period)
        {
            return Hash(x, y, period);
        }

        private static float Smooth(float t)
        {
            return t * t * (3f - 2f * t);
        }

        private static float Hash(int x, int y, int period)
        {
            x = ((x % period) + period) % period;
            y = ((y % period) + period) % period;
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263);
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 0xFFFF) / 65535f;
            }
        }
    }
}
