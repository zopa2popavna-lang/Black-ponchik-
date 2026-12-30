using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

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
            Build(GetWorkspaceBuildPath("Android/BlackPonchik.apk"), BuildTarget.Android);
        }

        public static void BuildIOSProject()
        {
            PrepareProject(NamedBuildTarget.iOS);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS, ScriptingImplementation.IL2CPP);
            Build(GetWorkspaceBuildPath("iOS"), BuildTarget.iOS);
        }

        private static void PrepareProject(NamedBuildTarget target)
        {
            if (!File.Exists(ScenePath))
                BlackPonchikSceneBuilder.CreateCityPrototypeScene();

            string[] scenes = EditorBuildSettings.scenes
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
                throw new BuildFailedException("App icon PNG is missing: " + IconPath);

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

            if (target == NamedBuildTarget.Android)
                ApplyAndroidExtendedIcons(icon);
        }

        private static void ApplyAndroidExtendedIcons(Texture2D icon)
        {
            Type kindType = Type.GetType(
                "UnityEditor.Android.AndroidPlatformIconKind, UnityEditor.Android.Extensions", false);
            if (kindType == null)
            {
                Debug.LogWarning("Android adaptive icon extension is unavailable; legacy app icons were applied.");
                return;
            }

            ApplyAndroidIconKind(icon, kindType, "Adaptive", true);
            ApplyAndroidIconKind(icon, kindType, "Round", false);
        }

        private static void ApplyAndroidIconKind(Texture2D icon, Type kindType, string fieldName, bool layered)
        {
            FieldInfo field = kindType.GetField(fieldName, BindingFlags.Public | BindingFlags.Static);
            if (field == null)
                return;

            PlatformIconKind kind = field.GetValue(null) as PlatformIconKind;
            if (kind == null)
                return;

            PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind);
            for (int i = 0; i < icons.Length; i++)
            {
                if (layered)
                    icons[i].SetTextures(new[] { icon, icon });
                else
                    icons[i].SetTexture(icon);
            }
            PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, icons);
        }

        private static string GetWorkspaceBuildPath(string relativePath)
        {
            DirectoryInfo projectDirectory = Directory.GetParent(Application.dataPath);
            DirectoryInfo workspaceDirectory = projectDirectory != null ? projectDirectory.Parent : null;
            if (workspaceDirectory == null)
                throw new BuildFailedException("Could not resolve repository workspace path.");
            return Path.Combine(workspaceDirectory.FullName, "build", relativePath);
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