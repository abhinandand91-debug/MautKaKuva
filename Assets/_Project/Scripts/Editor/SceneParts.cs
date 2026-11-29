using UnityEngine;
using UnityEngine.EventSystems;

namespace MautKaKuva.EditorTools
{
    public static class SceneParts
    {
        public static Camera CreateUiCamera()
        {
            GameObject go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            Camera camera = go.AddComponent<Camera>();
            go.AddComponent<AudioListener>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.08f, 0.06f, 0.04f);
            camera.cullingMask = -1;
            go.transform.position = new Vector3(0f, 0f, -10f);
            return camera;
        }

        public static void CreateEventSystem()
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule), typeof(MautKaKuva.UI.ClearUiSelection));
        }
    }
}
