using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BtlCiBuild
{
    public static void BuildApk()
    {
        Directory.CreateDirectory("/tmp/BtlBuild");
        EditorUserBuildSettings.buildAppBundle = false;
        var options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/SampleScene.unity" },
            locationPathName = "/tmp/BtlBuild/MobileJumpKing.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None,
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;
        Debug.Log($"BTLCI_RESULT={summary.result} size={summary.totalSize} errors={summary.totalErrors} time={summary.totalTime}");
        if (summary.result != BuildResult.Succeeded)
        {
            EditorApplication.Exit(1);
        }
    }
}
