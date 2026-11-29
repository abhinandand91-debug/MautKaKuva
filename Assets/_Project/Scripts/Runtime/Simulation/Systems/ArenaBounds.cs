using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public static class ArenaBounds
    {
        public static void KeepInside(MatchContext context, CarState car)
        {
            float reach = HullGeometry.FarthestFromOrigin(car);
            float overshoot = reach - context.Config.ArenaRadius;

            if (overshoot <= 0f || car.Position.sqrMagnitude < 0.0001f)
            {
                return;
            }

            Vector2 inward = -car.Position.normalized;
            car.Position += inward * overshoot;
            float limit = context.Config.ArenaRadius - car.Radius;
            car.Position = MathUtil.ClampToCircle(car.Position, limit);
        }
    }
}
