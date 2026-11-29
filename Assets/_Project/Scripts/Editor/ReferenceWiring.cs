using MautKaKuva.Controls;
using MautKaKuva.Data;
using MautKaKuva.Flow;
using MautKaKuva.Presentation;
using MautKaKuva.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.EditorTools
{
    public static class ReferenceWiring
    {
        public static void WireBootstrap(GameBootstrap bootstrap)
        {
            SerializedObject so = SerializedUtil.Open(bootstrap);
            SerializedUtil.SetReference(so, "database", AssetDatabase.LoadAssetAtPath<GameDatabase>(ProjectPaths.Database));
            SerializedUtil.SetReference(so, "presenter", Find<MatchPresenter>());
            SerializedUtil.SetReference(so, "cameraRig", Find<CameraRig>());
            SerializedUtil.SetReference(so, "controls", Find<ControlsHub>());
            SerializedUtil.SetReference(so, "haptics", Find<HapticsPlayer>());
            SerializedUtil.SetReference(so, "hud", Find<HudView>());
            SerializedUtil.SetReference(so, "hintView", Find<HintView>());
            SerializedUtil.SetReference(so, "hudStatic", Find<HudStaticView>());
            SerializedUtil.SetReference(so, "loadoutPanel", Find<LoadoutPanelView>());
            SerializedUtil.SetReference(so, "resultPanel", Find<ResultPanelView>());
            SerializedUtil.SetReference(so, "cameraButton", FindCameraButton());
            SerializedUtil.SetReference(so, "settingsPanel", Find<SettingsPanelView>());
            SerializedUtil.SetReference(so, "layoutMirror", Find<HudLayoutMirror>());
            SerializedUtil.SetReference(so, "minimap", Find<MinimapView>());
            SerializedUtil.SetReference(so, "garagePanel", Find<GaragePanelView>());
            SerializedUtil.SetReference(so, "lockButton", Find<LockButtonView>());
            SerializedUtil.Apply(so);
            EditorUtility.SetDirty(bootstrap);
        }

        public static void WireFootballBootstrap(FootballBootstrap bootstrap)
        {
            SerializedObject so = SerializedUtil.Open(bootstrap);
            SerializedUtil.SetReference(so, "database", AssetDatabase.LoadAssetAtPath<GameDatabase>(ProjectPaths.Database));
            SerializedUtil.SetReference(so, "presenter", Find<MatchPresenter>());
            SerializedUtil.SetReference(so, "ballPresenter", Find<FootballPresenter>());
            SerializedUtil.SetReference(so, "cameraRig", Find<CameraRig>());
            SerializedUtil.SetReference(so, "controls", Find<ControlsHub>());
            SerializedUtil.SetReference(so, "haptics", Find<HapticsPlayer>());
            SerializedUtil.SetReference(so, "hud", Find<FootballHudView>());
            SerializedUtil.SetReference(so, "setupPanel", Find<FootballSetupPanelView>());
            SerializedUtil.SetReference(so, "resultPanel", Find<FootballResultPanelView>());
            SerializedUtil.SetReference(so, "settingsPanel", Find<SettingsPanelView>());
            SerializedUtil.SetReference(so, "layoutMirror", Find<HudLayoutMirror>());
            SerializedUtil.SetReference(so, "minimap", Find<MinimapView>());
            SerializedUtil.SetReference(so, "cameraButton", FindCameraButton());
            SerializedUtil.Apply(so);
            EditorUtility.SetDirty(bootstrap);
        }

        public static void WireTeamBattleBootstrap(TeamBattleBootstrap bootstrap)
        {
            SerializedObject so = SerializedUtil.Open(bootstrap);
            SerializedUtil.SetReference(so, "database", AssetDatabase.LoadAssetAtPath<GameDatabase>(ProjectPaths.Database));
            SerializedUtil.SetReference(so, "presenter", Find<MatchPresenter>());
            SerializedUtil.SetReference(so, "cameraRig", Find<CameraRig>());
            SerializedUtil.SetReference(so, "controls", Find<ControlsHub>());
            SerializedUtil.SetReference(so, "haptics", Find<HapticsPlayer>());
            SerializedUtil.SetReference(so, "hud", Find<TeamBattleHudView>());
            SerializedUtil.SetReference(so, "resultPanel", Find<TeamBattleResultPanelView>());
            SerializedUtil.SetReference(so, "settingsPanel", Find<SettingsPanelView>());
            SerializedUtil.SetReference(so, "layoutMirror", Find<HudLayoutMirror>());
            SerializedUtil.SetReference(so, "cameraButton", FindCameraButton());
            SerializedUtil.SetReference(so, "lockButton", Find<LockButtonView>());
            SerializedUtil.SetReference(so, "minimap", Find<MinimapView>());
            SerializedUtil.Apply(so);
            EditorUtility.SetDirty(bootstrap);
        }

        public static void WireFootballCameraRig(CameraRig rig, CameraProfileData[] profiles)
        {
            SerializedObject so = SerializedUtil.Open(rig);
            SerializedUtil.SetReference(so, "controlledCamera", Find<Camera>());
            SerializedUtil.SetReferences(so, "profiles", profiles);
            SerializedUtil.SetReference(so, "feel", AssetDatabase.LoadAssetAtPath<CameraFeelData>(ProjectPaths.CameraFeel));
            SerializedUtil.SetReference(so, "profileLabel", FindCameraLabel());
            SerializedUtil.SetInt(so, "startProfileIndex", 0);
            SerializedUtil.Apply(so);
            EditorUtility.SetDirty(rig);
        }

        public static void WireFootballPresenter(FootballPresenter presenter, Transform viewRoot)
        {
            SerializedObject so = SerializedUtil.Open(presenter);
            SerializedUtil.SetReference(so, "ballPrefab", AssetDatabase.LoadAssetAtPath<BallView>(PrefabBuilder.BallPath));
            SerializedUtil.SetReference(so, "padPrefab", AssetDatabase.LoadAssetAtPath<BoostPadView>(PrefabBuilder.BoostPadPath));
            SerializedUtil.SetReference(so, "viewRoot", viewRoot);
            SerializedUtil.Apply(so);
        }

        public static void WireCameraRig(CameraRig rig)
        {
            GameDatabase database = AssetDatabase.LoadAssetAtPath<GameDatabase>(ProjectPaths.Database);
            SerializedObject so = SerializedUtil.Open(rig);
            SerializedUtil.SetReference(so, "controlledCamera", Find<Camera>());
            SerializedUtil.SetReferences(so, "profiles", database.CameraProfiles);
            SerializedUtil.SetReference(so, "feel", AssetDatabase.LoadAssetAtPath<CameraFeelData>(ProjectPaths.CameraFeel));
            SerializedUtil.SetReference(so, "profileLabel", FindCameraLabel());
            SerializedUtil.Apply(so);
            EditorUtility.SetDirty(rig);
        }

        public static void WireControlsHub(ControlsHub hub, ControlSource[] sources)
        {
            SerializedObject so = SerializedUtil.Open(hub);
            SerializedUtil.SetReference(so, "settings", LoadSettings());
            SerializedUtil.SetReferences(so, "sources", sources);
            SerializedUtil.Apply(so);
        }

        public static void WireTouchSource(TouchControlSource touch, JoystickView joystick, HoldButtonView slot0, HoldButtonView slot1)
        {
            SerializedObject so = SerializedUtil.Open(touch);
            SerializedUtil.SetReference(so, "settings", LoadSettings());
            SerializedUtil.SetReference(so, "joystick", joystick);
            SerializedUtil.SetReference(so, "slot0Button", slot0);
            SerializedUtil.SetReference(so, "slot1Button", slot1);
            SerializedUtil.Apply(so);
        }

        public static void WireKeyboardSource(KeyboardControlSource keyboard)
        {
            SerializedObject so = SerializedUtil.Open(keyboard);
            SerializedUtil.SetReference(so, "bindings", LoadBindings());
            SerializedUtil.Apply(so);
        }

        public static void WireGamepadSource(GamepadControlSource gamepad)
        {
            SerializedObject so = SerializedUtil.Open(gamepad);
            SerializedUtil.SetReference(so, "settings", LoadSettings());
            SerializedUtil.SetReference(so, "bindings", LoadBindings());
            SerializedUtil.Apply(so);
        }

        public static void WireHaptics(HapticsPlayer haptics, HudBuilder hud)
        {
            SerializedObject so = SerializedUtil.Open(haptics);
            SerializedUtil.SetReference(so, "settings", LoadSettings());
            SerializedUtil.Apply(so);
            SetHaptics(hud.Joystick, haptics);
            SetHaptics(hud.Slot0, haptics);
            SetHaptics(hud.Slot1, haptics);
        }

        public static void WireOverlay(TouchOverlayView overlay, ControlsHub hub, HudBuilder hud)
        {
            SerializedObject so = SerializedUtil.Open(overlay);
            SerializedUtil.SetReference(so, "hub", hub);
            SerializedUtil.SetReference(so, "joystick", hud.Joystick);
            SerializedUtil.SetReferences(so, "buttons", new Object[] { hud.Slot0, hud.Slot1 });
            SerializedUtil.Apply(so);
        }

        public static ControlSettingsData LoadSettings()
        {
            return AssetDatabase.LoadAssetAtPath<ControlSettingsData>(ProjectPaths.ControlSettings);
        }

        public static ControlBindingsData LoadBindings()
        {
            return AssetDatabase.LoadAssetAtPath<ControlBindingsData>(ProjectPaths.ControlBindings);
        }

        private static void SetHaptics(Object target, HapticsPlayer haptics)
        {
            SerializedObject so = SerializedUtil.Open(target);
            SerializedUtil.SetReference(so, "haptics", haptics);
            SerializedUtil.Apply(so);
        }

        public static void WirePresenter(MatchPresenter presenter, Transform viewRoot)
        {
            SerializedObject so = SerializedUtil.Open(presenter);
            SerializedUtil.SetReference(so, "carPrefab", AssetDatabase.LoadAssetAtPath<CarView>(PrefabBuilder.CarPath));
            SerializedUtil.SetReference(so, "projectilePrefab", AssetDatabase.LoadAssetAtPath<ProjectileView>(PrefabBuilder.ProjectilePath));
            SerializedUtil.SetReference(so, "bombPrefab", AssetDatabase.LoadAssetAtPath<BombView>(PrefabBuilder.BombPath));
            SerializedUtil.SetReference(so, "padPrefab", AssetDatabase.LoadAssetAtPath<PadView>(PrefabBuilder.PadPath));
            SerializedUtil.SetReference(so, "towLinePrefab", AssetDatabase.LoadAssetAtPath<TowLineView>(PrefabBuilder.TowLinePath));
            SerializedUtil.SetReference(so, "damageNumberPrefab", AssetDatabase.LoadAssetAtPath<DamageNumberView>(PrefabBuilder.DamageNumberPath));
            SerializedUtil.SetReference(so, "viewRoot", viewRoot);
            SerializedUtil.Apply(so);
        }

        private static T Find<T>() where T : Object
        {
            return Object.FindFirstObjectByType<T>(FindObjectsInactive.Include);
        }

        private static Text FindCameraLabel()
        {
            Button button = FindCameraButton();
            return button == null ? null : button.GetComponentInChildren<Text>(true);
        }

        private static Button FindCameraButton()
        {
            foreach (Button button in Object.FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (button.name == "CameraButton")
                {
                    return button;
                }
            }

            return null;
        }
    }
}
