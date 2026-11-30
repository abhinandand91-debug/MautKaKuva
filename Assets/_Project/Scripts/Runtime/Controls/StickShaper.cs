using MautKaKuva.Data;
using UnityEngine;

namespace MautKaKuva.Controls
{
    public static class StickShaper
    {
        public static Vector2 Shape(Vector2 raw, ControlSettingsData settings)
        {
            return Shape(raw, settings.DeadZone, settings.Saturation, settings.ResponseExponent);
        }

        public static Vector2 ToSquare(Vector2 stick)
        {
            float largest = Mathf.Max(Mathf.Abs(stick.x), Mathf.Abs(stick.y));

            if (largest < 0.0001f)
            {
                return Vector2.zero;
            }

            float scale = stick.magnitude / largest;
            return new Vector2(Mathf.Clamp(stick.x * scale, -1f, 1f), Mathf.Clamp(stick.y * scale, -1f, 1f));
        }

        public static Vector2 Shape(Vector2 raw, float deadZone, float saturation, float exponent)
        {
            float magnitude = raw.magnitude;

            if (magnitude <= deadZone)
            {
                return Vector2.zero;
            }

            float shaped = ShapedMagnitude(magnitude, deadZone, saturation, exponent);
            return raw / magnitude * shaped;
        }

        private static float ShapedMagnitude(float magnitude, float deadZone, float saturation, float exponent)
        {
            if (saturation <= deadZone)
            {
                return 1f;
            }

            float t = Mathf.Clamp01((magnitude - deadZone) / (saturation - deadZone));
            return Mathf.Pow(t, exponent);
        }
    }
}
