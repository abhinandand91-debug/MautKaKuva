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
            SerializedUtil.SetReference(so, "hud", Find<HudView>());
            SerializedUtil.SetReference(so, "hudStatic", Find<HudStaticView>());
            SerializedUtil.SetReference(so, "loadoutPanel", Find<LoadoutPanelView>());
            SerializedUtil.SetReference(so, "resultPanel", Find<ResultPanelView>());
            SerializedUtil.SetReference(so, "cameraButton", FindCameraButton());
            SerializedUtil.Apply(so);
            EditorUtility.SetDirty(bootstrap);
        }

        public static void WireCameraRig(CameraRig rig)
        {
            GameDatabase database = AssetDatabase.LoadAssetAtPath<GameDatabase>(ProjectPaths.Database);
            SerializedObject so = SerializedUtil.Open(rig);
            SerializedUtil.SetReference(so, "controlledCamera", Find<Camera>());
            SerializedUtil.SetReferences(so, "profiles", database.CameraProfiles);
            SerializedUtil.Apply(so);
            EditorUtility.SetDirty(rig);
        }

        public static void WireControlsHub(ControlsHub hub, ControlSource[] sources)
        {
            SerializedObject so = SerializedUtil.Open(hub);
            SerializedUtil.SetReferences(so, "sources", sources);
            SerializedUtil.Apply(so);
        }

        public static void WireTouchSource(TouchControlSource touch, JoystickView joystick, HoldButtonView slot0, HoldButtonView slot1)
        {
            SerializedObject so = SerializedUtil.Open(touch);
            SerializedUtil.SetReference(so, "joystick", joystick);
            SerializedUtil.SetReference(so, "slot0Button", slot0);
            SerializedUtil.SetReference(so, "slot1Button", slot1);
            SerializedUtil.Apply(so);
        }

        public static void WirePresenter(MatchPresenter presenter, Transform viewRoot)
        {
            SerializedObject so = SerializedUtil.Open(presenter);
            SerializedUtil.SetReference(so, "carPrefab", AssetDatabase.LoadAssetAtPath<CarView>(PrefabBuilder.CarPath));
            SerializedUtil.SetReference(so, "projectilePrefab", AssetDatabase.LoadAssetAtPath<ProjectileView>(PrefabBuilder.ProjectilePath));
            SerializedUtil.SetReference(so, "bombPrefab", AssetDatabase.LoadAssetAtPath<BombView>(PrefabBuilder.BombPath));
            SerializedUtil.SetReference(so, "padPrefab", AssetDatabase.LoadAssetAtPath<PadView>(PrefabBuilder.PadPath));
            SerializedUtil.SetReference(so, "viewRoot", viewRoot);
            SerializedUtil.Apply(so);
        }

        private static T Find<T>() where T : Object
        {
            return Object.FindFirstObjectByType<T>(FindObjectsInactive.Include);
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
