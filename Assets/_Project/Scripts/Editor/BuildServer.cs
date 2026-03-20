using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class BuildServer
{
    [MenuItem("Empire2/Build Linux Server")]
    public static void Build()
    {
        var scenes = new[]
        {
            "Assets/_Project/Scenes/Boot.unity",
            "Assets/_Project/Scenes/Login.unity",
            "Assets/_Project/Scenes/CharacterSelect.unity",
            "Assets/_Project/Scenes/World.unity",
        };

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "Build/Linux/Empire2Server",
            target = BuildTarget.StandaloneLinux64,
            subtarget = (int)StandaloneBuildSubtarget.Server,
            options = BuildOptions.EnableHeadlessMode,
        };

        // Set scripting backend to Mono for Linux
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone, ScriptingImplementation.Mono2x);

        Debug.Log("[Build] Starting Linux server build...");
        var report = BuildPipeline.BuildPlayer(options);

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
