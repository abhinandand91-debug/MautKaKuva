namespace MautKaKuva.Flow
{
    public static class PauseState
    {
        public static bool IsPaused { get; set; }

        public static bool MatchActive { get; set; }

        public static void Reset()
        {
            IsPaused = false;
            MatchActive = false;
        }
    }
}
