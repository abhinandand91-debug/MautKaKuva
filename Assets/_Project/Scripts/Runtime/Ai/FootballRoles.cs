using MautKaKuva.Simulation;

namespace MautKaKuva.Ai
{
    public static class FootballRoles
    {
        public static FootballRole Assign(CarState car, MatchContext context)
        {
            BallState ball = context.Football.Ball;
            float own = (car.Position - ball.Position).sqrMagnitude;
            int closer = 0;
            int mates = 1;

            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState other = context.Cars[i];

                if (other.Id == car.Id || other.Team != car.Team)
                {
                    continue;
                }

                mates++;
                closer += (other.Position - ball.Position).sqrMagnitude < own ? 1 : 0;
            }

            return RoleFor(closer, mates);
        }

        public static FootballRole RoleFor(int carsCloserToBall, int teamSize)
        {
            if (carsCloserToBall == 0)
            {
                return FootballRole.Striker;
            }

            if (carsCloserToBall >= teamSize - 1)
            {
                return FootballRole.Defender;
            }

            return FootballRole.Support;
        }
    }
}
