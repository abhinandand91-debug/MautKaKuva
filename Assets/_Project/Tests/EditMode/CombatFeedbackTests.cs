using System.Collections.Generic;
using MautKaKuva.Data;
using MautKaKuva.Presentation;
using MautKaKuva.Simulation;
using NUnit.Framework;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class CombatFeedbackTests
    {
        private sealed class RecordingSink : ICombatFeedbackSink
        {
            public readonly List<string> Calls = new List<string>();
            public readonly List<HitFeedback> Impacts = new List<HitFeedback>();
            public readonly List<bool> ImpactByPlayer = new List<bool>();
            public readonly List<bool> ImpactOnPlayer = new List<bool>();
            public Vector2 LastMuzzle;
            public Vector2 LastDirection;
            public bool LastShotByPlayer;
            public bool LastKillByPlayer;

            public void ShotFired(CarState shooter, Vector2 muzzle, Vector2 direction, bool freezeShot, bool byPlayer)
            {
                Calls.Add(freezeShot ? "fire-freeze" : "fire");
                LastMuzzle = muzzle;
                LastDirection = direction;
                LastShotByPlayer = byPlayer;
            }

            public void ShotImpact(Vector2 position, HitFeedback kind, CarState victim, bool byPlayer, bool onPlayer)
            {
                Calls.Add("impact-" + kind);
                Impacts.Add(kind);
                ImpactByPlayer.Add(byPlayer);
                ImpactOnPlayer.Add(onPlayer);
            }

            public void CarFroze(CarState car, bool isPlayer)
            {
                Calls.Add("froze");
            }

            public void CarThawed(CarState car, bool isPlayer)
            {
                Calls.Add("thawed");
            }

            public void CarExploded(CarState car, bool killedByPlayer)
            {
                Calls.Add("exploded");
                LastKillByPlayer = killedByPlayer;
            }

            public void CarsBumped(Vector2 position, float impulse, bool involvesPlayer)
            {
                Calls.Add("bump");
            }
        }

        private sealed class RecordingPlayer : ICuePlayer
        {
            public readonly List<CombatCue> Cues = new List<CombatCue>();
            public readonly List<float> Volumes = new List<float>();

            public void Play(CombatCue cue, float volume)
            {
                Cues.Add(cue);
                Volumes.Add(volume);
            }
        }

        private sealed class RecordingCamera : ICameraImpact
        {
            public readonly List<float> Impacts = new List<float>();
            public int HitStops;
            public int Cancels;

            public void Impact(float trauma, float fovPunchAmount)
            {
                Impacts.Add(trauma);
            }

            public void HitStop(float seconds)
            {
                HitStops++;
            }

            public void CancelHitStop()
            {
                Cancels++;
            }
        }

        private float now;

        private MatchContext Setup(out CarState player, out CarState enemy, out RecordingSink sink, out CombatFeedbackRouter router)
        {
            MatchContext context = TestData.Context();
            player = TestData.Car(context, CarTeam.Player, new Vector2(-30f, -30f), 100f);
            context.PlayerCarId = player.Id;
            enemy = TestData.Car(context, CarTeam.Enemy, new Vector2(0f, 3f), 100f);
            sink = new RecordingSink();
            router = new CombatFeedbackRouter(() => now);
            router.AddSink(sink);
            router.Begin(context);
            now = 0f;
            return context;
        }

        private static ProjectileState Shot(MatchContext context, CarState owner, Vector2 start, float freeze = 0f)
        {
            ProjectileState shot = new ProjectileState(context.NextId(), owner, start, Vector2.up, 60f, 10f, 100f, freeze);
            context.Projectiles.Add(shot);
            context.Events.RaiseProjectileSpawned(shot);
            return shot;
        }

        [Test]
        public void ConfirmedDamageTriggersHitFeedbackOnce()
        {
            MatchContext context = Setup(out CarState player, out CarState enemy, out RecordingSink sink, out CombatFeedbackRouter router);
            Shot(context, player, Vector2.zero);

            new ProjectileSystem().Tick(context, 0.1f);

            CollectionAssert.AreEqual(new[] { HitFeedback.Damage }, sink.Impacts);
            Assert.IsTrue(sink.ImpactByPlayer[0]);
            Assert.IsFalse(sink.ImpactOnPlayer[0]);
            Assert.Less(enemy.Health, 100f, "feedback matches a real health change");
        }

        [Test]
        public void BlockedHitsAreReportedAsBlockedNeverAsDamage()
        {
            MatchContext context = Setup(out CarState player, out CarState enemy, out RecordingSink sink, out CombatFeedbackRouter router);
            enemy.Invulnerable.Start(5f);
            Shot(context, player, Vector2.zero);

            new ProjectileSystem().Tick(context, 0.1f);

            CollectionAssert.AreEqual(new[] { HitFeedback.Blocked }, sink.Impacts);
            Assert.AreEqual(100f, enemy.Health);
        }

        [Test]
        public void FriendlyDeadAndFrozenTargetsProduceNoHitFeedback()
        {
            MatchContext context = Setup(out CarState player, out CarState enemy, out RecordingSink sink, out CombatFeedbackRouter router);
            context.Cars.Remove(enemy);
            CarState friend = TestData.Car(context, CarTeam.Player, new Vector2(0f, 3f), 100f);
            CarState dead = TestData.Car(context, CarTeam.Enemy, new Vector2(0f, 5f), 100f);
            dead.IsAlive = false;
            CarState frozen = TestData.Car(context, CarTeam.Enemy, new Vector2(0f, 7f), 100f);
            frozen.Phase = CarPhase.Frozen;
            Shot(context, player, Vector2.zero);

            new ProjectileSystem().Tick(context, 0.2f);

            CollectionAssert.DoesNotContain(sink.Calls, "impact-Damage");
            CollectionAssert.DoesNotContain(sink.Calls, "impact-Blocked");
            CollectionAssert.DoesNotContain(sink.Calls, "impact-Freeze");
            Assert.AreEqual(100f, friend.Health);
        }

        [Test]
        public void FreezeHitShowsFreezeImpactAndActivationOnceThenRecoveryOnce()
        {
            MatchContext context = Setup(out CarState player, out CarState enemy, out RecordingSink sink, out CombatFeedbackRouter router);
            Shot(context, player, Vector2.zero, 4f);

            new ProjectileSystem().Tick(context, 0.1f);

            CollectionAssert.AreEqual(new[] { HitFeedback.Freeze }, sink.Impacts);
            Assert.AreEqual(1, sink.Calls.FindAll(c => c == "froze").Count);
            Assert.AreEqual(CarPhase.Frozen, enemy.Phase);

            context.Events.RaiseCarEscaped(enemy);
            context.Events.RaiseCarEscaped(enemy);
            context.Events.RaiseCarRecovered(enemy);

            Assert.AreEqual(1, sink.Calls.FindAll(c => c == "thawed").Count, "recovery shows once even if two systems report it");
        }

        [Test]
        public void DestructionFeedbackHappensOnceWhateverHowOftenTheEventRepeats()
        {
            MatchContext context = Setup(out CarState player, out CarState enemy, out RecordingSink sink, out CombatFeedbackRouter router);

            context.Events.RaiseCarDestroyed(enemy, player.Id);
            context.Events.RaiseCarDestroyed(enemy, player.Id);

            Assert.AreEqual(1, sink.Calls.FindAll(c => c == "exploded").Count);
            Assert.IsTrue(sink.LastKillByPlayer);
        }

        [Test]
        public void DuplicateShotEventsProduceOneMuzzleEffectAtTheSimulatedMuzzle()
        {
            MatchContext context = Setup(out CarState player, out CarState enemy, out RecordingSink sink, out CombatFeedbackRouter router);
            ProjectileState shot = Shot(context, player, new Vector2(2f, 1f));

            context.Events.RaiseProjectileSpawned(shot);

            Assert.AreEqual(1, sink.Calls.FindAll(c => c == "fire").Count);
            Assert.AreEqual(shot.Position, sink.LastMuzzle);
            Assert.AreEqual(shot.Direction, sink.LastDirection);
            Assert.IsTrue(sink.LastShotByPlayer);
        }

        [Test]
        public void BotShotsAndHitsOnThePlayerAreFlaggedCorrectly()
        {
            MatchContext context = Setup(out CarState player, out CarState enemy, out RecordingSink sink, out CombatFeedbackRouter router);
            player.Position = new Vector2(0f, 3f);
            player.PreviousPosition = player.Position;
            enemy.Position = new Vector2(40f, 40f);
            enemy.PreviousPosition = enemy.Position;
            Shot(context, enemy, Vector2.zero);

            Assert.IsFalse(sink.LastShotByPlayer);
            new ProjectileSystem().Tick(context, 0.1f);

            Assert.IsTrue(sink.ImpactOnPlayer[0]);
            Assert.IsFalse(sink.ImpactByPlayer[0]);
        }

        [Test]
        public void CollisionFeedbackIsThrottledAndIgnoresSoftBumps()
        {
            MatchContext context = Setup(out CarState player, out CarState enemy, out RecordingSink sink, out CombatFeedbackRouter router);

            context.Events.RaiseCarsCollided(player, enemy, 1f);
            context.Events.RaiseCarsCollided(player, enemy, 9f);
            context.Events.RaiseCarsCollided(player, enemy, 9f);
            now = 0.5f;
            context.Events.RaiseCarsCollided(player, enemy, 9f);

            Assert.AreEqual(2, sink.Calls.FindAll(c => c == "bump").Count);
        }

        [Test]
        public void EndStopsFeedbackAndBeginStartsFresh()
        {
            MatchContext context = Setup(out CarState player, out CarState enemy, out RecordingSink sink, out CombatFeedbackRouter router);
            context.Events.RaiseCarDestroyed(enemy, player.Id);
            router.End();
            context.Events.RaiseCarFrozen(enemy);
            Assert.AreEqual(1, sink.Calls.Count, "nothing after End");

            router.Begin(context);
            context.Events.RaiseCarDestroyed(enemy, player.Id);
            Assert.AreEqual(2, sink.Calls.FindAll(c => c == "exploded").Count, "a new match starts with clean dedupe state");
        }

        [Test]
        public void AudioMapsEachFeedbackToItsCueAndNeverPlaysDamageForBlockedHits()
        {
            RecordingPlayer player = new RecordingPlayer();
            CombatAudioSink audio = new CombatAudioSink(player);
            CarState car = TestData.Car(TestData.Context(), CarTeam.Enemy, Vector2.zero, 100f);

            audio.ShotImpact(Vector2.zero, HitFeedback.Damage, car, true, false);
            audio.ShotImpact(Vector2.zero, HitFeedback.Blocked, car, true, false);
            audio.ShotImpact(Vector2.zero, HitFeedback.Freeze, car, false, false);
            audio.ShotFired(car, Vector2.zero, Vector2.up, true, false);
            audio.CarExploded(car, true);

            CollectionAssert.AreEqual(new[] { CombatCue.HitDamage, CombatCue.HitBlocked, CombatCue.HitFreeze, CombatCue.FireFreeze, CombatCue.Destroy }, player.Cues);
            Assert.AreEqual(1f, player.Volumes[0]);
            Assert.Less(player.Volumes[2], 1f, "events not involving the player are quieter");
        }

        [Test]
        public void InvalidCombatEventsNeverReachTheAudio()
        {
            MatchContext context = TestData.Context();
            CarState player = TestData.Car(context, CarTeam.Player, new Vector2(-30f, -30f), 100f);
            context.PlayerCarId = player.Id;
            CarState friend = TestData.Car(context, CarTeam.Player, new Vector2(0f, 3f), 100f);
            RecordingPlayer recorder = new RecordingPlayer();
            CombatFeedbackRouter router = new CombatFeedbackRouter(() => now);
            router.AddSink(new CombatAudioSink(recorder));
            router.Begin(context);
            Shot(context, player, Vector2.zero);

            new ProjectileSystem().Tick(context, 0.2f);

            CollectionAssert.DoesNotContain(recorder.Cues, CombatCue.HitDamage);
            CollectionAssert.DoesNotContain(recorder.Cues, CombatCue.HitBlocked);
            Assert.AreEqual(100f, friend.Health);
        }

        [Test]
        public void CueThrottlePreventsOverwhelmingRepeats()
        {
            CueThrottle throttle = new CueThrottle();

            Assert.IsTrue(throttle.Allow(CombatCue.FireGun, 1f));
            Assert.IsFalse(throttle.Allow(CombatCue.FireGun, 1.02f));
            Assert.IsTrue(throttle.Allow(CombatCue.HitDamage, 1.02f), "a different cue is independent");
            Assert.IsTrue(throttle.Allow(CombatCue.FireGun, 1.06f));
        }

        [Test]
        public void ProjectileHitOutcomesMatchTheRealSimulationResult()
        {
            MatchContext context = Setup(out CarState player, out CarState enemy, out RecordingSink sink, out CombatFeedbackRouter router);
            List<ProjectileOutcome> outcomes = new List<ProjectileOutcome>();
            context.Events.ProjectileHit += (shot, car, outcome) => outcomes.Add(outcome);
            Shot(context, player, Vector2.zero);
            new ProjectileSystem().Tick(context, 0.1f);
            enemy.Invulnerable.Start(5f);
            Shot(context, player, Vector2.zero);
            new ProjectileSystem().Tick(context, 0.1f);

            CollectionAssert.AreEqual(new[] { ProjectileOutcome.Damaged, ProjectileOutcome.Blocked }, outcomes);
        }

        [Test]
        public void CameraRespondsToTheRightCombatEventsOnly()
        {
            MatchContext context = Setup(out CarState player, out CarState enemy, out RecordingSink sink, out CombatFeedbackRouter router);
            CameraFeelData feel = ScriptableObject.CreateInstance<CameraFeelData>();
            RecordingCamera camera = new RecordingCamera();
            CameraImpulses impulses = new CameraImpulses(camera, feel);
            impulses.Begin(context);

            ProjectileState playerShot = Shot(context, player, Vector2.zero);
            Assert.AreEqual(1, camera.Impacts.Count);
            Assert.AreEqual(feel.FireTrauma, camera.Impacts[0], 0.0001f);

            ProjectileState botShot = Shot(context, enemy, new Vector2(5f, 5f));
            Assert.AreEqual(1, camera.Impacts.Count, "bot shots do not shake the player's camera");

            context.Events.RaiseProjectileHit(playerShot, enemy, ProjectileOutcome.Blocked);
            Assert.AreEqual(1, camera.Impacts.Count, "blocked hits give no camera response");

            context.Events.RaiseProjectileHit(playerShot, enemy, ProjectileOutcome.Frozen);
            Assert.AreEqual(2, camera.Impacts.Count);
            Assert.AreEqual(feel.FreezeDealTrauma, camera.Impacts[1], 0.0001f);

            context.Events.RaiseCarFrozen(enemy);
            Assert.AreEqual(2, camera.Impacts.Count, "an enemy freezing is not a camera event by itself");

            context.Events.RaiseCarFrozen(player);
            Assert.AreEqual(3, camera.Impacts.Count);
            Assert.AreEqual(feel.FrozenSelfTrauma, camera.Impacts[2], 0.0001f);
            Assert.AreEqual(1, camera.HitStops);

            impulses.End();
            context.Events.RaiseCarFrozen(player);
            Assert.AreEqual(3, camera.Impacts.Count, "unsubscribed after End");
            Assert.AreEqual(1, camera.Cancels);
        }

        [Test]
        public void ExistingConfirmedDamageStillShakesTheCameraByTheConfiguredAmount()
        {
            MatchContext context = Setup(out CarState player, out CarState enemy, out RecordingSink sink, out CombatFeedbackRouter router);
            CameraFeelData feel = ScriptableObject.CreateInstance<CameraFeelData>();
            RecordingCamera camera = new RecordingCamera();
            CameraImpulses impulses = new CameraImpulses(camera, feel);
            impulses.Begin(context);

            context.Events.RaiseDamageDealt(enemy, 10f, player.Id);

            Assert.AreEqual(1, camera.Impacts.Count);
            Assert.AreEqual(feel.DealHitTrauma, camera.Impacts[0], 0.0001f);
        }
    }
}
