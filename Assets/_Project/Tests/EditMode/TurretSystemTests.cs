using MautKaKuva.Data;
using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class TurretSystemTests
    {
        private const float Step = 0.02f;

        private static WeaponData Gun()
        {
            WeaponData weapon = ScriptableObject.CreateInstance<WeaponData>();
            SerializedObject so = new SerializedObject(weapon);
            so.FindProperty("kind").enumValueIndex = (int)WeaponKind.Projectile;
            so.FindProperty("damagePercent").floatValue = 5f;
            so.FindProperty("ammo").intValue = 100;
            so.FindProperty("fireInterval").floatValue = 0.1f;
            so.FindProperty("projectileSpeed").floatValue = 30f;
            so.FindProperty("range").floatValue = 40f;
            so.ApplyModifiedPropertiesWithoutUndo();
            return weapon;
        }

        private static MatchContext Setup(out CarState shooter, out CarState target, Vector2 targetPosition, CarTeam shooterTeam = CarTeam.Player)
        {
            MatchContext context = TestData.Context();
            CarTeam other = shooterTeam == CarTeam.Player ? CarTeam.Enemy : CarTeam.Player;
            shooter = TestData.Car(context, shooterTeam, Vector2.zero, 100f);
            shooter.Heading = AngleUtil.HeadingOf(Vector2.up);
            shooter.Weapons.Add(new EquippedWeapon(Gun()));
            target = TestData.Car(context, other, targetPosition, 100f);
            return context;
        }

        private static void Aim(CarState shooter, CarState target)
        {
            shooter.Input.HasAim = true;
            shooter.Input.AimTargetId = target.Id;
        }

        private static void Run(MatchContext context, int steps, TurretSystem turret = null)
        {
            turret = turret ?? new TurretSystem();

            for (int i = 0; i < steps; i++)
            {
                turret.Tick(context, Step);
            }
        }

        private static float Miss(Vector2 origin, Vector2 direction, Vector2 point)
        {
            Vector2 toPoint = point - origin;
            float along = Mathf.Max(0f, Vector2.Dot(toPoint, direction));
            return (toPoint - direction * along).magnitude;
        }

        [Test]
        public void TurretStartsPointingStraightAhead()
        {
            Setup(out CarState shooter, out CarState target, new Vector2(0f, 20f));

            Assert.AreEqual(0f, shooter.TurretYaw);
            Assert.AreEqual(0f, shooter.PreviousTurretYaw);
        }

        [Test]
        public void TurretTracksAValidLockedTargetAndAimsFromTheMuzzle()
        {
            MatchContext context = Setup(out CarState shooter, out CarState target, new Vector2(12f, 18f));
            Aim(shooter, target);

            Run(context, 60);

            Assert.Greater(shooter.TurretYaw, 20f);
            Assert.Less(Miss(TurretGeometry.Muzzle(shooter), TurretGeometry.Direction(shooter), target.Position), 0.15f);
        }

        [Test]
        public void TurretTakesTheShortestWayRound()
        {
            float wrapped = TurretMath.StepYaw(170f, -170f, 1000f, 0f, 0.05f);

            Assert.AreEqual(0f, Mathf.DeltaAngle(wrapped, -170f), 0.001f);
            Assert.Greater(wrapped, 170f, "it passes through 180, not back through 0");
        }

        [Test]
        public void TurretRotationNeverExceedsTheConfiguredSpeed()
        {
            MatchContext context = Setup(out CarState shooter, out CarState target, new Vector2(20f, 12f));
            Aim(shooter, target);
            TurretSystem turret = new TurretSystem();
            float limit = shooter.Tuning.TurretRotationSpeed * Step + 0.0001f;

            for (int i = 0; i < 80; i++)
            {
                float before = shooter.TurretYaw;
                turret.Tick(context, Step);
                Assert.LessOrEqual(Mathf.Abs(shooter.TurretYaw - before), limit);
                Assert.AreEqual(before, shooter.PreviousTurretYaw);
            }
        }

        [Test]
        public void TurretFollowsAMovingTarget()
        {
            MatchContext context = Setup(out CarState shooter, out CarState target, new Vector2(-15f, 20f));
            Aim(shooter, target);
            TurretSystem turret = new TurretSystem();

            for (int i = 0; i < 200; i++)
            {
                target.Position = new Vector2(-15f + i * 0.15f, 20f);
                target.Velocity = new Vector2(7.5f, 0f);
                turret.Tick(context, Step);
            }

            Assert.Less(Miss(TurretGeometry.Muzzle(shooter), TurretGeometry.Direction(shooter), target.Position + target.Velocity * 0.4f), 1.5f);
        }

        [Test]
        public void TurretStaysOnTargetWhileTheVehicleDrivesAndTurns()
        {
            MatchContext context = Setup(out CarState shooter, out CarState target, new Vector2(-6f, 30f));
            Aim(shooter, target);
            TurretSystem turret = new TurretSystem();

            for (int i = 0; i < 100; i++)
            {
                shooter.Heading = i * 0.3f;
                shooter.Position = new Vector2(0f, i * 0.05f);
                turret.Tick(context, Step);
            }

            Run(context, 60, turret);

            Assert.Less(Miss(TurretGeometry.Muzzle(shooter), TurretGeometry.Direction(shooter), target.Position), 0.2f);
        }

        [Test]
        public void TurretNeverTurnsTheVehicleBody()
        {
            MatchContext context = Setup(out CarState shooter, out CarState target, new Vector2(15f, 15f));
            shooter.Heading = 33f;
            Aim(shooter, target);

            Run(context, 100);

            Assert.AreEqual(33f, shooter.Heading);
        }

        [Test]
        public void InvalidTargetsReturnTheTurretToIdle()
        {
            foreach (string kind in new[] { "dead", "frozen", "doomed", "friendly", "missing", "self" })
            {
                MatchContext context = Setup(out CarState shooter, out CarState target, new Vector2(12f, 18f));
                CarState chosen = target;
                Aim(shooter, target);
                Run(context, 40);
                Assert.Greater(shooter.TurretYaw, 10f, kind + " warm-up");

                switch (kind)
                {
                    case "dead": target.IsAlive = false; break;
                    case "frozen": target.Phase = CarPhase.Frozen; break;
                    case "doomed": target.Phase = CarPhase.Doomed; break;
                    case "friendly": chosen = TestData.Car(context, CarTeam.Player, new Vector2(12f, 18f), 100f); break;
                    case "missing": context.Cars.Remove(target); break;
                    case "self": chosen = shooter; break;
                }

                shooter.Input.AimTargetId = chosen.Id;
                Run(context, 80);

                Assert.AreEqual(0f, shooter.TurretYaw, 0.2f, kind);
            }
        }

        [Test]
        public void TurretReturnsToIdleWhenAimIntentStops()
        {
            MatchContext context = Setup(out CarState shooter, out CarState target, new Vector2(12f, 18f));
            Aim(shooter, target);
            Run(context, 40);

            shooter.Input.HasAim = false;
            Run(context, 80);

            Assert.AreEqual(0f, shooter.TurretYaw, 0.2f);
        }

        [Test]
        public void TargetsBeyondTheAimLimitKeepTheTurretStraight()
        {
            MatchContext context = Setup(out CarState shooter, out CarState target, new Vector2(20f, 0f));
            Aim(shooter, target);

            Run(context, 80);

            Assert.AreEqual(0f, shooter.TurretYaw, 0.01f);
        }

        [Test]
        public void AiCarsAimThroughTheSameIntentAndBotsWithoutIntentFireStraight()
        {
            MatchContext context = Setup(out CarState bot, out CarState player, new Vector2(12f, 18f), CarTeam.Enemy);
            Aim(bot, player);
            Run(context, 60);
            Assert.Greater(bot.TurretYaw, 20f);

            MatchContext plainContext = Setup(out CarState plainBot, out CarState plainPlayer, new Vector2(12f, 18f), CarTeam.Enemy);
            plainBot.Input.Slot0 = true;
            TurretSystem turret = new TurretSystem();
            WeaponSystem weapons = new WeaponSystem();
            turret.Tick(plainContext, Step);
            weapons.Tick(plainContext, Step);

            Assert.AreEqual(0f, plainBot.TurretYaw);
            Assert.AreEqual(0f, Vector2.Angle(AngleUtil.Forward(plainBot.Heading), plainContext.Projectiles[0].Direction), 0.001f);
        }

        [Test]
        public void ProjectileOriginAndDirectionUseTheSameTurretOrientation()
        {
            MatchContext context = Setup(out CarState shooter, out CarState target, new Vector2(14f, 16f));
            Aim(shooter, target);
            shooter.Input.Slot0 = true;
            Run(context, 60);
            float yawAtFire = shooter.TurretYaw;

            new WeaponSystem().Tick(context, Step);

            ProjectileState shot = context.Projectiles[0];
            Vector2 mount = TurretGeometry.MountPoint(shooter);
            Assert.AreEqual(TurretGeometry.MuzzleReach(shooter), (shot.Position - mount).magnitude, 0.001f);
            Assert.AreEqual(0f, Vector2.Angle(shot.Direction, (shot.Position - mount).normalized), 0.01f, "muzzle sits on the barrel line");
            Assert.AreEqual(0f, Vector2.Angle(shot.Direction, AngleUtil.Forward(shooter.Heading + yawAtFire)), 0.01f);
            Assert.Greater(Vector2.Distance(shot.Position, TurretGeometry.Muzzle(shooter, 0f)), 1f, "origin moved with the turret");
        }

        [Test]
        public void LeadFractionStillAimsAheadOfAMovingTarget()
        {
            MatchContext context = Setup(out CarState shooter, out CarState target, new Vector2(0f, 24f));
            target.Velocity = new Vector2(6f, 0f);
            Aim(shooter, target);
            shooter.Input.Slot0 = true;
            Run(context, 60);

            new WeaponSystem().Tick(context, Step);

            ProjectileState shot = context.Projectiles[0];
            float flight = (target.Position - shot.Position).magnitude / 30f;
            Vector2 expectedPoint = target.Position + target.Velocity * flight * 0.8f;
            Assert.Less(Miss(shot.Position, shot.Direction, expectedPoint), 0.6f);
            Assert.Greater(shot.Direction.x, 0.05f, "aimed ahead of the target's motion");
        }

        [Test]
        public void SameInputsGiveIdenticalTurretStates()
        {
            float[] first = Record();
            float[] second = Record();

            CollectionAssert.AreEqual(first, second);
        }

        private static float[] Record()
        {
            MatchContext context = Setup(out CarState shooter, out CarState target, new Vector2(-12f, 20f));
            Aim(shooter, target);
            TurretSystem turret = new TurretSystem();
            float[] values = new float[150];

            for (int i = 0; i < values.Length; i++)
            {
                target.Position = new Vector2(-12f + i * 0.2f, 20f + Mathf.Sin(i * 0.1f) * 3f);
                target.Velocity = new Vector2(10f, 0f);
                shooter.Heading = Mathf.Sin(i * 0.05f) * 20f;
                turret.Tick(context, Step);
                values[i] = shooter.TurretYaw;
            }

            return values;
        }

        [Test]
        public void RespawnResetsTheTurret()
        {
            MatchContext context = TestData.Context();
            CarState player = TestData.Car(context, CarTeam.Player, new Vector2(5f, 5f), 100f);
            context.PlayerCarId = player.Id;
            context.PlayerSpawn = Vector2.zero;
            player.TurretYaw = 40f;
            player.PreviousTurretYaw = 38f;
            player.Health = 0f;

            new PlayerLifeSystem().Tick(context, Step);

            Assert.AreEqual(0f, player.TurretYaw);
            Assert.AreEqual(0f, player.PreviousTurretYaw);
        }

        [Test]
        public void TheTurretSystemRunsBeforeTheWeaponSystemInEveryMatchBuilder()
        {
            string[] files =
            {
                "Assets/_Project/Scripts/Runtime/Flow/MatchBuilder.cs",
                "Assets/_Project/Scripts/Runtime/Flow/TeamBattleMatchBuilder.cs",
                "Assets/_Project/Scripts/Runtime/Flow/Lab/LabSimulationFactory.cs"
            };

            foreach (string file in files)
            {
                string text = System.IO.File.ReadAllText(file);
                int turret = text.IndexOf("new TurretSystem()", System.StringComparison.Ordinal);
                int weapon = text.IndexOf("new WeaponSystem()", System.StringComparison.Ordinal);
                Assert.Greater(turret, 0, file);
                Assert.Less(turret, weapon, file);
            }
        }

        private static void SetAngleLimit(CarState car, float degrees)
        {
            SerializedObject so = new SerializedObject(car.Tuning);
            so.FindProperty("turretMaxAngle").floatValue = degrees;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        [Test]
        public void SimulationAndTargetLockShareTheSameRangeAndAngleConstants()
        {
            Assert.AreEqual(AimRules.AcquireRange, MautKaKuva.Controls.TargetLock.Range);
            Assert.AreEqual(AimRules.DropRange, MautKaKuva.Controls.TargetLock.DropRange);
            Assert.AreEqual(AimRules.MaxAimAngle, MautKaKuva.Controls.TargetLock.MaxAimAngle);
            Assert.AreEqual(40f, AimRules.AcquireRange);
            Assert.AreEqual(55f, AimRules.DropRange);
            Assert.AreEqual(55f, AimRules.MaxAimAngle);
        }

        [Test]
        public void TargetInsideTheDropRangeIsTracked()
        {
            MatchContext context = Setup(out CarState shooter, out CarState target, new Vector2(20f, 46f));
            Aim(shooter, target);

            Run(context, 80);

            Assert.Greater(shooter.TurretYaw, 10f);
        }

        [Test]
        public void TargetExactlyAtTheDropBoundaryIsStillTracked()
        {
            MatchContext context = Setup(out CarState shooter, out CarState target, new Vector2(33f, 44f));
            Assert.AreEqual(AimRules.DropRange * AimRules.DropRange, target.Position.sqrMagnitude);
            Aim(shooter, target);

            Run(context, 80);

            Assert.Greater(shooter.TurretYaw, 20f);
        }

        [Test]
        public void TargetOutsideTheDropRangeIsNotTracked()
        {
            MatchContext context = Setup(out CarState shooter, out CarState target, new Vector2(33.1f, 44.1f));
            Aim(shooter, target);

            Run(context, 80);

            Assert.AreEqual(0f, shooter.TurretYaw, 0.001f);
        }

        [Test]
        public void TargetThatMovesOutsideTheDropRangeReleasesTheTurret()
        {
            MatchContext context = Setup(out CarState shooter, out CarState target, new Vector2(15f, 25f));
            Aim(shooter, target);
            Run(context, 60);
            Assert.Greater(shooter.TurretYaw, 15f);

            target.Position = new Vector2(33f, 50f);
            Run(context, 100);

            Assert.AreEqual(0f, shooter.TurretYaw, 0.2f);
        }

        [Test]
        public void SimulationHonoursEachVehiclesOwnTurretAngleLimit()
        {
            MatchContext narrowContext = Setup(out CarState narrow, out CarState narrowTarget, Vector2.zero);
            SetAngleLimit(narrow, 40f);
            narrowTarget.Position = AngleUtil.Forward(narrow.Heading + 50f) * 20f;
            Aim(narrow, narrowTarget);
            Run(narrowContext, 80);
            Assert.AreEqual(0f, narrow.TurretYaw, 0.001f, "a 50 degree target is outside a 40 degree turret");
            narrowTarget.Position = AngleUtil.Forward(narrow.Heading + 30f) * 20f;
            Run(narrowContext, 80);
            Assert.Greater(narrow.TurretYaw, 20f);
            Assert.LessOrEqual(narrow.TurretYaw, 40f);

            MatchContext wideContext = Setup(out CarState wide, out CarState wideTarget, Vector2.zero);
            SetAngleLimit(wide, 65f);
            wideTarget.Position = AngleUtil.Forward(wide.Heading + 60f) * 20f;
            Aim(wide, wideTarget);
            Run(wideContext, 80);
            Assert.Greater(wide.TurretYaw, 50f, "a 60 degree target is inside a 65 degree turret");
            Assert.LessOrEqual(wide.TurretYaw, 65f);
            wideTarget.Position = AngleUtil.Forward(wide.Heading + 75f) * 20f;
            Run(wideContext, 80);
            Assert.AreEqual(0f, wide.TurretYaw, 0.001f);
        }
    }
}
