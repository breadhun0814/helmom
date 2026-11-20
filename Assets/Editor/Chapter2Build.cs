using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class Chapter2Build
{
    [MenuItem("헬맘/Windows 빌드")]
    public static void Windows()
    {
        const string path = "Build/Windows/Sightline.exe";
        Directory.CreateDirectory("Build/Windows");
        PlayerSettings.productName = "헬맘";
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = UnityEngine.FullScreenMode.Windowed;
        var report = BuildPipeline.BuildPlayer(
            new[] { "Assets/Scenes/Chapter2.unity" }, path,
            BuildTarget.StandaloneWindows64, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException($"Windows build: {report.summary.result}");
    }
}
