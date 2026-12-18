using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

internal static class EscapeBotBuild
{
    [InitializeOnLoadMethod]
    private static void SetPlayScene()
    {
        UnityEditor.SceneManagement.EditorSceneManager.playModeStartScene =
            AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Outpost.unity");
    }

    [MenuItem("EscapeBot2/Build Versioned macOS Player")]
    public static void Mac()
    {
        string output = Environment.GetEnvironmentVariable("ESCAPEBOT_BUILD_OUTPUT");
        if (string.IsNullOrWhiteSpace(output))
            output = "Builds/EscapeBot2-v1.2-mac.app";

        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output)));
        var options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Outpost.unity" },
            locationPathName = output,
            target = BuildTarget.StandaloneOSX
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new BuildFailedException(report.summary.result.ToString());

        UnityEngine.Debug.Log($"EscapeBot2 build succeeded: {output} ({report.summary.totalSize} bytes)");
    }
}
