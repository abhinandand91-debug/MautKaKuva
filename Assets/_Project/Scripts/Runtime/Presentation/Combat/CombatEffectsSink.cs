using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class CombatEffectsSink : ICombatFeedbackSink
    {
        private const float EffectHeight = 0.8f;

        private readonly ParticleBurstPool muzzle;
        private readonly ParticleBurstPool freezeMuzzle;
        private readonly ParticleBurstPool spark;
        private readonly ParticleBurstPool freezeBurst;
        private readonly ParticleBurstPool blocked;
        private readonly ParticleBurstPool explosion;
        private readonly ParticleBurstPool thaw;

        public CombatEffectsSink(Transform parent, Material material)
        {
            muzzle = new ParticleBurstPool(parent, "Muzzle", new BurstStyle(new Color(1f, 0.85f, 0.4f), 6, 5f, 0.35f, 0.1f, 18f), 10, material);
            freezeMuzzle = new ParticleBurstPool(parent, "FreezeMuzzle", new BurstStyle(new Color(0.5f, 0.9f, 1f), 8, 6f, 0.4f, 0.16f, 22f), 4, material);
            spark = new ParticleBurstPool(parent, "Spark", new BurstStyle(new Color(1f, 0.6f, 0.15f), 10, 7f, 0.3f, 0.25f, 60f), 12, material);
            freezeBurst = new ParticleBurstPool(parent, "FreezeBurst", new BurstStyle(new Color(0.55f, 0.95f, 1f), 22, 5f, 0.5f, 0.55f, 80f), 4, material);
            blocked = new ParticleBurstPool(parent, "Blocked", new BurstStyle(new Color(0.75f, 0.8f, 0.9f), 6, 5f, 0.22f, 0.18f, 40f), 6, material);
            explosion = new ParticleBurstPool(parent, "Explosion", new BurstStyle(new Color(1f, 0.5f, 0.12f), 32, 9f, 0.9f, 0.7f, 90f), 5, material);
            thaw = new ParticleBurstPool(parent, "Thaw", new BurstStyle(new Color(0.85f, 1f, 1f), 14, 4f, 0.35f, 0.4f, 70f), 4, material);
        }

        public int ActiveEffects => muzzle.ActiveCount + freezeMuzzle.ActiveCount + spark.ActiveCount + freezeBurst.ActiveCount + blocked.ActiveCount + explosion.ActiveCount + thaw.ActiveCount;

        public int ExplosionActive => explosion.ActiveCount;

        public int PoolCapacity => muzzle.Capacity + freezeMuzzle.Capacity + spark.Capacity + freezeBurst.Capacity + blocked.Capacity + explosion.Capacity + thaw.Capacity;

        public void StopAll()
        {
            muzzle.StopAll();
            freezeMuzzle.StopAll();
            spark.StopAll();
            freezeBurst.StopAll();
            blocked.StopAll();
            explosion.StopAll();
            thaw.StopAll();
        }

        public void ShotFired(CarState shooter, Vector2 position, Vector2 direction, bool freezeShot, bool byPlayer)
        {
            Vector3 forward = new Vector3(direction.x, 0f, direction.y);
            ParticleBurstPool pool = freezeShot ? freezeMuzzle : muzzle;
            pool.Play(MathUtil.ToWorld(position) + Vector3.up * EffectHeight, forward);
        }

        public void ShotImpact(Vector2 position, HitFeedback kind, CarState victim, bool byPlayer, bool onPlayer)
        {
            Vector3 point = MathUtil.ToWorld(position) + Vector3.up * EffectHeight;
            ParticleBurstPool pool = kind == HitFeedback.Damage ? spark : (kind == HitFeedback.Freeze ? freezeBurst : blocked);
            pool.Play(point, Vector3.up);
        }

        public void CarFroze(CarState car, bool isPlayer)
        {
        }

        public void CarThawed(CarState car, bool isPlayer)
        {
            thaw.Play(MathUtil.ToWorld(car.Position) + Vector3.up * EffectHeight, Vector3.up);
        }

        public void CarExploded(CarState car, bool killedByPlayer)
        {
            explosion.Play(MathUtil.ToWorld(car.Position) + Vector3.up * EffectHeight, Vector3.up);
        }

        public void CarsBumped(Vector2 position, float impulse, bool involvesPlayer)
        {
            spark.Play(MathUtil.ToWorld(position) + Vector3.up * EffectHeight, Vector3.up);
        }
    }
}
