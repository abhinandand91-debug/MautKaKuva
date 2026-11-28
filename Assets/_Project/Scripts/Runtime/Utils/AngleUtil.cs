using UnityEngine;

namespace MautKaKuva.Utils
{
    public static class AngleUtil
    {
        public static Vector2 Forward(float headingDegrees)
        {
            float radians = headingDegrees * Mathf.Deg2Rad;
            return new Vector2(Mathf.Sin(radians), Mathf.Cos(radians));
        }

        public static float HeadingOf(Vector2 direction)
        {
            return Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;
        }

        public static float AngleTo(float heading, Vector2 direction)
        {
            return Mathf.DeltaAngle(heading, HeadingOf(direction));
        }
    }
}
