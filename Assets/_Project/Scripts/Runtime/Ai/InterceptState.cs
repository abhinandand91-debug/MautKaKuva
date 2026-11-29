using MautKaKuva.Simulation;

namespace MautKaKuva.Ai
{
    public sealed class InterceptState : IAiState
    {
        private const float MaxSeconds = 20f;
        private const float DutyCooldownSeconds = 5f;

        public void Enter(AiBrainContext context)
        {
        }

        public AiStateId Tick(AiBrainContext context, float deltaTime, ref AiDrive drive)
        {
            CarState tower = context.Match.FindCar(context.InterceptTowerId);

            if (!IsStillHooking(context, tower) || context.StateTime > MaxSeconds || context.IsHealthLow())
            {
                return AiStateId.Approach;
            }

            context.Target = tower;
            context.TargetId = tower.Id;
            context.PerceivedTargetPosition = tower.Position;
            context.PerceivedTargetVelocity = tower.Velocity;
            UnityEngine.Vector2 point = AiSteering.LeadPoint(context.Car.Position, tower.Position, tower.Velocity);
            drive = AiSteering.Drive(context, point, 1f);
            return AiStateId.Intercept;
        }

        public void Exit(AiBrainContext context)
        {
            context.InterceptCooldown = DutyCooldownSeconds;
            context.InterceptTowerId = -1;
        }

        private static bool IsStillHooking(AiBrainContext context, CarState tower)
        {
            if (tower == null || !tower.IsAlive || tower.Phase != CarPhase.Normal || !tower.IsTowing)
            {
                return false;
            }

            CarState towed = context.Match.FindCar(tower.TowingId);
            return towed != null && towed.IsAlive && towed.Team == context.Car.Team;
        }
    }
}
