using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class BombState
    {
        public CountdownTimer ArmTimer;

        public int Id { get; }
        public int OwnerId { get; }
        public CarTeam OwnerTeam { get; }
        public Vector2 Position { get; }
        public float Damage { get; }
        public float Radius { get; }
        public bool IsAlive { get; set; } = true;

        public BombState(int id, CarState owner, Vector2 position, float damage, float radius, float armSeconds)
        {
            Id = id;
            OwnerId = owner.Id;
            OwnerTeam = owner.Team;
            Position = position;
            Damage = damage;
            Radius = radius;
            ArmTimer.Start(armSeconds);
        }

        public bool IsArmed => !ArmTimer.IsRunning;
    }
}
