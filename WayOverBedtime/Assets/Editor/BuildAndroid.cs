using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildAndroid
{
    private const string BundleId = "com.smaicao.wayoverbedtime";
    private const string Il2CppOutputPath = "Builds/Android/WayOverBedtime.apk";

    /// <summary>Release target: IL2CPP + ARM64.</summary>
    public static void Build()
    {
        ConfigurePlayer();
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        BuildPlayer(Il2CppOutputPath);
    }

    /// <summary>Memory-bounded verification build for automated UI acceptance.</summary>
    public static void VerifyUiRedesign()
    {
        string previous = PlayerSettings.GetAdditionalIl2CppArgs();
        try
        {
            PlayerSettings.SetAdditionalIl2CppArgs(previous + " --jobs=2 --bee-jobs=2");
            Build();
        }
        finally
        {
            PlayerSettings.SetAdditionalIl2CppArgs(previous);
            AssetDatabase.SaveAssets();
        }
    }

    private static void ConfigurePlayer()
    {
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, BundleId);
        PlayerSettings.bundleVersion = "1.0";
        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;

        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;

        AssetDatabase.SaveAssets();
    }

    private static void BuildPlayer(string outputPath)
    {
        if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
        {
            throw new InvalidOperationException("Could not switch the active build target to Android.");
        }

        string[] scenes = EditorBuildSettings.scenes
            .Where(scene => scene.enabled)
            .Select(scene => scene.path)
            .ToArray();

        if (scenes.Length == 0)
        {
            throw new InvalidOperationException("No enabled scenes in Build Settings.");
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? "Builds/Android");
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outputPath,
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;
        if (summary.result != BuildResult.Succeeded)
        {
            throw new InvalidOperationException(
                $"Android build failed: {summary.result}, {summary.totalErrors} error(s).");
        }

        Debug.Log($"Android build succeeded: {outputPath} ({summary.totalSize} bytes)");
    }
}
