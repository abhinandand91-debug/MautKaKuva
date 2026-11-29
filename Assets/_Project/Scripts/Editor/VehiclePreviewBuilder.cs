using MautKaKuva.UI;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class VehiclePreviewBuilder
    {
        private const string TexturePath = ProjectPaths.TextureArt + "/VehiclePreview.renderTexture";
        private static readonly Vector3 Origin = new Vector3(500f, 0f, 0f);

        public static RenderTexture Texture
        {
            get
            {
                RenderTexture texture = AssetDatabase.LoadAssetAtPath<RenderTexture>(TexturePath);

                if (texture != null)
                {
                    return texture;
                }

                texture = new RenderTexture(640, 400, 16);
                AssetDatabase.CreateAsset(texture, TexturePath);
                return texture;
            }
        }

        public static VehiclePreview Build()
        {
            GameObject rig = new GameObject("VehiclePreviewRig");
            rig.transform.position = Origin;
            GameObject turntable = new GameObject("Turntable");
            turntable.transform.SetParent(rig.transform, false);
            GameObject cameraObject = new GameObject("PreviewCamera");
            cameraObject.transform.SetParent(rig.transform, false);
            cameraObject.transform.localPosition = new Vector3(0f, 2.6f, -9.5f);
            cameraObject.transform.localRotation = Quaternion.Euler(12f, 0f, 0f);
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.1f, 0.11f, 0.14f, 1f);
            camera.fieldOfView = 32f;
            camera.targetTexture = Texture;
            camera.depth = -5f;
            GameObject lightObject = new GameObject("PreviewLight");
            lightObject.transform.SetParent(rig.transform, false);
            lightObject.transform.localRotation = Quaternion.Euler(45f, -35f, 0f);
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            VehiclePreview preview = rig.AddComponent<VehiclePreview>();
            SerializedObject so = SerializedUtil.Open(preview);
            SerializedUtil.SetReference(so, "turntable", turntable.transform);
            SerializedUtil.Apply(so);
            return preview;
        }
    }
}
