namespace MautKaKuva.Simulation
{
    public sealed class PlayerLifeSystem : ISimulationSystem
    {
        public void Tick(MatchContext context, float deltaTime)
        {
            CarState player = context.Player;

            if (player == null || !player.IsAlive || player.Health > 0f)
            {
                return;
            }

            context.PlayerLives--;
            context.Events.RaisePlayerDied(player, context.PlayerLives);

            if (context.PlayerLives > 0)
            {
                Respawn(context, player);
            }
        }

        private void Respawn(MatchContext context, CarState player)
        {
            player.Position = context.PlayerSpawn;
            player.PreviousPosition = player.Position;
            player.Heading = 0f;
            player.PreviousHeading = 0f;
            player.TurretYaw = 0f;
            player.PreviousTurretYaw = 0f;
            player.Stop();
            player.ForceDropTow();
            player.Health = player.StartHealth;
            player.Invulnerable.Start(context.Config.RespawnInvulnerability);
            context.Events.RaisePlayerRespawned(player);
        }
    }
}
