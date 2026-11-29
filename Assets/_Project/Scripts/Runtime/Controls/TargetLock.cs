using System.Collections.Generic;
using MautKaKuva.Simulation;
using MautKaKuva.Utils;

namespace MautKaKuva.Controls
{
    public sealed class TargetLock
    {
        public const float Range = 40f;
        public const float DropRange = 55f;

        private readonly List<CarState> candidates = new List<CarState>();

        public int TargetId { get; private set; } = -1;

        public bool Active => TargetId >= 0;

        public void Clear()
        {
            TargetId = -1;
        }

        public void Cycle(CarState player, MatchContext context)
        {
            if (player == null)
            {
                return;
            }

            CollectCandidates(player, context);
            int index = IndexOfCurrent();
            int next = index + 1;

            if (next >= candidates.Count)
            {
                Clear();
                return;
            }

            TargetId = candidates[next].Id;
        }

        public void Validate(CarState player, MatchContext context)
        {
            if (!Active)
            {
                return;
            }

            CarState target = context.FindCar(TargetId);

            if (player == null || !player.IsAlive || target == null || !IsLockable(player, target, DropRange, context))
            {
                Clear();
            }
        }

        public bool TryGetAngle(CarState player, MatchContext context, out float angle)
        {
            angle = 0f;
            CarState target = Active ? context.FindCar(TargetId) : null;

            if (player == null || target == null)
            {
                return false;
            }

            angle = AngleUtil.AngleTo(player.Heading, target.Position - player.Position);
            return true;
        }

        private void CollectCandidates(CarState player, MatchContext context)
        {
            candidates.Clear();

            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState other = context.Cars[i];

                if (IsLockable(player, other, Range, context))
                {
                    candidates.Add(other);
                }
            }

            candidates.Sort((a, b) => Distance(player, a).CompareTo(Distance(player, b)));
        }

        private int IndexOfCurrent()
        {
            for (int i = 0; i < candidates.Count; i++)
            {
                if (candidates[i].Id == TargetId)
                {
                    return i;
                }
            }

            return -1;
        }

        private static float Distance(CarState from, CarState to)
        {
            return (to.Position - from.Position).sqrMagnitude;
        }

        private static bool IsLockable(CarState player, CarState other, float range, MatchContext context)
        {
            if (other.Id == player.Id || !other.IsAlive || !context.AreHostile(player.Team, other.Team))
            {
                return false;
            }

            return (other.Position - player.Position).magnitude <= range;
        }
    }
}
