using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class TowSystem : ISimulationSystem
    {
        private const float FollowSharpness = 40f;

        public void Tick(MatchContext context, float deltaTime)
        {
            TickCooldowns(context, deltaTime);
            ReleaseInvalid(context);
            PullTowed(context, deltaTime);
            AttachNew(context);
        }

        private void TickCooldowns(MatchContext context, float deltaTime)
        {
            for (int i = 0; i < context.Cars.Count; i++)
            {
                context.Cars[i].TowCooldown.Tick(deltaTime);
            }
        }

        private void ReleaseInvalid(MatchContext context)
        {
            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState towed = context.Cars[i];

                if (towed.IsTowed && !IsTowValid(context, towed))
                {
                    Release(context, context.FindCar(towed.TowedById), towed);
                }
            }
        }

        private bool IsTowValid(MatchContext context, CarState towed)
        {
            CarState tower = context.FindCar(towed.TowedById);

            if (tower == null || !tower.IsAlive || tower.Phase != CarPhase.Normal)
            {
                return false;
            }

            if (!towed.IsAlive || towed.Phase != CarPhase.Frozen)
            {
                return false;
            }

            return !WasHitHard(context, tower);
        }

        private bool WasHitHard(MatchContext context, CarState tower)
        {
            float limit = tower.MaxHealth * context.Config.TowDropDamageFraction;
            return tower.TowHealthMark - tower.Health >= limit;
        }

        private void PullTowed(MatchContext context, float deltaTime)
        {
            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState towed = context.Cars[i];

                if (towed.IsTowed)
                {
                    Pull(context, context.FindCar(towed.TowedById), towed, deltaTime);
                }
            }
        }

        private void Pull(MatchContext context, CarState tower, CarState towed, float deltaTime)
        {
            towed.LastPusherId = tower.Id;
            Vector2 behind = tower.Position - AngleUtil.Forward(tower.Heading) * context.Config.RopeLength;
            float blend = 1f - Mathf.Exp(-FollowSharpness * deltaTime);
            towed.Position = Vector2.Lerp(towed.Position, behind, blend);
            towed.Heading = Mathf.LerpAngle(towed.Heading, tower.Heading, blend);
            towed.Velocity = tower.Velocity;
            towed.Speed = tower.Speed;
            ArenaBounds.KeepInside(context, towed);
        }

        private void AttachNew(MatchContext context)
        {
            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState tower = context.Cars[i];

                if (CanTow(tower))
                {
                    TryAttachTo(context, tower);
                }
            }
        }

        private bool CanTow(CarState tower)
        {
            return tower.IsAlive && tower.Phase == CarPhase.Normal && !tower.IsTowing && !tower.TowCooldown.IsRunning;
        }

        private void TryAttachTo(MatchContext context, CarState tower)
        {
            float reach = context.Config.CarRadius * 2f + context.Config.TowAttachRange;

            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState other = context.Cars[i];

                if (CanBeTowed(context, tower, other) && (other.Position - tower.Position).sqrMagnitude <= reach * reach)
                {
                    Attach(context, tower, other);
                    return;
                }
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

        private void Attach(MatchContext context, CarState tower, CarState towed)
        {
            tower.TowingId = towed.Id;
            tower.SpeedScale = context.Config.TowSpeedFactor;
            tower.TowHealthMark = tower.Health;
            towed.TowedById = tower.Id;
            towed.LastPusherId = tower.Id;
            context.Events.RaiseTowStarted(tower, towed);
        }

        private void Release(MatchContext context, CarState tower, CarState towed)
        {
            towed.TowedById = -1;

            if (tower != null)
            {
                tower.TowingId = -1;
                tower.SpeedScale = 1f;
                tower.TowCooldown.Start(context.Config.TowCooldown);
            }

            context.Events.RaiseTowEnded(tower, towed);
        }
    }
}
