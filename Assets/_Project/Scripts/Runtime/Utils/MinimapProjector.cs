using UnityEngine;

namespace MautKaKuva.Utils
{
    public static class MinimapProjector
    {
        public static Vector2 ToMap(Vector2 world, float cameraYawDegrees, float arenaRadius, float mapRadius)
        {
            float radians = cameraYawDegrees * Mathf.Deg2Rad;
            Vector2 right = new Vector2(Mathf.Cos(radians), -Mathf.Sin(radians));
            Vector2 forward = new Vector2(Mathf.Sin(radians), Mathf.Cos(radians));
            Vector2 local = new Vector2(Vector2.Dot(world, right), Vector2.Dot(world, forward));
            Vector2 scaled = local / arenaRadius * mapRadius;
            return Vector2.ClampMagnitude(scaled, mapRadius);
        }
    }
}
