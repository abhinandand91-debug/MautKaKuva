using System.Collections.Generic;

namespace MautKaKuva.Ai
{
    public sealed class AiCoordinator
    {
        private readonly Dictionary<int, int> holders = new Dictionary<int, int>();
        private readonly int maxAttackers;

        public AiCoordinator(int maxAttackers)
        {
            this.maxAttackers = maxAttackers;
        }

        public bool TryAcquire(int brainId, int targetId)
        {
            if (holders.TryGetValue(brainId, out int current) && current == targetId)
            {
                return true;
            }

            if (CountFor(targetId) >= maxAttackers)
            {
                return false;
            }

            holders[brainId] = targetId;
            return true;
        }

        public void Release(int brainId)
        {
            holders.Remove(brainId);
        }

        public int CountFor(int targetId)
        {
            int count = 0;

            foreach (KeyValuePair<int, int> pair in holders)
            {
                if (pair.Value == targetId)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
