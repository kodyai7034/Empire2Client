using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class BuildServer
{
    private static readonly string[] ServerScenes = new[]
    {
        "Assets/_Project/Scenes/Offline.unity",
        "Assets/_Project/Scenes/Boot.unity",
        "Assets/_Project/Scenes/World.unity",
    };

    [MenuItem("Empire2/Build Windows Server")]
    public static void BuildWindowsServer()
    {
        var options = new BuildPlayerOptions
        {
            scenes = ServerScenes,
            locationPathName = "Deploy/ServerBuild/Empire2Server.exe",
            target = BuildTarget.StandaloneWindows64,
            subtarget = (int)StandaloneBuildSubtarget.Server,
            options = BuildOptions.CompressWithLz4HC,
        };

        Debug.Log("[Build] Starting Windows server build...");
        var report = BuildPipeline.BuildPlayer(options);
        LogResult(report);

        if (Application.isBatchMode)
            EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
    }

    [MenuItem("Empire2/Build Windows Client")]
    public static void BuildWindowsClient()
    {
        var options = new BuildPlayerOptions
        {
            scenes = ServerScenes, // Same scenes work for client
            locationPathName = "Build/Client/Empire2.exe",
            target = BuildTarget.StandaloneWindows64,
            subtarget = (int)StandaloneBuildSubtarget.Player,
            options = BuildOptions.CompressWithLz4HC,
        };

        Debug.Log("[Build] Starting Windows client build...");
        var report = BuildPipeline.BuildPlayer(options);
        LogResult(report);

        if (Application.isBatchMode)
            EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
    }

    [MenuItem("Empire2/Build Linux Server")]
    public static void BuildLinuxServer()
    {
        var options = new BuildPlayerOptions
        {
            scenes = ServerScenes,
            locationPathName = "Deploy/ServerBuild/Empire2Server",
            target = BuildTarget.StandaloneLinux64,
            subtarget = (int)StandaloneBuildSubtarget.Server,
            options = BuildOptions.CompressWithLz4HC,
        };

        Debug.Log("[Build] Starting Linux server build...");
        var report = BuildPipeline.BuildPlayer(options);
        LogResult(report);

        if (Application.isBatchMode)
            EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
    }

    private static void LogResult(BuildReport report)
    {
        if (report.summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"[Build] SUCCESS! Size: {report.summary.totalSize / (1024*1024)} MB, Time: {report.summary.totalTime}");
        }
        else
        {
            Debug.LogError($"[Build] FAILED: {report.summary.result}");
            foreach (var step in report.steps)
            {
                foreach (var msg in step.messages)
                {
                    if (msg.type == LogType.Error)
                        Debug.LogError($"[Build] {msg.content}");
                }
            }
        }
    }
}
