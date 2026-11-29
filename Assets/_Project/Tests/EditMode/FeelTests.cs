using System.Collections.Generic;
using MautKaKuva.Data;
using MautKaKuva.Simulation;
using MautKaKuva.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class FeelTests
    {
        private sealed class FakeDisplay : IHintDisplay
        {
            public readonly List<string> Shown = new List<string>();

            public void Show(string text, float seconds)
            {
                Shown.Add(text);
            }

            public void Hide()
            {
            }
        }

        private sealed class FakeMemory : IHintMemory
        {
            private readonly HashSet<string> seen = new HashSet<string>();

            public bool HasSeen(string hintId)
            {
                return seen.Contains(hintId);
            }

            public void MarkSeen(string hintId)
            {
                seen.Add(hintId);
            }
        }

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
        public void BoostCooldownFractionShrinksOverTime()
        {
            EquippedWeapon boost = Weapon(WeaponKind.Boost, 0, 1.5f, 5f);
            boost.Cooldown.Start(6.5f);
            float full = SlotCooldown.Unavailable(boost);

            boost.Cooldown.Tick(3.25f);

            Assert.AreEqual(1f, full, 0.001f);
            Assert.AreEqual(0.5f, SlotCooldown.Unavailable(boost), 0.001f);
        }

        [Test]
        public void EmptyAmmoShowsFullyUnavailable()
        {
            EquippedWeapon gun = Weapon(WeaponKind.Projectile, 1, 0f, 0f);
            gun.SpendAmmo();

            Assert.AreEqual(1f, SlotCooldown.Unavailable(gun), 0.001f);
        }

        [Test]
        public void ReadyWeaponShowsNoOverlay()
        {
            EquippedWeapon gun = Weapon(WeaponKind.Projectile, 5, 0f, 0f);

            Assert.AreEqual(0f, SlotCooldown.Unavailable(gun), 0.001f);
        }

        [Test]
        public void ActiveEffectReportsRemainingFraction()
        {
            EquippedWeapon shield = Weapon(WeaponKind.Shield, 0, 4f, 6f);
            shield.Active.Start(4f);
            shield.Active.Tick(1f);

            Assert.IsTrue(SlotCooldown.IsActive(shield));
            Assert.AreEqual(0.75f, SlotCooldown.ActiveFraction(shield), 0.001f);
        }

        [Test]
        public void FrozenEnemyHintShowsOnlyOnce()
        {
            MatchContext context = TestData.Context();
            FakeDisplay display = new FakeDisplay();
            HintDirector director = new HintDirector(display, new FakeMemory());
            director.Begin(context);
            CarState first = TestData.Car(context, CarTeam.Enemy, Vector2.zero, 20f);
            CarState second = TestData.Car(context, CarTeam.Enemy, new Vector2(10f, 0f), 20f);

            context.Freezer.Freeze(first, 6f, true);
            context.Freezer.Freeze(second, 6f, true);

            Assert.AreEqual(1, display.Shown.Count);
        }

        [Test]
        public void PlayerTowHintShowsWhenPlayerHooksACar()
        {
            MatchContext context = TestData.Context();
            FakeDisplay display = new FakeDisplay();
            new HintDirector(display, new FakeMemory()).Begin(context);
            CarState player = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            context.PlayerCarId = player.Id;
            CarState enemy = TestData.Car(context, CarTeam.Enemy, new Vector2(0f, 2.6f), 20f);
            context.Freezer.Freeze(enemy, 6f, true);

            new TowSystem().Tick(context, 0.02f);

            Assert.AreEqual(2, display.Shown.Count);
        }

        [Test]
        public void SeenHintsAreNotShownAgain()
        {
            MatchContext context = TestData.Context();
            FakeDisplay display = new FakeDisplay();
            FakeMemory memory = new FakeMemory();
            memory.MarkSeen(HintDirector.FrozenId);
            new HintDirector(display, memory).Begin(context);
            CarState enemy = TestData.Car(context, CarTeam.Enemy, Vector2.zero, 20f);

            context.Freezer.Freeze(enemy, 6f, true);

            Assert.AreEqual(0, display.Shown.Count);
        }
    }
}
