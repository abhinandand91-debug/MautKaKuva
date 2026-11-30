using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class CombatHudSink : ICombatFeedbackSink
    {
        private readonly HitMarkerView marker;

        public CombatHudSink(HitMarkerView marker)
        {
            this.marker = marker;
        }

        public void ShotFired(CarState shooter, Vector2 muzzle, Vector2 direction, bool freezeShot, bool byPlayer)
        {
        }

        public void ShotImpact(Vector2 position, HitFeedback kind, CarState victim, bool byPlayer, bool onPlayer)
        {
            if (byPlayer && !onPlayer)
            {
                marker.Show(kind);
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
