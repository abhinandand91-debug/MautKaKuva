namespace MautKaKuva.Flow
{
    public sealed class TeamBattleStates
    {
        public IGameState Playing { get; }
        public IGameState Result { get; }

        public TeamBattleStates(TeamBattleSession session, GameStateMachine machine)
        {
            Playing = new TeamBattlePlayingState(session, machine, this);
            Result = new TeamBattleResultState(session, machine, this);
        }
    }
}
