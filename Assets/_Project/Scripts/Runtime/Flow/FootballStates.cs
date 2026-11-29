namespace MautKaKuva.Flow
{
    public sealed class FootballStates
    {
        public IGameState Setup { get; }
        public IGameState Playing { get; }
        public IGameState Result { get; }

        public FootballStates(FootballSession session, GameStateMachine machine)
        {
            Setup = new FootballSetupState(session, machine, this);
            Playing = new FootballPlayingState(session, machine, this);
            Result = new FootballResultState(session, machine, this);
        }
    }
}
