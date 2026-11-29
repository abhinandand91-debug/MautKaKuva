using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class AndroidSetup
    {
        public static void Apply()
        {
            PlayerSettings.companyName = "MKK Studio";
            PlayerSettings.productName = "Maut Ka Kuva";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.mkkstudio.mautkakuva");
            ApplyOrientation();
            ApplyAndroidOptions();
        }

        private static void ApplyOrientation()
        {
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
        }

        private static void ApplyAndroidOptions()
        {
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.Android.bundleVersionCode = 1;
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;
            PlayerSettings.Android.optimizedFramePacing = true;
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Medium);
            PlayerSettings.stripUnusedMeshComponents = true;
            PlayerSettings.gpuSkinning = true;
            PlayerSettings.Android.optimizedFramePacing = true;
            PlayerSettings.gcIncremental = true;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { UnityEngine.Rendering.GraphicsDeviceType.Vulkan, UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3 });
        }
    }
}
