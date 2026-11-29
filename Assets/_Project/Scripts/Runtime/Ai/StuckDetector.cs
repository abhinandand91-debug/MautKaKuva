using UnityEngine;

namespace MautKaKuva.Ai
{
    public struct StuckDetector
    {
        private const float WindowSeconds = 1.2f;
        private const float MinProgress = 1.5f;

        private Vector2 anchor;
        private float time;

        public bool Step(Vector2 position, float deltaTime, bool tryingToMove)
        {
            if (!tryingToMove)
            {
                Reset(position);
                return false;
            }

            time += deltaTime;

            if ((position - anchor).magnitude > MinProgress)
            {
                Reset(position);
                return false;
            }

            if (time < WindowSeconds)
            {
                return false;
            }

            Reset(position);
            return true;
        }

        public void Reset(Vector2 position)
        {
            anchor = position;
            time = 0f;
        }
    }
}
