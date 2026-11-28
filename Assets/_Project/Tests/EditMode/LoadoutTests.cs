using MautKaKuva.Data;
using MautKaKuva.Simulation;
using NUnit.Framework;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class LoadoutTests
    {
        private static WeaponData Weapon(float cost)
        {
            WeaponData weapon = ScriptableObject.CreateInstance<WeaponData>();
            UnityEditor.SerializedObject so = new UnityEditor.SerializedObject(weapon);
            so.FindProperty("healthCost").floatValue = cost;
            so.ApplyModifiedPropertiesWithoutUndo();
            return weapon;
        }

        [Test]
        public void TotalCostSumsItems()
        {
            Loadout loadout = new Loadout(2);
            loadout.Toggle(Weapon(10f), 200f);
            loadout.Toggle(Weapon(50f), 200f);
            Assert.AreEqual(60f, loadout.TotalCost(), 0.01f);
        }

        [Test]
        public void ThirdItemIsRejected()
        {
            Loadout loadout = new Loadout(2);
            loadout.Toggle(Weapon(10f), 200f);
            loadout.Toggle(Weapon(10f), 200f);
            bool added = loadout.Toggle(Weapon(10f), 200f);
            Assert.IsFalse(added);
            Assert.AreEqual(2, loadout.Items.Count);
        }

        [Test]
        public void ToggleTwiceRemovesItem()
        {
            Loadout loadout = new Loadout(2);
            WeaponData weapon = Weapon(10f);
            loadout.Toggle(weapon, 200f);
            loadout.Toggle(weapon, 200f);
            Assert.AreEqual(0, loadout.Items.Count);
        }

        [Test]
        public void CostBeyondHealthIsRejected()
        {
            Loadout loadout = new Loadout(2);
            loadout.Toggle(Weapon(150f), 200f);
            bool added = loadout.Toggle(Weapon(60f), 200f);
            Assert.IsFalse(added);
        }
    }
}
