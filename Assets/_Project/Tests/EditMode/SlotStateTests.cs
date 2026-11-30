using MautKaKuva.Data;
using MautKaKuva.Simulation;
using MautKaKuva.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class SlotStateTests
    {
        private static EquippedWeapon Weapon(WeaponKind kind, int ammo, float duration, float cooldown)
        {
            WeaponData data = ScriptableObject.CreateInstance<WeaponData>();
            SerializedObject so = new SerializedObject(data);
            so.FindProperty("kind").enumValueIndex = (int)kind;
            so.FindProperty("ammo").intValue = ammo;
            so.FindProperty("duration").floatValue = duration;
            so.FindProperty("cooldown").floatValue = cooldown;
            so.ApplyModifiedPropertiesWithoutUndo();
            return new EquippedWeapon(data);
        }

        [Test]
        public void BoostIsReadyThenActiveThenCoolingThenReadyAgain()
        {
            EquippedWeapon boost = Weapon(WeaponKind.Boost, 0, 1.5f, 5f);
            Assert.AreEqual(SlotState.Ready, SlotCooldown.StateOf(boost));

            boost.Active.Start(1.5f);
            boost.Cooldown.Start(6.5f);
            Assert.AreEqual(SlotState.Active, SlotCooldown.StateOf(boost));
            Assert.AreEqual(1f, SlotCooldown.ActiveFraction(boost), 0.001f);

            boost.Active.Tick(2f);
            Assert.AreEqual(SlotState.Cooling, SlotCooldown.StateOf(boost));
            Assert.Greater(SlotCooldown.Unavailable(boost), 0.9f, "ring is nearly full right after the burst");

            boost.Cooldown.Tick(7f);
            Assert.AreEqual(SlotState.Ready, SlotCooldown.StateOf(boost));
            Assert.AreEqual(0f, SlotCooldown.Unavailable(boost), 0.001f);
        }

        [Test]
        public void AmmoWeaponsAreEmptyOnlyWhenOutOfAmmo()
        {
            EquippedWeapon gun = Weapon(WeaponKind.Projectile, 1, 0f, 0f);
            Assert.AreEqual(SlotState.Ready, SlotCooldown.StateOf(gun));

            gun.SpendAmmo();
            Assert.AreEqual(SlotState.Empty, SlotCooldown.StateOf(gun));
        }

        [Test]
        public void CoolingRingEmptiesAsTheCooldownRunsDown()
        {
            EquippedWeapon boost = Weapon(WeaponKind.Boost, 0, 1.5f, 5f);
            boost.Cooldown.Start(6.5f);
            float full = SlotCooldown.Unavailable(boost);
            boost.Cooldown.Tick(3.25f);
            float half = SlotCooldown.Unavailable(boost);

            Assert.AreEqual(1f, full, 0.001f);
            Assert.AreEqual(0.5f, half, 0.01f);
        }

        [Test]
        public void MeleeAndShieldStatesAreSensible()
        {
            Assert.AreEqual(SlotState.Ready, SlotCooldown.StateOf(Weapon(WeaponKind.Melee, 0, 0f, 0f)));
            EquippedWeapon shield = Weapon(WeaponKind.Shield, 0, 3f, 8f);
            shield.Active.Start(3f);
            Assert.AreEqual(SlotState.Active, SlotCooldown.StateOf(shield));
        }
    }
}
