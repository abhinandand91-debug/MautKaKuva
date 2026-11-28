using MautKaKuva.Data;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Simulation
{
    public sealed class EquippedWeapon
    {
        public CountdownTimer Cooldown;
        public CountdownTimer Active;

        public WeaponData Data { get; }
        public int AmmoLeft { get; private set; }
        public float FuelLeft { get; private set; }
        public bool IsFiring { get; set; }

        public EquippedWeapon(WeaponData data)
        {
            Data = data;
            AmmoLeft = data.Ammo;

            if (data.Kind == WeaponKind.Fire)
            {
                FuelLeft = data.Duration;
            }
        }

        public void SpendAmmo()
        {
            AmmoLeft--;
        }

        public void SpendFuel(float seconds)
        {
            FuelLeft = Mathf.Max(0f, FuelLeft - seconds);
        }
    }
}
