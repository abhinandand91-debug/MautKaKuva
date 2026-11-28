using UnityEngine;

namespace MautKaKuva.Simulation
{
    public static class ArenaLayout
    {
        public static Vector2 OnRing(float angleDegrees, float radius)
        {
            float radians = angleDegrees * Mathf.Deg2Rad;
            return new Vector2(Mathf.Sin(radians), Mathf.Cos(radians)) * radius;
        }

        public static Vector2 PadPosition(int index, int count, float radius)
        {
            float angle = 45f + 360f / count * index;
            return OnRing(angle, radius);
        }

        public static Vector2 EnemyPosition(int index, int count, float radius)
        {
            float angle = 40f + 360f / count * index;
            return OnRing(angle, radius);
        }

        public static Vector2 PlayerPosition(float arenaRadius)
        {
            return OnRing(180f, arenaRadius * 0.55f);
        }
    }
}
