using MautKaKuva.Data;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class CaptureSystem : ISimulationSystem
    {
        private const float HeadingFollowSharpness = 10f;

        public void Tick(MatchContext context, float deltaTime)
        {
            TeamBattleData data = context.TeamBattle.Data;
            TickCooldowns(context, deltaTime);
            TickStress(context, data, deltaTime);
            ReleaseInvalid(context, data);
            PullTowed(context, data, deltaTime);
            AttachNew(context, data);
        }

        private void TickCooldowns(MatchContext context, float deltaTime)
        {
            for (int i = 0; i < context.Cars.Count; i++)
            {
                context.Cars[i].TowCooldown.Tick(deltaTime);
            }
        }

        private void TickStress(MatchContext context, TeamBattleData data, float deltaTime)
        {
            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState tower = context.Cars[i];

                if (!tower.IsTowing)
                {
                    continue;
                }

                float lost = Mathf.Max(0f, tower.TowHealthMark - tower.Health);
                tower.TowHealthMark = tower.Health;
                float decayed = tower.TetherStress - data.StressDecayPerSecond * deltaTime;
                tower.TetherStress = Mathf.Max(0f, decayed) + lost * data.StressPerDamage;
            }
        }

        private void ReleaseInvalid(MatchContext context, TeamBattleData data)
        {
            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState towed = context.Cars[i];

                if (!towed.IsTowed)
                {
                    continue;
                }

                CarState tower = context.FindCar(towed.TowedById);

                if (tower != null && tower.TetherStress >= data.TetherMaxStress)
                {
                    Break(context, tower, towed);
                }
                else if (!IsTowValid(tower, towed))
                {
                    Release(context, data, tower, towed);
                }
            }
        }

        private bool IsTowValid(CarState tower, CarState towed)
        {
            if (tower == null || !tower.IsAlive || tower.Phase != CarPhase.Normal)
            {
                return false;
            }

            return towed.IsAlive && towed.Phase == CarPhase.Frozen;
        }

        private void Break(MatchContext context, CarState tower, CarState towed)
        {
            int breakerId = tower.LastAttackerId;
            Release(context, context.TeamBattle.Data, tower, towed);
            context.Events.RaiseTetherBroken(tower, towed, breakerId);
        }

        private void PullTowed(MatchContext context, TeamBattleData data, float deltaTime)
        {
            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState towed = context.Cars[i];

                if (towed.IsTowed)
                {
                    Pull(context, data, context.FindCar(towed.TowedById), towed, deltaTime);
                }
            }
        }

        private void Pull(MatchContext context, TeamBattleData data, CarState tower, CarState towed, float deltaTime)
        {
            towed.LastPusherId = tower.Id;
            Vector2 delta = towed.Position - tower.Position;
            float distance = delta.magnitude;

            if (distance <= data.TetherLength)
            {
                return;
            }

            Vector2 direction = delta / distance;
            towed.Position = tower.Position + direction * data.TetherLength;
            float target = AngleUtil.HeadingOf(-direction);
            float blend = 1f - Mathf.Exp(-HeadingFollowSharpness * deltaTime);
            towed.Heading = Mathf.LerpAngle(towed.Heading, target, blend);
            ArenaBounds.KeepInside(context, towed);
        }

        private void AttachNew(MatchContext context, TeamBattleData data)
        {
            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState tower = context.Cars[i];

                if (CanTow(tower))
                {
                    TryAttachTo(context, data, tower);
                }
            }
        }

        private bool CanTow(CarState tower)
        {
            return tower.IsAlive && tower.Phase == CarPhase.Normal && !tower.IsTowing && !tower.TowCooldown.IsRunning;
        }

        private void TryAttachTo(MatchContext context, TeamBattleData data, CarState tower)
        {
            CarState best = null;
            float bestDistance = data.CaptureRadius * data.CaptureRadius;

            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState other = context.Cars[i];
                float distance = (other.Position - tower.Position).sqrMagnitude;

                if (CanBeTowed(context, tower, other) && distance <= bestDistance)
                {
                    bestDistance = distance;
                    best = other;
                }
            }

            if (best != null)
            {
                Attach(context, data, tower, best);
            }
        }

        private bool CanBeTowed(MatchContext context, CarState tower, CarState other)
        {
            if (other.Id == tower.Id || !other.IsAlive || other.Phase != CarPhase.Frozen || other.IsTowed)
            {
                return false;
            }

            return context.AreHostile(tower.Team, other.Team);
        }

        private void Attach(MatchContext context, TeamBattleData data, CarState tower, CarState towed)
        {
            tower.TowingId = towed.Id;
            float capacity = Mathf.Max(0.3f, tower.Tuning.TowCapacity);
            tower.SpeedScale = Mathf.Pow(data.TowSpeedFactor, 1f / capacity);
            tower.TowAccelScale = Mathf.Pow(data.TowAccelFactor, 1f / capacity);
            tower.TowHealthMark = tower.Health;
            tower.TetherStress = 0f;
            towed.TowedById = tower.Id;
            towed.LastPusherId = tower.Id;
            context.Events.RaiseTowStarted(tower, towed);
        }

        private void Release(MatchContext context, TeamBattleData data, CarState tower, CarState towed)
        {
            towed.TowedById = -1;

            if (tower != null)
            {
                tower.TowingId = -1;
                tower.SpeedScale = 1f;
                tower.TowAccelScale = 1f;
                tower.TetherStress = 0f;
                tower.TowCooldown.Start(data.AttachCooldown);
            }

            context.Events.RaiseTowEnded(tower, towed);
        }
    }
}
