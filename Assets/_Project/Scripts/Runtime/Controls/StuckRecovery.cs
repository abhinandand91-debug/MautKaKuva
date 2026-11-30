using UnityEngine;

namespace MautKaKuva.Controls
{
    public sealed class StuckRecovery
    {
        private const float MinIntent = 0.35f;
        private const float CheckWindow = 0.8f;
        private const float MinProgress = 0.6f;
        private const float BackOffTime = 0.8f;
        private const float BackOffThrottle = 0.9f;

        private float pushTimer;
        private Vector2 anchor;
        private float backOffTimer;
        private float backOffSign;

        public bool BackingOff => backOffTimer > 0f;

        public Vector2 Apply(Vector2 drive, Vector2 position, float deltaTime)
        {
            if (backOffTimer > 0f)
            {
                backOffTimer -= deltaTime;
                return new Vector2(-drive.x, backOffSign * BackOffThrottle);
            }

            if (Mathf.Abs(drive.y) <= MinIntent)
            {
                pushTimer = 0f;
                return drive;
            }

            if (pushTimer <= 0f)
            {
                anchor = position;
            }

            pushTimer += deltaTime;

            if (pushTimer < CheckWindow)
            {
                return drive;
            }

            pushTimer = 0f;

            if ((position - anchor).magnitude >= MinProgress)
            {
                return drive;
            }

            backOffTimer = BackOffTime;
            backOffSign = -Mathf.Sign(drive.y);
            return new Vector2(-drive.x, backOffSign * BackOffThrottle);
        }

        public void Reset()
        {
            pushTimer = 0f;
            backOffTimer = 0f;
        }
    }
}
