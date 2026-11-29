using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.Ai
{
    public static class AiPerception
    {
        private const float StickyBonus = 6f;
        private const float PlayerBonus = 3f;
        private const float TowSearchRange = 22f;
        private const float GuardSearchRange = 80f;
        private const float InterceptSearchRange = 120f;

        public static CarState PickTarget(CarState car, MatchContext context, int currentId)
        {
            CarState best = null;
            float bestScore = float.MaxValue;

            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState other = context.Cars[i];

                if (!IsValidTarget(car, other, context))
                {
                    continue;
                }

                float score = Score(car, other, context, currentId);

                if (score < bestScore)
                {
                    bestScore = score;
                    best = other;
                }
            }

            return best;
        }

        public static CarState FindTowable(CarState car, MatchContext context)
        {
            CarState best = null;
            float bestDistance = TowSearchRange;

            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState other = context.Cars[i];

                if (!IsTowable(car, other, context))
                {
                    continue;
                }

                float distance = (other.Position - car.Position).magnitude;

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = other;
                }
            }

            return best;
        }

        public static CarState FindFrozenAllyToGuard(CarState car, MatchContext context, int maxGuards)
        {
            CarState ally = NearestAlly(car, context, ally => ally.Phase == CarPhase.Frozen && !ally.IsTowed, GuardSearchRange);

            if (ally == null || !IsAmongNearest(car, context, ally.Position, maxGuards))
            {
                return null;
            }

            return ally;
        }

        public static CarState FindTowerOfHookedAlly(CarState car, MatchContext context, int maxInterceptors)
        {
            CarState ally = NearestAlly(car, context, member => member.IsTowed, InterceptSearchRange);

            if (ally == null)
            {
                return null;
            }

            CarState tower = context.FindCar(ally.TowedById);

            if (tower == null || !tower.IsAlive || tower.Phase != CarPhase.Normal || !IsAmongNearest(car, context, tower.Position, maxInterceptors))
            {
                return null;
            }

            return tower;
        }

        public static CarState NearestThreatTo(CarState car, MatchContext context, Vector2 point, float range)
        {
            CarState best = null;
            float bestDistance = range;

            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState other = context.Cars[i];

                if (!IsValidTarget(car, other, context))
                {
                    continue;
                }

                float distance = (other.Position - point).magnitude;

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = other;
                }
            }

            return best;
        }

        private static CarState NearestAlly(CarState car, MatchContext context, System.Func<CarState, bool> condition, float range)
        {
            CarState best = null;
            float bestDistance = range;

            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState other = context.Cars[i];

                if (other.Id == car.Id || !other.IsAlive || other.Team != car.Team || !condition(other))
                {
                    continue;
                }

                float distance = (other.Position - car.Position).magnitude;

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = other;
                }
            }

            return best;
        }

        private static bool IsAmongNearest(CarState car, MatchContext context, Vector2 anchor, int count)
        {
            float own = (car.Position - anchor).sqrMagnitude;
            int closer = 0;

            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState other = context.Cars[i];

                if (other.Id == car.Id || !other.IsAlive || other.Team != car.Team || other.Phase != CarPhase.Normal)
                {
                    continue;
                }

                float distance = (other.Position - anchor).sqrMagnitude;

                if (distance < own || (Mathf.Approximately(distance, own) && other.Id < car.Id))
                {
                    closer++;
                }
            }

            return closer < count;
        }

        public static PadState NearestPad(MatchContext context, Vector2 from)
        {
            PadState best = null;
            float bestDistance = float.MaxValue;

            for (int i = 0; i < context.Pads.Count; i++)
            {
                float distance = (context.Pads[i].Position - from).sqrMagnitude;

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = context.Pads[i];
                }
            }

            return best;
        }

        private static bool IsValidTarget(CarState car, CarState other, MatchContext context)
        {
            if (other.Id == car.Id || !other.IsAlive || other.Phase != CarPhase.Normal)
            {
                return false;
            }

            return context.AreHostile(car.Team, other.Team);
        }

        private static bool IsTowable(CarState car, CarState other, MatchContext context)
        {
            if (other.Id == car.Id || !other.IsAlive || other.Phase != CarPhase.Frozen || other.IsTowed)
            {
                return false;
            }

            return context.AreHostile(car.Team, other.Team);
        }

        private static float Score(CarState car, CarState other, MatchContext context, int currentId)
        {
            float score = (other.Position - car.Position).magnitude;

            if (other.Id == currentId)
            {
                score -= StickyBonus;
            }

            if (context.TeamBattle == null && other.Id == context.PlayerCarId)
            {
                score -= PlayerBonus;
            }

            return score;
        }
    }
}
