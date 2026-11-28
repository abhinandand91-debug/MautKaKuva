namespace MautKaKuva.Flow
{
    public interface IGameState
    {
        void Enter();

        void Exit();

        void Tick();

        void FixedTick();
    }
}
