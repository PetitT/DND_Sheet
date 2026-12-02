using UnityEditor;
using UnityEngine;

namespace DnD.EditorTools
{
    /// <summary>One-click player settings for the character app: portrait phone layout and a phone-shaped Windows window.</summary>
    public static class ProjectSetup
    {
        [MenuItem("D&D/Apply App Player Settings")]
        public static void ApplyPlayerSettings()
        {
            PlayerSettings.productName = "D&D 3.5 Characters";
            PlayerSettings.bundleVersion = "0.1.0";

            // Phones: portrait only.
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;

            // Windows: a resizable, phone-shaped window instead of fullscreen.
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 480;
            PlayerSettings.defaultScreenHeight = 900;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = false;

            AssetDatabase.SaveAssets();
            Debug.Log("D&D player settings applied (portrait, windowed 480x900).");
        }

        /// <summary>Builds the Windows player to Builds/Windows. Also callable with -executeMethod in batch mode.</summary>
        [MenuItem("D&D/Build Windows Player")]
        public static void BuildWindows()
        {
            var options = new BuildPlayerOptions
            {
                scenes = EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes),
                locationPathName = "Builds/Windows/DND.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None,
            };
            var report = BuildPipeline.BuildPlayer(options);
            Debug.Log($"Windows build {report.summary.result}: {report.summary.outputPath}");
            if (Application.isBatchMode && report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
                EditorApplication.Exit(1);
        }
    }
}
