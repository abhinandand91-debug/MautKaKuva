using System.Collections.Generic;
using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Controls
{
    public sealed class TargetLock
    {
        public const float Range = AimRules.AcquireRange;
        public const float DropRange = AimRules.DropRange;
        public const float MaxAimAngle = AimRules.MaxAimAngle;
        private const float AutoConeDegrees = 50f;
        private const float MinHoldSeconds = 0.8f;
        private const float ManualHoldSeconds = 3f;
        private const float SwitchAdvantage = 0.7f;
        private const float HealthWeight = 12f;
        private const float AngleWeight = 0.25f;

        private readonly List<CarState> candidates = new List<CarState>();

        private float heldSeconds;
        private float manualSeconds;

        public int TargetId { get; private set; } = -1;

        public bool Active => TargetId >= 0;

        public void Clear()
        {
            TargetId = -1;
            heldSeconds = 0f;
            manualSeconds = 0f;
        }

        public void Cycle(CarState player, MatchContext context)
        {
            if (player == null || context == null || !player.IsAlive)
            {
                Clear();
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
            heldSeconds = 0f;
            manualSeconds = ManualHoldSeconds;
        }

        public void Refine(CarState player, MatchContext context, float deltaTime)
        {
            AdvanceTimers(deltaTime);

            if (!Active)
            {
                return;
            }

            if (!HasValidCurrentTarget(player, context))
            {
                Clear();
                return;
            }

            if (heldSeconds < MinHoldSeconds || manualSeconds > 0f)
            {
                return;
            }

            CarState current = context.FindCar(TargetId);
            CarState best = BestCandidate(player, context, out float bestScore);

            if (best == null || best.Id == TargetId)
            {
                return;
            }

            if (bestScore < Score(player, current) * SwitchAdvantage)
            {
                TargetId = best.Id;
                heldSeconds = 0f;
            }
        }

        private void AdvanceTimers(float deltaTime)
        {
            if (!(deltaTime > 0f) || float.IsInfinity(deltaTime))
            {
                return;
            }

            heldSeconds += deltaTime;
            manualSeconds = Mathf.Max(0f, manualSeconds - deltaTime);
        }

        private bool HasValidCurrentTarget(CarState player, MatchContext context)
        {
            if (player == null || context == null || !player.IsAlive)
            {
                return false;
            }

            return IsLockable(player, context.FindCar(TargetId), DropRange, context);
        }

        private static float Score(CarState player, CarState other)
        {
            Vector2 offset = other.Position - player.Position;
            float angle = Mathf.Abs(AngleUtil.AngleTo(player.Heading, offset));
            float health01 = other.MaxHealth > 0f ? other.Health / other.MaxHealth : 1f;
            return angle * AngleWeight + offset.magnitude + health01 * HealthWeight;
        }

        private CarState BestCandidate(CarState player, MatchContext context, out float bestScore)
        {
            CarState best = null;
            bestScore = float.MaxValue;

            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState other = context.Cars[i];

                if (!IsAcquirable(player, other, context))
                {
                    continue;
                }

                float score = Score(player, other);

                if (score < bestScore)
                {
                    bestScore = score;
                    best = other;
                }
            }

            return best;
        }

        public void AutoAcquire(CarState player, MatchContext context)
        {
            if (Active || player == null || context == null || !player.IsAlive)
            {
                return;
            }

            CarState best = BestCandidate(player, context, out float score);

            if (best != null)
            {
                TargetId = best.Id;
                heldSeconds = 0f;
            }
        }

        public void Validate(CarState player, MatchContext context)
        {
            if (!Active)
            {
                return;
            }

            if (context == null)
            {
                Clear();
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

            if (!Active || player == null || context == null || !player.IsAlive)
            {
                return false;
            }

            CarState target = context.FindCar(TargetId);

            if (!IsLockable(player, target, DropRange, context))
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

                if (IsAcquirable(player, other, context))
                {
                    InsertByDistance(player, other);
                }
            }
        }

        private void InsertByDistance(CarState player, CarState car)
        {
            float distance = Distance(player, car);
            int index = candidates.Count;

            while (index > 0 && Distance(player, candidates[index - 1]) > distance)
            {
                index--;
            }

            candidates.Insert(index, car);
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

        private static bool IsEligibleTarget(CarState player, CarState other, MatchContext context)
        {
            if (other == null || other.Id == player.Id || !other.IsAlive || other.Phase != CarPhase.Normal)
            {
                return false;
            }

            return context.AreHostile(player.Team, other.Team);
        }

        private static bool IsLockable(CarState player, CarState other, float range, MatchContext context)
        {
            if (!IsEligibleTarget(player, other, context))
            {
                return false;
            }

            return (other.Position - player.Position).sqrMagnitude <= range * range;
        }

        private static bool IsAcquirable(CarState player, CarState other, MatchContext context)
        {
            if (!IsLockable(player, other, Range, context))
            {
                return false;
            }

            float angle = Mathf.Abs(AngleUtil.AngleTo(player.Heading, other.Position - player.Position));
            return angle <= AutoConeDegrees;
        }
    }
}
