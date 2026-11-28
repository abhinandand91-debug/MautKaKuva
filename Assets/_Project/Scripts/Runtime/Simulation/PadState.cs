using MautKaKuva.Data;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class PadState
    {
        public CountdownTimer KillTimer;

        public int Id { get; }
        public Vector2 Position { get; }
        public float Radius { get; }
        public HazardData Hazard { get; }
        public int VictimId { get; set; } = -1;

        public PadState(int id, Vector2 position, float radius, HazardData hazard)
        {
            Id = id;
            Position = position;
            Radius = radius;
            Hazard = hazard;
        }

        public bool HasVictim => VictimId >= 0;

        public bool Contains(Vector2 point)
        {
            return (point - Position).sqrMagnitude < Radius * Radius;
        }
    }
}
