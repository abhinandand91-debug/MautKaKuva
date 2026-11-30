using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public enum HitFeedback
    {
        Damage,
        Freeze,
        Blocked
    }

    public enum CombatCue
    {
        FireGun,
        FireFreeze,
        HitDamage,
        HitFreeze,
        HitBlocked,
        FreezeOn,
        FreezeOff,
        Destroy,
        Collision,
        LockOn,
        LockLost,
        BoostOn
    }

    public interface ICombatFeedbackSink
    {
        void ShotFired(CarState shooter, Vector2 muzzle, Vector2 direction, bool freezeShot, bool byPlayer);

        void ShotImpact(Vector2 position, HitFeedback kind, CarState victim, bool byPlayer, bool onPlayer);

        void CarFroze(CarState car, bool isPlayer);

        void CarThawed(CarState car, bool isPlayer);

        void CarExploded(CarState car, bool killedByPlayer);

        void CarsBumped(Vector2 position, float impulse, bool involvesPlayer);
    }
}
