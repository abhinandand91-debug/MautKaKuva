using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.Ai
{
    public sealed class AiBrainContext
    {
        public CarState Car;
        public MatchContext Match;
        public AiTuning Tuning;
        public AiCoordinator Coordinator;
        public System.Random Random;

        public int TargetId = -1;
        public CarState Target;
        public Vector2 PerceivedTargetPosition;
        public Vector2 PerceivedTargetVelocity;
        public float AimOffsetDegrees;
        public float StateTime;
        public float RetreatImmunity;
        public Vector2 WanderPoint;
        public int TowCandidateId = -1;
        public int TowDecisionFor = -1;
        public bool TowAccepted;
        public bool HasTowed;
        public int GuardAllyId = -1;
        public int GuardDecisionFor = -1;
        public bool GuardAccepted;
        public int InterceptTowerId = -1;
        public int InterceptDecisionFor = -1;
        public bool InterceptAccepted;
        public float GuardCooldown;
        public float InterceptCooldown;

        public bool HasTarget => Target != null;

        public float Range(float min, float max)
        {
            return min + (float)Random.NextDouble() * (max - min);
        }

        public float Sign()
        {
            return Random.NextDouble() < 0.5 ? -1f : 1f;
        }

        public bool IsHealthLow()
        {
            return Car.Health < Car.MaxHealth * Tuning.Courage && RetreatImmunity <= 0f;
        }
    }
}
