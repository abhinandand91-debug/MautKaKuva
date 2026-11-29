using System.Collections.Generic;
using MautKaKuva.Data;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public static class FootballLayout
    {
        private const float KickoffRadiusFraction = 0.42f;
        private const float CarSpacing = 9f;
        private const float BigPadRadiusFraction = 0.78f;
        private const float SmallPadRadiusFraction = 0.5f;

        public static void ResetCars(MatchContext context)
        {
            FootballState state = context.Football;
            float distance = context.Config.ArenaRadius * KickoffRadiusFraction;
            int blue = 0;
            int orange = 0;

            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState car = context.Cars[i];
                int index = car.Team == CarTeam.Player ? blue++ : orange++;
                PlaceCar(car, index, TeamCount(context, car.Team), distance);
                car.Boost = state.Data.StartBoost;
                car.BoostActive = false;
                car.DashCooldown.Stop();
            }

            state.Ball.Reset();
        }

        public static List<BoostPadState> CreatePads(MatchContext context, FootballData data)
        {
            List<BoostPadState> pads = new List<BoostPadState>();
            float radius = context.Config.ArenaRadius;

            for (int i = 0; i < 4; i++)
            {
                Vector2 position = ArenaLayout.OnRing(45f + 90f * i, radius * BigPadRadiusFraction);
                pads.Add(new BoostPadState(context.NextId(), position, data.PadRadius * 1.3f, data.BigPadAmount, data.BigPadRespawn));
            }

            for (int i = 0; i < 6; i++)
            {
                Vector2 position = ArenaLayout.OnRing(30f + 60f * i, radius * SmallPadRadiusFraction);
                pads.Add(new BoostPadState(context.NextId(), position, data.PadRadius, data.SmallPadAmount, data.SmallPadRespawn));
            }

            return pads;
        }

        private static void PlaceCar(CarState car, int index, int count, float distance)
        {
            float x = (index - (count - 1) * 0.5f) * CarSpacing;
            float side = car.Team == CarTeam.Player ? -1f : 1f;
            car.Position = new Vector2(x, side * distance);
            car.PreviousPosition = car.Position;
            car.Heading = car.Team == CarTeam.Player ? 0f : 180f;
            car.PreviousHeading = car.Heading;
            car.Stop();
        }

        private static int TeamCount(MatchContext context, CarTeam team)
        {
            int count = 0;

            for (int i = 0; i < context.Cars.Count; i++)
            {
                count += context.Cars[i].Team == team ? 1 : 0;
            }

            return count;
        }
    }
}
