using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class PadKillResolver
    {
        public void Resolve(MatchContext context, CarState victim)
        {
            victim.IsAlive = false;
            int killerId = victim.LastPusherId;

            if (context.TeamBattle != null)
            {
                context.Events.RaiseCarDestroyed(victim, killerId);
                return;
            }

            if (killerId == context.PlayerCarId)
            {
                RewardPlayer(context);
            }

            context.Events.RaiseCarDestroyed(victim, killerId);
        }

        private void RewardPlayer(MatchContext context)
        {
            context.Score.AddKill(context.Config.KillScore);
            CarState player = context.Player;

            if (player == null)
            {
                return;
            }

            player.Health = Mathf.Min(player.Health + context.Config.KillHeal, player.MaxHealth);
        }
    }
}
