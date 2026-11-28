namespace MautKaKuva.Utils
{
    public struct CountdownTimer
    {
        public float Remaining { get; private set; }

        public bool IsRunning => Remaining > 0f;

        public void Start(float seconds)
        {
            Remaining = seconds;
        }

        public void Stop()
        {
            Remaining = 0f;
        }

        public bool Tick(float deltaTime)
        {
            if (Remaining <= 0f)
            {
                return false;
            }

            Remaining -= deltaTime;

            if (Remaining > 0f)
            {
                return false;
            }

            Remaining = 0f;
            return true;
        }
    }
}
