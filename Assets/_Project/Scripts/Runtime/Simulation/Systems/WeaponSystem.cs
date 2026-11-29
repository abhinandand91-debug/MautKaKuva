using MautKaKuva.Data;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class WeaponSystem : ISimulationSystem
    {
        private const float BombArmSeconds = 0.6f;

        public void Tick(MatchContext context, float deltaTime)
        {
            for (int i = 0; i < context.Cars.Count; i++)
            {
                TickCar(context, context.Cars[i], deltaTime);
            }
        }

        private void TickCar(MatchContext context, CarState car, float deltaTime)
        {
            if (!car.IsAlive)
            {
                return;
            }

            TickTimers(car, deltaTime);

            if (car.Phase == CarPhase.Normal)
            {
                UseHeldSlots(context, car);
            }
        }

        private void TickTimers(CarState car, float deltaTime)
        {
            for (int i = 0; i < car.Weapons.Count; i++)
            {
                car.Weapons[i].Cooldown.Tick(deltaTime);
                car.Weapons[i].Active.Tick(deltaTime);
            }
        }

        private void UseHeldSlots(MatchContext context, CarState car)
        {
            for (int slot = 0; slot < car.Weapons.Count; slot++)
            {
                if (car.Input.IsSlotHeld(slot))
                {
                    Activate(context, car, car.Weapons[slot]);
                }
            }
        }

        private void Activate(MatchContext context, CarState car, EquippedWeapon weapon)
        {
            switch (weapon.Data.Kind)
            {
                case WeaponKind.Projectile:
                case WeaponKind.Freeze:
                    TryFire(context, car, weapon);
                    break;
                case WeaponKind.Boost:
                case WeaponKind.Shield:
                    TryStartTimedEffect(weapon);
                    break;
                case WeaponKind.Bomb:
                    TryDropBomb(context, car, weapon);
                    break;
            }
        }

        private void TryFire(MatchContext context, CarState car, EquippedWeapon weapon)
        {
            if (weapon.Cooldown.IsRunning || weapon.AmmoLeft <= 0)
            {
                return;
            }

            weapon.SpendAmmo();
            weapon.Cooldown.Start(weapon.Data.FireInterval);
            SpawnProjectile(context, car, weapon.Data);
        }

        private void SpawnProjectile(MatchContext context, CarState car, WeaponData data)
        {
            Vector2 direction = AngleUtil.Forward(car.Heading);
            Vector2 muzzle = car.Position + direction * (car.Radius + car.HalfSegment + 0.4f);
            float freezeSeconds = data.Kind == WeaponKind.Freeze ? data.Duration : 0f;
            int id = context.NextId();
            ProjectileState projectile = new ProjectileState(id, car, muzzle, direction, data.ProjectileSpeed, data.DamagePercent, data.Range, freezeSeconds);
            context.Projectiles.Add(projectile);
            context.Events.RaiseProjectileSpawned(projectile);
        }

        private void TryStartTimedEffect(EquippedWeapon weapon)
        {
            if (weapon.Cooldown.IsRunning)
            {
                return;
            }

            weapon.Active.Start(weapon.Data.Duration);
            weapon.Cooldown.Start(weapon.Data.Duration + weapon.Data.Cooldown);
        }

        private void TryDropBomb(MatchContext context, CarState car, EquippedWeapon weapon)
        {
            if (weapon.Cooldown.IsRunning || weapon.AmmoLeft <= 0)
            {
                return;
            }

            weapon.SpendAmmo();
            weapon.Cooldown.Start(weapon.Data.FireInterval);
            Vector2 behind = car.Position - AngleUtil.Forward(car.Heading) * (car.Radius + car.HalfSegment + 0.6f);
            BombState bomb = new BombState(context.NextId(), car, behind, weapon.Data.DamagePercent, weapon.Data.Range, BombArmSeconds);
            context.Bombs.Add(bomb);
            context.Events.RaiseBombSpawned(bomb);
        }
    }
}
