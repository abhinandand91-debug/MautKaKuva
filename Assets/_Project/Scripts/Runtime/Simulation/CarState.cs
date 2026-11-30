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
        public CountdownTimer TowCooldown;
        public CountdownTimer DashCooldown;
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
        public float TurretYaw;
        public float PreviousTurretYaw;
        public float Speed;
        public Vector2 Velocity;
        public float Health;
        public bool IsAlive = true;
        public CarPhase Phase = CarPhase.Normal;
        public int LastPusherId = -1;
        public bool FreezeHealsOnEscape = true;
        public float FreezeLength;
        public int TowedById = -1;
        public int TowingId = -1;
        public float SpeedScale = 1f;
        public float Boost;
        public bool BoostActive;
        public bool DashWasHeld;
        public float BoostSpeedFactor = 1f;
        public float BoostAccelFactor = 1f;
        public float TowHealthMark;
        public float TetherStress;
        public float AppliedSteer;
        public float YawRate;
        public float LongitudinalAccel;
        public float TipLoad;
        public float DamageScale = 1f;
        public string VehicleId = string.Empty;
        public float TowCapacityScale = 1f;
        public CountdownTimer TipTimer;
        public int LastAttackerId = -1;

        public CarState(int id, CarTeam team, CarTuningData tuning, float maxHealth, float startHealth)
        {
            Id = id;
            Team = team;
            Tuning = tuning;
            MaxHealth = maxHealth;
            StartHealth = startHealth;
            Health = startHealth;
        }

        public float Radius => Tuning.Radius;
        public float HalfSegment => Tuning.SegmentHalfLength;
        public bool IsTipped => TipTimer.IsRunning;
        public bool IsTowing => TowingId >= 0;
        public bool IsTowed => TowedById >= 0;
        public bool CanMove => IsAlive && Phase == CarPhase.Normal;

        public void ForceDropTow()
        {
            TowHealthMark = float.MaxValue;
        }

        public void Stop()
        {
            Speed = 0f;
            Velocity = Vector2.zero;
            YawRate = 0f;
        }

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

        public float EffectiveThrottle()
        {
            return BoostActive && Input.Throttle > -0.05f ? Mathf.Max(Input.Throttle, 1f) : Input.Throttle;
        }

        public float TowAccelScale = 1f;

        public float AccelerationFactor()
        {
            float boost = BoostActive ? BoostAccelFactor : 1f;
            EquippedWeapon boostWeapon = ActiveWeapon(WeaponKind.Boost);

            if (boostWeapon != null)
            {
                boost *= boostWeapon.Data.AccelerationMultiplier;
            }

            return boost * TowAccelScale;
        }

        public float SpeedMultiplier()
        {
            if (BoostActive)
            {
                return BoostSpeedFactor * SpeedScale;
            }

            EquippedWeapon boost = ActiveWeapon(WeaponKind.Boost);

            if (boost == null)
            {
                return SpeedScale;
            }

            return boost.Data.SpeedMultiplier * SpeedScale;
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
