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

        public bool Apply(CarState target, float amount, int attackerId)
        {
            if (!CanBeDamaged(target))
            {
                return false;
            }

            amount *= ScaleFor(target, attackerId);
            target.Health = ClampedHealth(target, target.Health - amount);
            target.LastAttackerId = attackerId;
            context.Events.RaiseDamageDealt(target, amount, attackerId);
            return true;
        }

        private float ScaleFor(CarState target, int attackerId)
        {
            CarState attacker = context.FindCar(attackerId);
            float dealt = attacker != null ? attacker.DamageScale : 1f;
            return dealt * target.Tuning.DamageTakenScale;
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
            if (target.Team == CarTeam.Enemy || context.TeamBattle != null)
            {
                return Mathf.Max(health, 1f);
            }

            return Mathf.Max(health, 0f);
        }
    }
}
