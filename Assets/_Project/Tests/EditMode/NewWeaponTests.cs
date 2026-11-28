using MautKaKuva.Data;
using MautKaKuva.Simulation;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class NewWeaponTests
    {
        private const float Step = 0.02f;

        private static WeaponData Weapon(WeaponKind kind, float damage, float cost, int ammo, float range, float duration, float cooldown)
        {
            WeaponData weapon = ScriptableObject.CreateInstance<WeaponData>();
            SerializedObject so = new SerializedObject(weapon);
            so.FindProperty("kind").enumValueIndex = (int)kind;
            so.FindProperty("damagePercent").floatValue = damage;
            so.FindProperty("healthCost").floatValue = cost;
            so.FindProperty("ammo").intValue = ammo;
            so.FindProperty("range").floatValue = range;
            so.FindProperty("duration").floatValue = duration;
            so.FindProperty("cooldown").floatValue = cooldown;
            so.FindProperty("fireInterval").floatValue = 1f;
            so.FindProperty("projectileSpeed").floatValue = 30f;
            so.ApplyModifiedPropertiesWithoutUndo();
            return weapon;
        }

        private static void Hold(CarState car)
        {
            car.Input = new CarInput { Slot0 = true };
        }

        [Test]
        public void FlameDamagesEnemyInFront()
        {
            MatchContext context = TestData.Context();
            CarState player = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            CarState enemy = TestData.Car(context, CarTeam.Enemy, new Vector2(0f, 4f), 100f);
            player.Weapons.Add(new EquippedWeapon(Weapon(WeaponKind.Fire, 10f, 30f, 0, 7f, 120f, 0f)));
            Hold(player);
            FlameSystem system = new FlameSystem();

            for (int i = 0; i < 50; i++)
            {
                system.Tick(context, Step);
            }

            Assert.Less(enemy.Health, 95f);
            Assert.IsTrue(player.IsFiring());
        }

        [Test]
        public void FlameMissesEnemyBehind()
        {
            MatchContext context = TestData.Context();
            CarState player = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            CarState enemy = TestData.Car(context, CarTeam.Enemy, new Vector2(0f, -4f), 100f);
            player.Weapons.Add(new EquippedWeapon(Weapon(WeaponKind.Fire, 10f, 30f, 0, 7f, 120f, 0f)));
            Hold(player);
            new FlameSystem().Tick(context, 1f);
            Assert.AreEqual(100f, enemy.Health, 0.01f);
        }

        [Test]
        public void ShieldBlocksDamageWhileActive()
        {
            MatchContext context = TestData.Context();
            CarState player = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            player.Weapons.Add(new EquippedWeapon(Weapon(WeaponKind.Shield, 0f, 20f, 0, 0f, 20f, 300f)));
            Hold(player);
            new WeaponSystem().Tick(context, Step);
            context.Damage.Apply(player, 40f, 99);
            Assert.AreEqual(100f, player.Health, 0.01f);
            Assert.IsFalse(player.IsBoosting());
        }

        [Test]
        public void ShieldWearsOffAfterDuration()
        {
            MatchContext context = TestData.Context();
            CarState player = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            player.Weapons.Add(new EquippedWeapon(Weapon(WeaponKind.Shield, 0f, 20f, 0, 0f, 2f, 300f)));
            Hold(player);
            WeaponSystem system = new WeaponSystem();
            system.Tick(context, Step);
            player.Input = new CarInput();
            system.Tick(context, 2.5f);
            context.Damage.Apply(player, 40f, 99);
            Assert.AreEqual(60f, player.Health, 0.01f);
        }

        [Test]
        public void FreezeShotFreezesEnemyWithoutHeal()
        {
            MatchContext context = TestData.Context();
            CarState player = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            CarState enemy = TestData.Car(context, CarTeam.Enemy, new Vector2(0f, 5f), 80f);
            player.Weapons.Add(new EquippedWeapon(Weapon(WeaponKind.Freeze, 0f, 25f, 5, 26f, 10f, 0f)));
            Hold(player);
            new WeaponSystem().Tick(context, Step);
            ProjectileSystem projectiles = new ProjectileSystem();

            for (int i = 0; i < 40; i++)
            {
                projectiles.Tick(context, Step);
            }

            Assert.AreEqual(CarPhase.Frozen, enemy.Phase);
            new FreezeSystem().Tick(context, 11f);
            Assert.AreEqual(CarPhase.Normal, enemy.Phase);
            Assert.AreEqual(80f, enemy.Health, 0.01f);
        }

        [Test]
        public void GroundBombHurtsEnemyThatDrivesOver()
        {
            MatchContext context = TestData.Context();
            CarState player = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            CarState enemy = TestData.Car(context, CarTeam.Enemy, new Vector2(0f, -2f), 100f);
            player.Weapons.Add(new EquippedWeapon(Weapon(WeaponKind.Bomb, 50f, 15f, 2, 3f, 0f, 0f)));
            Hold(player);
            new WeaponSystem().Tick(context, Step);
            BombSystem bombs = new BombSystem();
            bombs.Tick(context, 1f);
            Assert.AreEqual(50f, enemy.Health, 0.01f);
            Assert.AreEqual(1, player.Weapons[0].AmmoLeft);
        }

        [Test]
        public void HealthLockMakesLoadoutFree()
        {
            Loadout loadout = new Loadout(2);
            loadout.Toggle(Weapon(WeaponKind.HealthLock, 0f, 0f, 0, 0f, 0f, 0f), 200f);
            loadout.Toggle(Weapon(WeaponKind.Projectile, 5f, 55f, 100, 20f, 0f, 0f), 200f);
            Assert.AreEqual(0f, loadout.TotalCost(), 0.01f);
        }
    }
}
