using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class ProjectileState
    {
        public int Id { get; }
        public int OwnerId { get; }
        public CarTeam OwnerTeam { get; }
        public Vector2 Direction { get; }
        public float Speed { get; }
        public float Damage { get; }
        public float FreezeSeconds { get; }

        public Vector2 Position;
        public Vector2 PreviousPosition;
        public float RangeLeft;
        public bool IsAlive = true;

        public ProjectileState(int id, CarState owner, Vector2 position, Vector2 direction, float speed, float damage, float range, float freezeSeconds)
        {
            Id = id;
            OwnerId = owner.Id;
            OwnerTeam = owner.Team;
            Position = position;
            PreviousPosition = position;
            Direction = direction;
            Speed = speed;
            Damage = damage;
            FreezeSeconds = freezeSeconds;
            RangeLeft = range;
        }
    }
}
