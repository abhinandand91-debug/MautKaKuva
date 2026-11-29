namespace MautKaKuva.Simulation
{
    public readonly struct ResultStats
    {
        public const float ParSeconds = 120f;

        public bool Won { get; }
        public int Kills { get; }
        public float Seconds { get; }
        public int LivesLeft { get; }
        public int MaxLives { get; }

        public ResultStats(bool won, int kills, float seconds, int livesLeft, int maxLives)
        {
            Won = won;
            Kills = kills;
            Seconds = seconds;
            LivesLeft = livesLeft;
            MaxLives = maxLives;
        }

        public int Stars
        {
            get
            {
                if (!Won)
                {
                    return 0;
                }

                int stars = 1;
                stars += LivesLeft >= MaxLives ? 1 : 0;
                stars += Seconds <= ParSeconds ? 1 : 0;
                return stars;
            }
        }
    }
}
