namespace MautKaKuva.Flow
{
    public sealed class GameStates
    {
        public IGameState Loadout { get; }
        public IGameState Playing { get; }
        public IGameState Result { get; }

        public GameStates(GameSession session, GameStateMachine machine)
        {
            Loadout = new LoadoutState(session, machine, this);
            Playing = new PlayingState(session, machine, this);
            Result = new ResultState(session, machine, this);
        }
    }
}
