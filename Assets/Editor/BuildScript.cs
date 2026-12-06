using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Skybound.EditorTools
{
    /// <summary>
    /// One-click Android builds with the mobile settings the release checklist calls
    /// for: landscape, IL2CPP, ARM64, minimum API 23, application id set. The APK is
    /// signed with the debug keystore so it installs on a test device immediately; a
    /// store build swaps in the upload key (see Docs/04-Android-Build-Guide.md).
    /// </summary>
    public static class BuildScript
    {
        const string PackageName = "com.shuraimk.skybound";
        const string OutputFolder = "Builds/Android";

        [MenuItem("Skybound/Build Android APK (test device)")]
        public static void BuildApk()
        {
            Build(false);
        }

        [MenuItem("Skybound/Build Android App Bundle (store)")]
        public static void BuildAppBundle()
        {
            Build(true);
        }

        public static void BuildFromCommandLine()
        {
            Build(false);
        }

        static void Build(bool appBundle)
        {
            ProjectSetup.OpenScene();
            ConfigurePlayer();

            Directory.CreateDirectory(OutputFolder);
            string location = appBundle
                ? Path.Combine(OutputFolder, "Skybound.aab")
                : Path.Combine(OutputFolder, "Skybound.apk");

            EditorUserBuildSettings.buildAppBundle = appBundle;

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { ProjectSetup.ScenePath },
                locationPathName = location,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
                Debug.Log("[Skybound] Build succeeded: " + location + " (" + (summary.totalSize / (1024 * 1024)) + " MB)");
            else
                Debug.LogError("[Skybound] Build failed: " + summary.result + " — " + summary.totalErrors + " error(s)");
        }

        static void ConfigurePlayer()
        {
            PlayerSettings.productName = "Skybound";
            PlayerSettings.companyName = "Shuraim Khan";
            PlayerSettings.bundleVersion = "1.0.0";

            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, PackageName);
            PlayerSettings.Android.bundleVersionCode = 1;

            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;

            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;

            PlayerSettings.colorSpace = ColorSpace.Gamma;
        }
    }
}
