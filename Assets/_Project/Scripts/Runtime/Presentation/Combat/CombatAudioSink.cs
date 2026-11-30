using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public interface ICuePlayer
    {
        void Play(CombatCue cue, float volume);
    }

    public sealed class CombatAudioSink : ICombatFeedbackSink
    {
        private const float PlayerVolume = 1f;
        private const float OtherVolume = 0.55f;

        private readonly ICuePlayer player;

        public CombatAudioSink(ICuePlayer player)
        {
            this.player = player;
        }

        public void ShotFired(CarState shooter, Vector2 muzzle, Vector2 direction, bool freezeShot, bool byPlayer)
        {
            player.Play(freezeShot ? CombatCue.FireFreeze : CombatCue.FireGun, byPlayer ? PlayerVolume : OtherVolume);
        }

        public void ShotImpact(Vector2 position, HitFeedback kind, CarState victim, bool byPlayer, bool onPlayer)
        {
            CombatCue cue = kind == HitFeedback.Damage ? CombatCue.HitDamage : (kind == HitFeedback.Freeze ? CombatCue.HitFreeze : CombatCue.HitBlocked);
            player.Play(cue, byPlayer || onPlayer ? PlayerVolume : OtherVolume);
        }

        public void CarFroze(CarState car, bool isPlayer)
        {
            player.Play(CombatCue.FreezeOn, isPlayer ? PlayerVolume : OtherVolume);
        }

        public void CarThawed(CarState car, bool isPlayer)
        {
            player.Play(CombatCue.FreezeOff, isPlayer ? PlayerVolume : OtherVolume);
        }

        public void CarExploded(CarState car, bool killedByPlayer)
        {
            player.Play(CombatCue.Destroy, killedByPlayer ? PlayerVolume : OtherVolume);
        }

        public void CarsBumped(Vector2 position, float impulse, bool involvesPlayer)
        {
            player.Play(CombatCue.Collision, involvesPlayer ? PlayerVolume : OtherVolume * 0.6f);
        }
    }
}
