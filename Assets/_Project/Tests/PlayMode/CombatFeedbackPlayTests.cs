using System.Collections;
using MautKaKuva.Presentation;
using MautKaKuva.Simulation;
using MautKaKuva.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using UnityEngine.UIElements;

namespace MautKaKuva.Tests
{
    public sealed class CombatFeedbackPlayTests
    {
        private static MatchContext ContextOf(MatchPresenter presenter)
        {
            System.Reflection.FieldInfo field = typeof(MatchPresenter).GetField("context", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            return (MatchContext)field.GetValue(presenter);
        }

        private static UnityEngine.UIElements.Button LabButton(string text)
        {
            UIDocument document = Object.FindFirstObjectByType<UIDocument>();

            foreach (UnityEngine.UIElements.Button button in UQueryExtensions.Query<UnityEngine.UIElements.Button>(document.rootVisualElement).ToList())
            {
                if (button.text == text)
                {
                    return button;
                }
            }

            return null;
        }

        private static void Click(UnityEngine.UIElements.Button button)
        {
            using (NavigationSubmitEvent submit = NavigationSubmitEvent.GetPooled())
            {
                submit.target = button;
                button.SendEvent(submit);
            }
        }

        private static IEnumerator OpenLab()
        {
            SceneManager.LoadScene("VehicleLab");
            yield return new WaitForSeconds(1.5f);
        }

        private static ProjectileState Fake(MatchContext context, CarState owner, int index)
        {
            ProjectileState shot = new ProjectileState(context.NextId() + index, owner, owner.Position, Vector2.up, 30f, 5f, 20f, 0f);
            return shot;
        }

        [UnityTest]
        public IEnumerator HeavyFiringReusesPooledEffectsAndAudioVoices()
        {
            yield return OpenLab();
            CombatFeedbackHub hub = Object.FindFirstObjectByType<CombatFeedbackHub>();
            MatchContext context = ContextOf(Object.FindFirstObjectByType<MatchPresenter>());
            int children = hub.transform.childCount;
            int capacity = hub.Effects.PoolCapacity;
            int voices = hub.GetComponents<AudioSource>().Length;
            int hierarchyBefore = hub.GetComponentsInChildren<Transform>(true).Length;

            for (int i = 0; i < 400; i++)
            {
                context.Events.RaiseProjectileSpawned(Fake(context, context.Player, i * 2));
            }

            yield return null;
            yield return null;

            Assert.AreEqual(children, hub.transform.childCount, "no effect objects were created during firing");
            Assert.AreEqual(capacity, hub.Effects.PoolCapacity);
            Assert.AreEqual(voices, hub.GetComponents<AudioSource>().Length);
            Assert.AreEqual(8, voices);
            Assert.AreEqual(hierarchyBefore, hub.GetComponentsInChildren<Transform>(true).Length, "the feedback hierarchy did not grow");
            Assert.Greater(hub.Audio.PlayedCount, 0);
            Assert.Less(hub.Audio.PlayedCount, 400, "the cue throttle stops 400 shots becoming 400 sounds");
            Assert.LessOrEqual(hub.Effects.ActiveEffects, capacity);
        }

        [UnityTest]
        public IEnumerator DestructionExplodesOnceEvenIfReportedTwice()
        {
            yield return OpenLab();
            CombatFeedbackHub hub = Object.FindFirstObjectByType<CombatFeedbackHub>();
            MatchContext context = ContextOf(Object.FindFirstObjectByType<MatchPresenter>());

            context.Events.RaiseCarDestroyed(context.Player, -1);
            context.Events.RaiseCarDestroyed(context.Player, -1);
            yield return null;

            Assert.AreEqual(1, hub.Effects.ExplosionActive);
        }

        [UnityTest]
        public IEnumerator HitMarkerShowsForConfirmedDamageAndIsDimmerWhenBlocked()
        {
            yield return OpenLab();
            Click(LabButton("+ DUMMY"));
            yield return new WaitForSeconds(1f);
            CombatFeedbackHub hub = Object.FindFirstObjectByType<CombatFeedbackHub>();
            MatchContext context = ContextOf(Object.FindFirstObjectByType<MatchPresenter>());
            CarState dummy = null;

            foreach (CarState car in context.Cars)
            {
                if (car.Team == CarTeam.Enemy)
                {
                    dummy = car;
                }
            }

            Assert.IsNotNull(dummy);
            Assert.IsFalse(hub.Marker.Visible);
            ProjectileState shot = Fake(context, context.Player, 1);

            context.Events.RaiseProjectileHit(shot, dummy, ProjectileOutcome.Damaged);
            Assert.IsTrue(hub.Marker.Visible);
            Assert.AreEqual(1f, hub.Marker.CurrentColor.a, 0.001f);

            context.Events.RaiseProjectileHit(shot, dummy, ProjectileOutcome.Blocked);
            Assert.LessOrEqual(hub.Marker.CurrentColor.a, 0.6f);

            hub.Marker.Hide();
            context.Events.RaiseProjectileHit(Fake(context, dummy, 2), context.Player, ProjectileOutcome.Damaged);
            Assert.IsFalse(hub.Marker.Visible, "being hit does not show the enemy-hit confirmation");

            yield return new WaitForSeconds(0.3f);
            context.Events.RaiseProjectileHit(shot, dummy, ProjectileOutcome.Damaged);
            yield return new WaitForSeconds(0.3f);
            Assert.IsFalse(hub.Marker.Visible, "the marker is short");
        }

        [UnityTest]
        public IEnumerator FiringKicksTheTurretBackAndItRecovers()
        {
            yield return OpenLab();
            MatchPresenter presenter = Object.FindFirstObjectByType<MatchPresenter>();
            MatchContext context = ContextOf(presenter);
            TurretMount mount = presenter.PlayerView.GetComponentInChildren<TurretMount>(true);
            Assert.IsNotNull(mount);

            context.Events.RaiseProjectileSpawned(Fake(context, context.Player, 5));
            yield return null;
            Assert.Greater(mount.Recoil, 0.5f);

            yield return new WaitForSeconds(0.6f);
            Assert.AreEqual(0f, mount.Recoil, 0.001f);
        }

        [UnityTest]
        public IEnumerator FeedbackIsRemovedWhenTheMatchIsRebuilt()
        {
            yield return OpenLab();
            CombatFeedbackHub first = Object.FindFirstObjectByType<CombatFeedbackHub>();
            Assert.AreEqual(1, Object.FindObjectsByType<CombatFeedbackHub>(FindObjectsSortMode.None).Length);

            Click(LabButton("RESET CAR"));
            yield return null;
            yield return null;

            CombatFeedbackHub[] hubs = Object.FindObjectsByType<CombatFeedbackHub>(FindObjectsSortMode.None);
            Assert.AreEqual(1, hubs.Length, "the old hub and its pooled effects are gone");
            Assert.IsTrue(first == null);
            Assert.AreNotSame(first, hubs[0]);
        }

        [UnityTest]
        public IEnumerator HudAmmoFollowsTheAuthoritativeWeaponState()
        {
            yield return OpenLab();
            MatchContext context = null;

            for (int i = 0; i < 25; i++)
            {
                Click(LabButton("NEXT"));
                yield return null;
                context = ContextOf(Object.FindFirstObjectByType<MatchPresenter>());

                if (context.Player.Weapons.Count > 0 && context.Player.Weapons[0].AmmoLeft > 0)
                {
                    break;
                }
            }

            Assert.IsTrue(context.Player.Weapons.Count > 0 && context.Player.Weapons[0].AmmoLeft > 0, "found an ammo weapon");
            context.Player.Weapons[0].SpendAmmo();
            context.Player.Weapons[0].SpendAmmo();
            context.Player.Weapons[0].SpendAmmo();
            yield return new WaitForSeconds(0.2f);

            HudView hud = Object.FindFirstObjectByType<HudView>();
            System.Reflection.FieldInfo field = typeof(HudView).GetField("slotTexts", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            Text[] texts = (Text[])field.GetValue(hud);
            StringAssert.Contains(context.Player.Weapons[0].AmmoLeft.ToString(), texts[0].text);
        }

        [UnityTest]
        public IEnumerator BoostButtonShowsItsIconCooldownRingAndActiveState()
        {
            yield return OpenLab();
            MatchContext context = null;
            CarState player = null;
            EquippedWeapon boost = null;

            for (int i = 0; i < 25 && boost == null; i++)
            {
                Click(LabButton("NEXT"));
                yield return null;
                context = ContextOf(Object.FindFirstObjectByType<MatchPresenter>());
                player = context.Player;

                if (player.Weapons.Count > 0 && player.Weapons[0].Data.Kind == MautKaKuva.Data.WeaponKind.Boost)
                {
                    boost = player.Weapons[0];
                }
            }

            Assert.IsNotNull(boost, "found the boost weapon in slot 1");
            yield return new WaitForSeconds(0.3f);
            HudView hud = Object.FindFirstObjectByType<HudView>();
            System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            UnityEngine.UI.Image[] icons = (UnityEngine.UI.Image[])typeof(HudView).GetField("slotIcons", flags).GetValue(hud);
            UnityEngine.UI.Image[] rings = (UnityEngine.UI.Image[])typeof(HudView).GetField("slotCooldowns", flags).GetValue(hud);
            Assert.IsTrue(icons[0].enabled);
            StringAssert.Contains("IconBolt", icons[0].sprite.name);
            Assert.AreEqual(Color.white, icons[0].color, "ready: bright icon");
            Assert.AreEqual(0f, rings[0].fillAmount, 0.01f);

            boost.Active.Start(1.5f);
            boost.Cooldown.Start(6.5f);
            yield return new WaitForSeconds(0.2f);
            Assert.Greater(icons[0].color.b, icons[0].color.r, "active: cyan glow");

            boost.Active.Tick(5f);
            yield return new WaitForSeconds(0.2f);
            Assert.Less(icons[0].color.a, 0.6f, "cooling: dimmed icon");
            Assert.Greater(rings[0].fillAmount, 0.1f, "cooling: the ring shows the time left");

            boost.Cooldown.Tick(10f);
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(1f, icons[0].color.a, 0.01f);
            Assert.AreEqual(0f, rings[0].fillAmount, 0.01f);
        }

        [UnityTest]
        public IEnumerator BoostPullsTheCameraBackAddsSpeedLinesAndThenReturns()
        {
            yield return OpenLab();
            EquippedWeapon boost = null;
            CarState player = null;

            for (int i = 0; i < 25 && boost == null; i++)
            {
                Click(LabButton("NEXT"));
                yield return null;
                player = ContextOf(Object.FindFirstObjectByType<MatchPresenter>()).Player;

                if (player.Weapons.Count > 0 && player.Weapons[0].Data.Kind == MautKaKuva.Data.WeaponKind.Boost)
                {
                    boost = player.Weapons[0];
                }
            }

            Assert.IsNotNull(boost);
            yield return new WaitForSeconds(1.2f);
            CameraRig rig = Object.FindFirstObjectByType<CameraRig>();
            CombatFeedbackHub hub = Object.FindFirstObjectByType<CombatFeedbackHub>();
            Camera camera = Camera.main;
            Transform car = Object.FindFirstObjectByType<MatchPresenter>().PlayerView.transform;
            float restDistance = Vector3.Distance(camera.transform.position, car.position);
            float restFov = camera.fieldOfView;
            Assert.IsFalse(hub.SpeedLines.Emitting);
            Assert.AreEqual(0f, hub.BoostLevel, 0.01f);

            boost.Active.Start(2.2f);
            boost.Cooldown.Start(8.2f);
            yield return new WaitForSeconds(0.8f);

            Assert.Greater(hub.BoostLevel, 0.9f);
            Assert.Greater(rig.BoostAmount, 0.9f);
            Assert.Greater(camera.fieldOfView, restFov + 4f, "wider view while boosting");
            Assert.Greater(Vector3.Distance(camera.transform.position, car.position), restDistance + 0.8f, "camera pulls back");
            Assert.IsTrue(hub.SpeedLines.Emitting, "speed lines while boosting");

            boost.Active.Tick(5f);
            yield return new WaitForSeconds(1.5f);

            Assert.AreEqual(0f, hub.BoostLevel, 0.02f);
            Assert.AreEqual(restFov, camera.fieldOfView, 0.6f);
            Assert.AreEqual(restDistance, Vector3.Distance(camera.transform.position, car.position), 0.3f);
            Assert.IsFalse(hub.SpeedLines.Emitting);
        }
    }
}
