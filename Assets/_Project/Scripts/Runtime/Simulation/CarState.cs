using System.Collections.Generic;
using MautKaKuva.Data;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class CarState
    {
        public CountdownTimer FreezeTimer;
        public CountdownTimer ContactCooldown;
        public CountdownTimer Invulnerable;
        public CarInput Input;

        public int Id { get; }
        public CarTeam Team { get; }
        public CarTuningData Tuning { get; }
        public float MaxHealth { get; }
        public float StartHealth { get; }
        public List<EquippedWeapon> Weapons { get; } = new List<EquippedWeapon>();

        public Vector2 Position;
        public Vector2 PreviousPosition;
        public float Heading;
        public float PreviousHeading;
        public float Speed;
        public float Health;
        public bool IsAlive = true;
        public CarPhase Phase = CarPhase.Normal;
        public int LastPusherId = -1;
        public bool FreezeHealsOnEscape = true;

        public CarState(int id, CarTeam team, CarTuningData tuning, float maxHealth, float startHealth)
        {
            Id = id;
            Team = team;
            Tuning = tuning;
            MaxHealth = maxHealth;
            StartHealth = startHealth;
            Health = startHealth;
        }

        public bool CanMove => IsAlive && Phase == CarPhase.Normal;

        public void SavePrevious()
        {
            PreviousPosition = Position;
            PreviousHeading = Heading;
        }

        public bool IsBoosting()
        {
            return ActiveWeapon(WeaponKind.Boost) != null;
        }

        public bool IsShielded()
        {
            return ActiveWeapon(WeaponKind.Shield) != null;
        }

        public bool IsFiring()
        {
            for (int i = 0; i < Weapons.Count; i++)
            {
                if (Weapons[i].IsFiring)
                {
                    return true;
                }
            }

            return false;
        }

        public float SpeedMultiplier()
        {
            EquippedWeapon boost = ActiveWeapon(WeaponKind.Boost);

            if (boost == null)
            {
                return 1f;
            }

            return boost.Data.SpeedMultiplier;
        }

        public float MeleeDamage()
        {
            float total = 0f;

            for (int i = 0; i < Weapons.Count; i++)
            {
                total += MeleeDamageOf(Weapons[i]);
            }

            return total * (1f + BoostBonus());
        }

        private float MeleeDamageOf(EquippedWeapon weapon)
        {
            if (weapon.Data.Kind != WeaponKind.Melee)
            {
                return 0f;
            }

            return weapon.Data.DamagePercent;
        }

        private float BoostBonus()
        {
            EquippedWeapon boost = ActiveWeapon(WeaponKind.Boost);

            if (boost == null)
            {
                return 0f;
            }

            return boost.Data.MeleeBonus;
        }

        private EquippedWeapon ActiveWeapon(WeaponKind kind)
        {
            for (int i = 0; i < Weapons.Count; i++)
            {
                if (Weapons[i].Data.Kind == kind && Weapons[i].Active.IsRunning)
                {
                    return Weapons[i];
                }
            }

            return null;
        }
    }
}
