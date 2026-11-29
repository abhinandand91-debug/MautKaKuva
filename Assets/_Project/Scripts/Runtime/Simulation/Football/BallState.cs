using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class BallState
    {
        public CountdownTimer TouchCooldown;
        public Vector2 Position;
        public Vector2 PreviousPosition;
        public Vector2 Velocity;
        public float Radius;
        public float Mass;
        public int LastTouchCarId = -1;

        public BallState(float radius, float mass)
        {
            Radius = radius;
            Mass = mass;
        }

        public void Reset()
        {
            Position = Vector2.zero;
            PreviousPosition = Vector2.zero;
            Velocity = Vector2.zero;
            LastTouchCarId = -1;
            TouchCooldown.Stop();
        }
    }
}
