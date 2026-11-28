namespace MautKaKuva.Simulation
{
    public interface ICarInputSource
    {
        CarInput Read(CarState car, MatchContext context, float deltaTime);
    }
}
