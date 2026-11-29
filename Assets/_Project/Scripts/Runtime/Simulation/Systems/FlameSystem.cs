using MautKaKuva.Data;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class FlameSystem : ISimulationSystem
    {
        private const float ConeDot = 0.82f;

        public void Tick(MatchContext context, float deltaTime)
        {
            for (int i = 0; i < context.Cars.Count; i++)
            {
                TickCar(context, context.Cars[i], deltaTime);
            }
        }

        private void TickCar(MatchContext context, CarState car, float deltaTime)
        {
            for (int slot = 0; slot < car.Weapons.Count; slot++)
            {
                EquippedWeapon weapon = car.Weapons[slot];

                if (weapon.Data.Kind == WeaponKind.Fire)
                {
                    TickFlame(context, car, weapon, car.Input.IsSlotHeld(slot), deltaTime);
                }
            }
        }

        private void TickFlame(MatchContext context, CarState car, EquippedWeapon weapon, bool held, float deltaTime)
        {
            weapon.IsFiring = held && car.CanMove && weapon.FuelLeft > 0f;

            if (!weapon.IsFiring)
            {
                return;
            }

            weapon.SpendFuel(deltaTime);
            BurnTargets(context, car, weapon.Data, deltaTime);
        }

        private void BurnTargets(MatchContext context, CarState car, WeaponData data, float deltaTime)
        {
            Vector2 forward = AngleUtil.Forward(car.Heading);

            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState other = context.Cars[i];

                if (IsInFlame(context, car, other, forward, data.Range))
                {
                    context.Damage.Apply(other, data.DamagePercent * deltaTime, car.Id);
                }
            }
        }

        private bool IsInFlame(MatchContext context, CarState car, CarState other, Vector2 forward, float range)
        {
            if (other.Id == car.Id || !other.IsAlive || !context.AreHostile(car.Team, other.Team))
            {
                return false;
            }

            Vector2 toOther = other.Position - car.Position;
            float distance = toOther.magnitude;

            if (distance > range + other.Radius + other.HalfSegment || distance < 0.0001f)
            {
                return false;
            }

            return Vector2.Dot(forward, toOther / distance) > ConeDot;
        }
    }
}
