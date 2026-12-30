using System;
using System.IO;
using System.Linq;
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

            PlayerSettings.SetIcons(target, new[] { icon }, target == NamedBuildTarget.iOS
                ? IconKind.Application
                : IconKind.Any);
        }

        private static void Build(string outputPath, BuildTarget target)
        {
            string directory = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            string[] scenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled && File.Exists(scene.path))
                .Select(scene => scene.path)
                .ToArray();

            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outputPath,
                target = target,
                options = BuildOptions.None
            });

            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException("Build failed: " + report.summary.result +
                    " | errors: " + report.summary.totalErrors);

            Debug.Log("BLACK PONCHIK build complete: " + outputPath +
                " | size: " + report.summary.totalSize + " bytes");
        }
    }
}