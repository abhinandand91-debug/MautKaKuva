namespace MautKaKuva.Flow
{
    public sealed class GameStateMachine
    {
        private IGameState current;

        public void Change(IGameState next)
        {
            if (current != null)
            {
                current.Exit();
            }

            current = next;
            current.Enter();
        }

        public void Tick()
        {
            if (current != null)
            {
                current.Tick();
            }
        }

        public void FixedTick()
        {
            if (current != null)
            {
                current.FixedTick();
            }
        }
    }
}
