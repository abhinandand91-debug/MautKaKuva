using MautKaKuva.Utils;

namespace MautKaKuva.Simulation
{
    public static class ArenaBounds
    {
        public static void KeepInside(MatchContext context, CarState car)
        {
            float limit = context.Config.ArenaRadius - context.Config.CarRadius;
            car.Position = MathUtil.ClampToCircle(car.Position, limit);
        }
    }
}
