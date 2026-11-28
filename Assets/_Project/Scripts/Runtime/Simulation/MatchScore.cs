namespace MautKaKuva.Simulation
{
    public sealed class MatchScore
    {
        public int Kills { get; private set; }
        public int Points { get; private set; }

        public void AddKill(int points)
        {
            Kills++;
            Points += points;
        }
    }
}
