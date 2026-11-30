using MautKaKuva.Controls;
using MautKaKuva.Data;
using MautKaKuva.Persistence;
using MautKaKuva.Simulation;
using MautKaKuva.UI;
using MautKaKuva.Utils;
using NUnit.Framework;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class LockAndHudTests
    {
        private const float Tolerance = 0.01f;

        private static MatchContext Setup(out CarState player, out CarState near, out CarState far)
        {
            MatchContext context = TestData.Context();
            player = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            context.PlayerCarId = player.Id;
            near = TestData.Car(context, CarTeam.Enemy, new Vector2(0f, 8f), 100f);
            far = TestData.Car(context, CarTeam.Enemy, new Vector2(10f, 20f), 100f);
            return context;
        }

        [Test]
        public void LockCyclesNearestThenNextThenOff()
        {
            MatchContext context = Setup(out CarState player, out CarState near, out CarState far);
            TargetLock targetLock = new TargetLock();

            targetLock.Cycle(player, context);
            Assert.AreEqual(near.Id, targetLock.TargetId);
            targetLock.Cycle(player, context);
            Assert.AreEqual(far.Id, targetLock.TargetId);
            targetLock.Cycle(player, context);
            Assert.IsFalse(targetLock.Active);
        }

        [Test]
        public void LockClearsWhenTargetDies()
        {
            MatchContext context = Setup(out CarState player, out CarState near, out CarState far);
            TargetLock targetLock = new TargetLock();
            targetLock.Cycle(player, context);
            near.IsAlive = false;

            targetLock.Validate(player, context);

            Assert.IsFalse(targetLock.Active);
        }

        [Test]
        public void LockClearsWhenTargetTooFar()
        {
            MatchContext context = Setup(out CarState player, out CarState near, out CarState far);
            TargetLock targetLock = new TargetLock();
            targetLock.Cycle(player, context);
            near.Position = new Vector2(0f, TargetLock.DropRange + 5f);

            targetLock.Validate(player, context);

            Assert.IsFalse(targetLock.Active);
        }

        [Test]
        public void LockNudgeSteersTowardTargetOnRight()
        {
            Assert.Greater(AimAssist.LockNudge(0f, 20f), 0.2f);
            Assert.Less(AimAssist.LockNudge(0f, -20f), -0.2f);
        }

        [Test]
        public void LockNudgeYieldsToHardPlayerSteering()
        {
            Assert.AreEqual(0.9f, AimAssist.LockNudge(0.9f, -30f), Tolerance);
        }

        [Test]
        public void MinimapPlacesNorthAtTopWhenYawIsZero()
        {
            Vector2 map = MinimapProjector.ToMap(new Vector2(0f, 15f), 0f, 30f, 100f);

            Assert.AreEqual(0f, map.x, Tolerance);
            Assert.AreEqual(50f, map.y, Tolerance);
        }

        [Test]
        public void MinimapRotatesWithCameraYaw()
        {
            Vector2 map = MinimapProjector.ToMap(new Vector2(15f, 0f), 90f, 30f, 100f);

            Assert.AreEqual(0f, map.x, Tolerance);
            Assert.AreEqual(50f, map.y, Tolerance);
        }

        [Test]
        public void MinimapClampsInsideCircle()
        {
            Vector2 map = MinimapProjector.ToMap(new Vector2(100f, 0f), 0f, 30f, 100f);

            Assert.LessOrEqual(map.magnitude, 100.01f);
        }

        [Test]
        public void StarsNeedWinAndPerfectLivesAndPace()
        {
            Assert.AreEqual(0, new ResultStats(false, 1, 30f, 0, 3).Stars);
            Assert.AreEqual(1, new ResultStats(true, 2, 300f, 1, 3).Stars);
            Assert.AreEqual(2, new ResultStats(true, 2, 300f, 3, 3).Stars);
            Assert.AreEqual(3, new ResultStats(true, 2, 90f, 3, 3).Stars);
        }

        [Test]
        public void TimeFormatsAsMinutesAndSeconds()
        {
            Assert.AreEqual("1:05", ResultPanelView.FormatTime(65.4f));
            Assert.AreEqual("0:00", ResultPanelView.FormatTime(-3f));
        }

        [Test]
        public void CarLookClampsIndices()
        {
            CarLook look = new CarLook(99, -4);

            Assert.AreEqual(CarPalette.Colors.Length - 1, look.ColorIndex);
            Assert.AreEqual(0, look.StickerIndex);
            Assert.AreEqual(2, look.WithSticker(2).StickerIndex);
        }

        [Test]
        public void AutoLockPicksTheEnemyInFrontAndIgnoresOnesBehind()
        {
            MatchContext context = TestData.Context();
            CarState player = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            context.PlayerCarId = player.Id;
            player.Heading = AngleUtil.HeadingOf(Vector2.up);
            CarState behind = TestData.Car(context, CarTeam.Enemy, new Vector2(0f, -5f), 100f);
            CarState front = TestData.Car(context, CarTeam.Enemy, new Vector2(2f, 20f), 100f);
            TargetLock targetLock = new TargetLock();

            targetLock.AutoAcquire(player, context);

            Assert.AreEqual(front.Id, targetLock.TargetId);
            Assert.AreNotEqual(behind.Id, targetLock.TargetId);
        }

        [Test]
        public void AutoLockKeepsTheCurrentTargetWhileItIsValid()
        {
            MatchContext context = Setup(out CarState player, out CarState near, out CarState far);
            player.Heading = AngleUtil.HeadingOf(Vector2.up);
            TargetLock targetLock = new TargetLock();
            targetLock.Cycle(player, context);
            targetLock.Cycle(player, context);

            targetLock.AutoAcquire(player, context);

            Assert.AreEqual(far.Id, targetLock.TargetId);
        }

        [Test]
        public void FiringWithALockSendsTheProjectileAtTheTarget()
        {
            MatchContext context = TestData.Context();
            CarState player = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            context.PlayerCarId = player.Id;
            player.Heading = AngleUtil.HeadingOf(Vector2.up);
            CarState enemy = TestData.Car(context, CarTeam.Enemy, new Vector2(12f, 20f), 100f);
            WeaponData data = ScriptableObject.CreateInstance<WeaponData>();
            UnityEditor.SerializedObject so = new UnityEditor.SerializedObject(data);
            so.FindProperty("kind").enumValueIndex = (int)WeaponKind.Projectile;
            so.FindProperty("ammo").intValue = 10;
            so.FindProperty("range").floatValue = 40f;
            so.FindProperty("projectileSpeed").floatValue = 30f;
            so.ApplyModifiedPropertiesWithoutUndo();
            player.Weapons.Add(new EquippedWeapon(data));
            player.Input.Slot0 = true;
            player.Input.HasAim = true;
            player.Input.AimTargetId = enemy.Id;

            TurretSystem turret = new TurretSystem();

            for (int i = 0; i < 60; i++)
            {
                turret.Tick(context, 0.02f);
            }

            new WeaponSystem().Tick(context, 0.02f);

            Assert.AreEqual(1, context.Projectiles.Count);
            Vector2 direction = context.Projectiles[0].Direction;
            Assert.Greater(direction.x, 0.3f);
        }

        [Test]
        public void LockDoesNotFlipBetweenNearlyEqualEnemies()
        {
            MatchContext context = TestData.Context();
            CarState player = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            context.PlayerCarId = player.Id;
            player.Heading = AngleUtil.HeadingOf(Vector2.up);
            CarState first = TestData.Car(context, CarTeam.Enemy, new Vector2(0f, 15f), 100f);
            CarState second = TestData.Car(context, CarTeam.Enemy, new Vector2(1f, 14.5f), 100f);
            TargetLock targetLock = new TargetLock();
            targetLock.AutoAcquire(player, context);
            int chosen = targetLock.TargetId;

            for (int i = 0; i < 200; i++)
            {
                targetLock.Refine(player, context, 0.02f);
            }

            Assert.AreEqual(chosen, targetLock.TargetId);
        }

        [Test]
        public void LockSwitchesWhenAnotherEnemyIsClearlyBetter()
        {
            MatchContext context = TestData.Context();
            CarState player = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            context.PlayerCarId = player.Id;
            player.Heading = AngleUtil.HeadingOf(Vector2.up);
            CarState far = TestData.Car(context, CarTeam.Enemy, new Vector2(0f, 35f), 100f);
            TargetLock targetLock = new TargetLock();
            targetLock.AutoAcquire(player, context);
            CarState close = TestData.Car(context, CarTeam.Enemy, new Vector2(0f, 8f), 100f);

            for (int i = 0; i < 100; i++)
            {
                targetLock.Refine(player, context, 0.02f);
            }

            Assert.AreEqual(close.Id, targetLock.TargetId);
            Assert.AreNotEqual(far.Id, targetLock.TargetId);
        }
    }
}
