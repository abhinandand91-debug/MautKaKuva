using UnityEngine;

namespace MautKaKuva.Data
{
    [CreateAssetMenu(menuName = "MautKaKuva/Weapon", fileName = "Weapon")]
    public sealed class WeaponData : ScriptableObject
    {
        [SerializeField] private string weaponId;
        [SerializeField] private string displayName;
        [SerializeField] private WeaponKind kind;
        [SerializeField] private float damagePercent;
        [SerializeField] private float healthCost;
        [SerializeField] private int unlockAtLevel = 1;

        [Header("Projectile")]
        [SerializeField] private int ammo;
        [SerializeField] private float fireInterval = 0.3f;
        [SerializeField] private float projectileSpeed = 30f;
        [SerializeField] private float range = 25f;

        [Header("Boost")]
        [SerializeField] private float duration = 1.5f;
        [SerializeField] private float cooldown = 5f;
        [SerializeField] private float speedMultiplier = 1.6f;
        [SerializeField] private float accelerationMultiplier = 1f;
        [SerializeField] private float meleeBonus = 0.1f;

        public string WeaponId => weaponId;
        public string DisplayName => displayName;
        public WeaponKind Kind => kind;
        public float DamagePercent => damagePercent;
        public float HealthCost => healthCost;
        public int UnlockAtLevel => unlockAtLevel;
        public int Ammo => ammo;
        public float FireInterval => fireInterval;
        public float ProjectileSpeed => projectileSpeed;
        public float Range => range;
        public float Duration => duration;
        public float Cooldown => cooldown;
        public float SpeedMultiplier => speedMultiplier;
        public float AccelerationMultiplier => accelerationMultiplier;
        public float MeleeBonus => meleeBonus;
    }
}
