using System;
using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class CombatVehicleSink : ICombatFeedbackSink
    {
        private readonly Func<int, CarView> viewOf;

        public CombatVehicleSink(Func<int, CarView> viewOf)
        {
            this.viewOf = viewOf;
        }

        public void ShotFired(CarState shooter, Vector2 muzzle, Vector2 direction, bool freezeShot, bool byPlayer)
        {
            CarView view = shooter != null ? viewOf(shooter.Id) : null;

            if (view != null)
            {
                view.FireRecoil();
            }
        }

        public void ShotImpact(Vector2 position, HitFeedback kind, CarState victim, bool byPlayer, bool onPlayer)
        {
            if (kind != HitFeedback.Damage)
            {
                return;
            }

            CarView view = viewOf(victim.Id);

            if (view != null)
            {
                view.HitFlash();
            }
        }

        public void CarFroze(CarState car, bool isPlayer)
        {
        }

        public void CarThawed(CarState car, bool isPlayer)
        {
        }

        public void CarExploded(CarState car, bool killedByPlayer)
        {
        }

        public void CarsBumped(Vector2 position, float impulse, bool involvesPlayer)
        {
        }
    }
}
