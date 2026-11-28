using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class DamageApplier
    {
        private readonly MatchContext context;

        public DamageApplier(MatchContext context)
        {
            this.context = context;
        }

        public void Apply(CarState target, float amount, int attackerId)
        {
            if (!CanBeDamaged(target))
            {
                return;
            }

            target.Health = ClampedHealth(target, target.Health - amount);
            context.Events.RaiseDamageDealt(target, amount, attackerId);
        }

        private bool CanBeDamaged(CarState target)
        {
            if (!target.IsAlive)
            {
                return false;
            }

            if (target.Phase != CarPhase.Normal)
            {
                return false;
            }

            return !target.Invulnerable.IsRunning && !target.IsShielded();
        }

        private float ClampedHealth(CarState target, float health)
        {
            if (target.Team == CarTeam.Enemy)
            {
                return Mathf.Max(health, 1f);
            }

            return Mathf.Max(health, 0f);
        }
    }
}
