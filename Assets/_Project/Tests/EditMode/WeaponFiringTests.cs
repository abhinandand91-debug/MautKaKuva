using MautKaKuva.Data;
using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class WeaponFiringTests
    {
        private const float Step = 0.02f;

        private static WeaponData Weapon(WeaponKind kind, float damage, int ammo, float interval, float speed, float range)
        {
            WeaponData weapon = ScriptableObject.CreateInstance<WeaponData>();
            SerializedObject so = new SerializedObject(weapon);
            so.FindProperty("kind").enumValueIndex = (int)kind;
            so.FindProperty("damagePercent").floatValue = damage;
            so.FindProperty("ammo").intValue = ammo;
            so.FindProperty("fireInterval").floatValue = interval;
            so.FindProperty("projectileSpeed").floatValue = speed;
            so.FindProperty("range").floatValue = range;
            so.FindProperty("duration").floatValue = 3f;
            so.ApplyModifiedPropertiesWithoutUndo();
            return weapon;
        }

        private static MatchContext Setup(out CarState shooter, WeaponData weapon)
        {
            MatchContext context = TestData.Context();
            shooter = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            context.PlayerCarId = shooter.Id;
            shooter.Heading = AngleUtil.HeadingOf(Vector2.up);
            shooter.Weapons.Add(new EquippedWeapon(weapon));
            return context;
        }

        private static CarState Enemy(MatchContext context, Vector2 position)
        {
            return TestData.Car(context, CarTeam.Enemy, position, 100f);
        }

        private static void Tick(MatchContext context, int steps, WeaponSystem weapons = null, ProjectileSystem projectiles = null, CleanupSystem cleanup = null)
        {
            for (int i = 0; i < steps; i++)
            {
                weapons?.Tick(context, Step);
                projectiles?.Tick(context, Step);
                cleanup?.Tick(context, Step);
            }
        }

        private static void Settle(MatchContext context, int steps = 60)
        {
            TurretSystem turret = new TurretSystem();

            for (int i = 0; i < steps; i++)
            {
                turret.Tick(context, Step);
            }
        }

        private static float MissDistance(ProjectileState shot, Vector2 point)
        {
            Vector2 toPoint = point - shot.Position;
            float along = Mathf.Max(0f, Vector2.Dot(toPoint, shot.Direction));
            return (toPoint - shot.Direction * along).magnitude;
        }

        private static void Aim(CarState shooter, CarState target)
        {
            shooter.Input.HasAim = true;
            shooter.Input.AimTargetId = target.Id;
        }

        [Test]
        public void FiresOnlyWhileFireIsHeld()
        {
            MatchContext context = Setup(out CarState shooter, Weapon(WeaponKind.Projectile, 5f, 50, 0.1f, 30f, 30f));
            WeaponSystem weapons = new WeaponSystem();

            Tick(context, 100, weapons);
            Assert.AreEqual(0, context.Projectiles.Count);

            shooter.Input.Slot0 = true;
            Tick(context, 1, weapons);
            Assert.AreEqual(1, context.Projectiles.Count);
        }

        [Test]
        public void LockedTargetAloneNeverFires()
        {
            MatchContext context = Setup(out CarState shooter, Weapon(WeaponKind.Projectile, 5f, 50, 0.1f, 30f, 30f));
            CarState enemy = Enemy(context, new Vector2(0f, 12f));
            Aim(shooter, enemy);

            Tick(context, 300, new WeaponSystem());

            Assert.AreEqual(0, context.Projectiles.Count);
        }

        [Test]
        public void CooldownIsEnforcedBetweenShots()
        {
            MatchContext context = Setup(out CarState shooter, Weapon(WeaponKind.Projectile, 5f, 50, 0.5f, 30f, 30f));
            shooter.Input.Slot0 = true;
            WeaponSystem weapons = new WeaponSystem();

            Tick(context, 1, weapons);
            Tick(context, 20, weapons);
            Assert.AreEqual(1, context.Projectiles.Count, "second shot must wait for the 0.5 s interval");

            Tick(context, 10, weapons);
            Assert.AreEqual(2, context.Projectiles.Count);
        }

        [Test]
        public void AmmoIsSpentExactlyOncePerShot()
        {
            MatchContext context = Setup(out CarState shooter, Weapon(WeaponKind.Projectile, 5f, 5, 1f, 30f, 30f));
            shooter.Input.Slot0 = true;
            WeaponSystem weapons = new WeaponSystem();

            Tick(context, 40, weapons);

            Assert.AreEqual(1, context.Projectiles.Count);
            Assert.AreEqual(4, shooter.Weapons[0].AmmoLeft);
        }

        [Test]
        public void EmptyAmmoPreventsFiringAndNeverGoesNegative()
        {
            MatchContext context = Setup(out CarState shooter, Weapon(WeaponKind.Projectile, 5f, 2, 0.1f, 30f, 30f));
            shooter.Input.Slot0 = true;
            WeaponSystem weapons = new WeaponSystem();

            Tick(context, 200, weapons);

            Assert.AreEqual(2, context.Projectiles.Count);
            Assert.AreEqual(0, shooter.Weapons[0].AmmoLeft);
        }

        [Test]
        public void FrozenDeadOrDoomedShootersCannotFire()
        {
            foreach (CarPhase phase in new[] { CarPhase.Frozen, CarPhase.Doomed })
            {
                MatchContext context = Setup(out CarState shooter, Weapon(WeaponKind.Projectile, 5f, 5, 0.1f, 30f, 30f));
                shooter.Phase = phase;
                shooter.Input.Slot0 = true;
                Tick(context, 20, new WeaponSystem());
                Assert.AreEqual(0, context.Projectiles.Count, phase.ToString());
                Assert.AreEqual(5, shooter.Weapons[0].AmmoLeft);
            }

            MatchContext deadContext = Setup(out CarState dead, Weapon(WeaponKind.Projectile, 5f, 5, 0.1f, 30f, 30f));
            dead.IsAlive = false;
            dead.Input.Slot0 = true;
            Tick(deadContext, 20, new WeaponSystem());
            Assert.AreEqual(0, deadContext.Projectiles.Count);
        }

        [Test]
        public void UntargetedShotsGoStraightAhead()
        {
            MatchContext context = Setup(out CarState shooter, Weapon(WeaponKind.Projectile, 5f, 5, 0.1f, 30f, 30f));
            Enemy(context, new Vector2(10f, 10f));
            shooter.Input.Slot0 = true;

            Tick(context, 1, new WeaponSystem());

            Vector2 forward = AngleUtil.Forward(shooter.Heading);
            Assert.AreEqual(0f, Vector2.Angle(forward, context.Projectiles[0].Direction), 0.01f);
        }

        [Test]
        public void TargetedShotsHeadTowardAValidTargetWithinTheAimAngle()
        {
            MatchContext context = Setup(out CarState shooter, Weapon(WeaponKind.Projectile, 5f, 5, 0.1f, 30f, 30f));
            CarState enemy = Enemy(context, new Vector2(10f, 10f));
            Aim(shooter, enemy);
            shooter.Input.Slot0 = true;
            Settle(context);

            Tick(context, 1, new WeaponSystem());

            Vector2 forward = AngleUtil.Forward(shooter.Heading);
            float angle = Vector2.Angle(forward, context.Projectiles[0].Direction);
            Assert.Greater(angle, 40f);
            Assert.Less(MissDistance(context.Projectiles[0], enemy.Position), 0.15f, "the shot leaves the turret muzzle and passes through the target");
        }

        private static Vector2 MuzzleOf(CarState car)
        {
            return car.Position + AngleUtil.Forward(car.Heading) * (car.Radius + car.HalfSegment + 0.4f);
        }

        private static ProjectileState FiredShot(float bearingFromNose, out Vector2 targetPosition, out float angle)
        {
            MatchContext context = Setup(out CarState shooter, Weapon(WeaponKind.Projectile, 5f, 5, 0.1f, 30f, 30f));
            Vector2 nose = MuzzleOf(shooter);
            CarState enemy = Enemy(context, nose + AngleUtil.Forward(shooter.Heading + bearingFromNose) * 20f);
            targetPosition = enemy.Position;
            Aim(shooter, enemy);
            shooter.Input.Slot0 = true;
            Settle(context);

            Tick(context, 1, new WeaponSystem());

            ProjectileState shot = context.Projectiles[0];
            angle = Vector2.Angle(AngleUtil.Forward(shooter.Heading), shot.Direction);
            return shot;
        }

        [Test]
        public void TheFiftyFiveDegreeAimLimitIsMeasuredFromTheNose()
        {
            foreach (float bearing in new[] { 30f, 54f })
            {
                ProjectileState inside = FiredShot(bearing, out Vector2 target, out float insideAngle);
                Assert.Greater(insideAngle, bearing - 8f, "just inside the limit: the shot is redirected, bearing " + bearing);
                Assert.Less(MissDistance(inside, target), 0.15f, "and it passes through the target, bearing " + bearing);
            }

            FiredShot(56f, out Vector2 outsideTarget, out float outsideAngle);
            Assert.AreEqual(0f, outsideAngle, 0.01f, "just outside the limit: straight ahead");
            FiredShot(90f, out Vector2 farTarget, out float farAngle);
            Assert.AreEqual(0f, farAngle, 0.01f);
        }

        [Test]
        public void InvalidTargetsNeverRedirectTheShot()
        {
            Vector2 enemyPosition = new Vector2(10f, 10f);

            foreach (string kind in new[] { "dead", "frozen", "doomed", "friendly", "missing", "self", "behind" })
            {
                MatchContext context = Setup(out CarState shooter, Weapon(WeaponKind.Projectile, 5f, 5, 0.1f, 30f, 30f));
                CarState target = Enemy(context, enemyPosition);
                int targetId = target.Id;

                switch (kind)
                {
                    case "dead": target.IsAlive = false; break;
                    case "frozen": target.Phase = CarPhase.Frozen; break;
                    case "doomed": target.Phase = CarPhase.Doomed; break;
                    case "friendly": target = TestData.Car(context, CarTeam.Player, enemyPosition, 100f); targetId = target.Id; break;
                    case "missing": context.Cars.Remove(target); break;
                    case "self": targetId = shooter.Id; break;
                    case "behind": target.Position = new Vector2(0f, -15f); break;
                }

                shooter.Input.HasAim = true;
                shooter.Input.AimTargetId = targetId;
                shooter.Input.Slot0 = true;
                Settle(context);
                Tick(context, 1, new WeaponSystem());

                Vector2 forward = AngleUtil.Forward(shooter.Heading);
                Assert.AreEqual(0f, Vector2.Angle(forward, context.Projectiles[0].Direction), 0.01f, kind);
            }
        }

        [Test]
        public void ProjectileSpawnsAtTheNoseAndTravelsAtTheConfiguredSpeed()
        {
            MatchContext context = Setup(out CarState shooter, Weapon(WeaponKind.Projectile, 5f, 5, 0.1f, 30f, 30f));
            shooter.Input.Slot0 = true;
            Tick(context, 1, new WeaponSystem());
            ProjectileState shot = context.Projectiles[0];
            Vector2 forward = AngleUtil.Forward(shooter.Heading);
            Vector2 expectedOrigin = shooter.Position + forward * (shooter.Radius + shooter.HalfSegment + 0.4f);

            Assert.AreEqual(0f, (shot.Position - expectedOrigin).magnitude, 0.001f);
            Assert.AreEqual(1f, shot.Direction.magnitude, 0.001f);
            Assert.AreEqual(30f, shot.Speed);

            Tick(context, 1, null, new ProjectileSystem());
            Assert.AreEqual(30f * Step, (shot.Position - shot.PreviousPosition).magnitude, 0.0001f);
        }

        [Test]
        public void ProjectileDamagesAnEnemyOnceAndIsRemoved()
        {
            MatchContext context = Setup(out CarState shooter, Weapon(WeaponKind.Projectile, 10f, 5, 0.1f, 30f, 30f));
            CarState enemy = Enemy(context, new Vector2(0f, 6f));
            shooter.Input.Slot0 = true;
            WeaponSystem weapons = new WeaponSystem();
            ProjectileSystem projectiles = new ProjectileSystem();
            CleanupSystem cleanup = new CleanupSystem();
            Tick(context, 1, weapons);
            shooter.Input.Slot0 = false;

            Tick(context, 60, null, projectiles, cleanup);

            float expected = 10f * shooter.DamageScale * enemy.Tuning.DamageTakenScale;
            Assert.AreEqual(100f - expected, enemy.Health, 0.01f);
            Assert.AreEqual(shooter.Id, enemy.LastAttackerId);
            Assert.AreEqual(0, context.Projectiles.Count);
        }

        [Test]
        public void ProjectilesPassFriendlyAndFrozenCars()
        {
            MatchContext context = Setup(out CarState shooter, Weapon(WeaponKind.Projectile, 10f, 5, 0.1f, 30f, 30f));
            CarState friend = TestData.Car(context, CarTeam.Player, new Vector2(0f, 5f), 100f);
            CarState frozen = Enemy(context, new Vector2(0f, 9f));
            frozen.Phase = CarPhase.Frozen;
            shooter.Input.Slot0 = true;
            Tick(context, 1, new WeaponSystem());
            shooter.Input.Slot0 = false;

            Tick(context, 80, null, new ProjectileSystem());

            Assert.AreEqual(100f, friend.Health, 0.001f);
            Assert.AreEqual(100f, frozen.Health, 0.001f);
        }

        [Test]
        public void FreezeShotFreezesWithoutDamage()
        {
            MatchContext context = Setup(out CarState shooter, Weapon(WeaponKind.Freeze, 0f, 5, 0.5f, 30f, 30f));
            CarState enemy = Enemy(context, new Vector2(0f, 6f));
            shooter.Input.Slot0 = true;
            Tick(context, 1, new WeaponSystem());
            shooter.Input.Slot0 = false;

            Tick(context, 60, null, new ProjectileSystem(), new CleanupSystem());

            Assert.AreEqual(CarPhase.Frozen, enemy.Phase);
            Assert.AreEqual(100f, enemy.Health, 0.001f);
            Assert.AreEqual(0, context.Projectiles.Count);
        }

        [Test]
        public void ProjectilesExpireAtTheirRangeAndAreRemoved()
        {
            MatchContext context = Setup(out CarState shooter, Weapon(WeaponKind.Projectile, 5f, 5, 1f, 30f, 6f));
            shooter.Input.Slot0 = true;
            Tick(context, 1, new WeaponSystem());
            shooter.Input.Slot0 = false;
            int removed = 0;
            context.Events.ProjectileRemoved += p => removed++;

            Tick(context, 40, null, new ProjectileSystem(), new CleanupSystem());

            Assert.AreEqual(0, context.Projectiles.Count);
            Assert.AreEqual(1, removed);
        }

        [Test]
        public void RepeatedFireKeepsProjectilesIndependent()
        {
            MatchContext context = Setup(out CarState shooter, Weapon(WeaponKind.Projectile, 5f, 50, 0.15f, 30f, 6f));
            shooter.Input.Slot0 = true;
            WeaponSystem weapons = new WeaponSystem();
            ProjectileSystem projectiles = new ProjectileSystem();
            CleanupSystem cleanup = new CleanupSystem();
            int peak = 0;

            for (int i = 0; i < 100; i++)
            {
                Tick(context, 1, weapons, projectiles, cleanup);
                peak = Mathf.Max(peak, context.Projectiles.Count);
            }

            Assert.GreaterOrEqual(peak, 2);
            shooter.Input.Slot0 = false;
            Tick(context, 60, null, projectiles, cleanup);
            Assert.AreEqual(0, context.Projectiles.Count);
            Assert.Less(shooter.Weapons[0].AmmoLeft, 50);
        }

        [Test]
        public void BotsWithoutALockStillFireStraightAhead()
        {
            MatchContext context = Setup(out CarState player, Weapon(WeaponKind.Projectile, 5f, 5, 0.1f, 30f, 30f));
            CarState bot = Enemy(context, new Vector2(20f, 0f));
            bot.Heading = AngleUtil.HeadingOf(Vector2.left);
            bot.Weapons.Add(new EquippedWeapon(Weapon(WeaponKind.Projectile, 5f, 5, 0.1f, 30f, 30f)));
            bot.Input.Slot0 = true;

            Tick(context, 1, new WeaponSystem());

            ProjectileState shot = context.Projectiles[0];
            Assert.AreEqual(bot.Id, shot.OwnerId);
            Assert.AreEqual(0f, Vector2.Angle(AngleUtil.Forward(bot.Heading), shot.Direction), 0.01f);
        }

        [Test]
        public void NoShotCanSkipThroughTheSmallestVehicleInOneStep()
        {
            WeaponCatalog weapons = AssetDatabase.LoadAssetAtPath<WeaponCatalog>("Assets/_Project/Data/WeaponCatalog.asset");
            VehicleCatalog vehicles = AssetDatabase.LoadAssetAtPath<VehicleCatalog>("Assets/_Project/Data/VehicleCatalog.asset");
            float smallestRadius = float.MaxValue;
            float fastestShot = 0f;

            foreach (VehicleData vehicle in vehicles.Vehicles)
            {
                smallestRadius = Mathf.Min(smallestRadius, vehicle.Tuning.Radius);
            }

            foreach (WeaponData weapon in weapons.Weapons)
            {
                fastestShot = Mathf.Max(fastestShot, weapon.ProjectileSpeed);
            }

            float step = fastestShot * Step;
            Assert.Less(step, smallestRadius, "a shot moving " + step + " per tick could skip a car of radius " + smallestRadius);
        }
    }
}
