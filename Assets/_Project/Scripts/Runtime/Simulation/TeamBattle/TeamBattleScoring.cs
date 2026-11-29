using MautKaKuva.Data;

namespace MautKaKuva.Simulation
{
    public sealed class TeamBattleScoring
    {
        private readonly MatchContext context;
        private readonly TeamBattleData data;

        public TeamBattleScoring(MatchContext matchContext)
        {
            context = matchContext;
            data = matchContext.TeamBattle.Data;
            context.Events.CarFrozen += OnFrozen;
            context.Events.CarDestroyed += OnDestroyed;
            context.Events.TetherBroken += OnTetherBroken;
        }

        private void OnFrozen(CarState car)
        {
            CarState attacker = context.FindCar(car.LastAttackerId);

            if (attacker != null && context.AreHostile(attacker.Team, car.Team))
            {
                context.TeamBattle.AddScore(attacker.Team, data.FreezeScore);
            }
        }

        private void OnDestroyed(CarState victim, int killerId)
        {
            CarState killer = context.FindCar(killerId);
            CarTeam team = killer != null ? killer.Team : Opposite(victim.Team);
            context.TeamBattle.AddScore(team, data.DestroyScore);
            context.TeamBattle.AddElimination(team);
        }

        private void OnTetherBroken(CarState tower, CarState towed, int breakerId)
        {
            CarState breaker = context.FindCar(breakerId);

            if (breaker == null || !context.AreHostile(breaker.Team, tower.Team))
            {
                return;
            }

            context.TeamBattle.AddScore(breaker.Team, data.BreakTetherScore);

            if (breaker.Team == towed.Team)
            {
                context.TeamBattle.AddScore(breaker.Team, data.SaveTeammateScore);
            }
        }

        private static CarTeam Opposite(CarTeam team)
        {
            return team == CarTeam.Player ? CarTeam.Enemy : CarTeam.Player;
        }
    }
}
