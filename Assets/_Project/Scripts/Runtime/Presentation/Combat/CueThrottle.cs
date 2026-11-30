namespace MautKaKuva.Presentation
{
    public sealed class CueThrottle
    {
        private readonly float[] lastTimes;
        private readonly float[] gaps;

        public CueThrottle()
        {
            int count = System.Enum.GetValues(typeof(CombatCue)).Length;
            lastTimes = new float[count];
            gaps = new float[count];

            for (int i = 0; i < count; i++)
            {
                lastTimes[i] = -100f;
                gaps[i] = 0.08f;
            }

            gaps[(int)CombatCue.FireGun] = 0.05f;
            gaps[(int)CombatCue.FireFreeze] = 0.1f;
            gaps[(int)CombatCue.HitDamage] = 0.05f;
            gaps[(int)CombatCue.HitFreeze] = 0.1f;
            gaps[(int)CombatCue.FreezeOn] = 0.2f;
            gaps[(int)CombatCue.FreezeOff] = 0.2f;
            gaps[(int)CombatCue.Destroy] = 0.1f;
            gaps[(int)CombatCue.Collision] = 0.12f;
            gaps[(int)CombatCue.LockOn] = 0.3f;
            gaps[(int)CombatCue.LockLost] = 0.3f;
            gaps[(int)CombatCue.BoostOn] = 0.5f;
        }

        public bool Allow(CombatCue cue, float now)
        {
            int index = (int)cue;

            if (now - lastTimes[index] < gaps[index])
            {
                return false;
            }

            lastTimes[index] = now;
            return true;
        }
    }
}
