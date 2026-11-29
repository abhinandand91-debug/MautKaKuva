using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class BoostPadState
    {
        public CountdownTimer Respawn;

        public int Id { get; }
        public Vector2 Position { get; }
        public float Radius { get; }
        public float Amount { get; }
        public float RespawnSeconds { get; }

        public BoostPadState(int id, Vector2 position, float radius, float amount, float respawnSeconds)
        {
            Id = id;
            Position = position;
            Radius = radius;
            Amount = amount;
            RespawnSeconds = respawnSeconds;
        }

        public bool IsAvailable => !Respawn.IsRunning;

        public bool IsBig => Amount >= 100f;

        public bool Contains(Vector2 point)
        {
            return (point - Position).sqrMagnitude <= Radius * Radius;
        }
    }
}
