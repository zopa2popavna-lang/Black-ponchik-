using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackPonchik.EditorTools
{
    public static class BlackPonchikBuildAutomation
    {
        private const string ScenePath = "Assets/Scenes/CityPrototype.unity";
        private const string IconPath = "Assets/Art/AppIcon.png";
        private const string BundleId = "com.blackponchik.cityrp";

        public static void BuildAndroid()
        {
            PrepareProject(NamedBuildTarget.Android);
            EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
            EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            Build("build/Android/BlackPonchik.apk", BuildTarget.Android);
        }

        public static void BuildIOSProject()
        {
            PrepareProject(NamedBuildTarget.iOS);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS, ScriptingImplementation.IL2CPP);
            Build("build/iOS", BuildTarget.iOS);
        }

        private static void PrepareProject(NamedBuildTarget target)
        {
            if (!File.Exists(ScenePath))
                BlackPonchikSceneBuilder.CreateCityPrototypeScene();

            var scenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled && File.Exists(scene.path))
                .Select(scene => scene.path)
                .ToArray();

            if (scenes.Length == 0)
                throw new BuildFailedException("No enabled scenes are configured for this build.");

            PlayerSettings.productName = "BLACK PONCHIK";
            PlayerSettings.companyName = "BLACK PONCHIK";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.SetApplicationIdentifier(target, BundleId);
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;

            ApplyAppIcon(target);
            Debug.Log("BLACK PONCHIK build scenes: " + string.Join(", ", scenes));
        }

        private static void ApplyAppIcon(NamedBuildTarget target)
        {
            if (!File.Exists(IconPath))
            {
                Debug.LogWarning("App icon PNG is missing. Build will use Unity's default icon.");
                return;
            }

            AssetDatabase.ImportAsset(IconPath, ImportAssetOptions.ForceUpdate);
            Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
            if (icon == null)
                throw new BuildFailedException("Could not import app icon at " + IconPath);

            IconKind iconKind = target == NamedBuildTarget.iOS
                ? IconKind.Application
                : IconKind.Any;
            int[] sizes = PlayerSettings.GetIconSizes(target, iconKind);
            if (sizes == null || sizes.Length == 0)
                throw new BuildFailedException("Unity returned no app icon slots for " + target);

            Texture2D[] iconSlots = new Texture2D[sizes.Length];
            for (int i = 0; i < iconSlots.Length; i++)
                iconSlots[i] = icon;
            PlayerSettings.SetIcons(target, iconSlots, iconKind);

            // Android's adaptive and round icon APIs live in an optional platform
            // extension assembly. Resolve it only on Android builds so the iOS
            // build can compile even when Android Build Support is not installed.
            if (target == NamedBuildTarget.Android)
                ApplyAndroidExtendedIcons(icon);