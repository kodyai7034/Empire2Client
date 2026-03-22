#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

/// <summary>
/// One-click master setup that runs ALL editor scripts in dependency order.
/// Rebuilds BOTH the Offline scene (lobby) and World scene (gameplay zone).
/// Safe to re-run — all sub-scripts are idempotent.
///
/// Run via Empire2 > MASTER SETUP (Run Everything)
///
/// See SCENES.md for the full scene architecture.
/// </summary>
public static class MasterSetup
{
    [MenuItem("Empire2/MASTER SETUP (Run Everything)")]
    public static void RunAll()
    {
        if (!EditorUtility.DisplayDialog(
            "Master Setup",
            "This will rebuild BOTH scenes and all assets:\n\n" +
            "OFFLINE SCENE: Services, campfire, login UI\n" +
            "WORLD SCENE: Terrain, mob spawner, weather\n" +
            "PREFABS: Player, Mob, PlayerCorpse, Soulbinder\n" +
            "ANIMATIONS: Import, in-place fix, controller\n\n" +
            "Proceed?",
            "Yes, Run Everything", "Cancel"))
        {
            return;
        }

        int steps = 0;
        var sw = System.Diagnostics.Stopwatch.StartNew();

        // ═══════════════════════════════════════════════════════════
        // PHASE 1: Core Databases & Assets
        // ═══════════════════════════════════════════════════════════
        EditorUtility.DisplayProgressBar("Master Setup", "Phase 1: Databases & prefabs...", 0.05f);
        RunStep("CreateGameDatabases", () => CreateGameDatabases.Create(), ref steps);
        RunStep("CorpsePrefabSetup", () => CorpsePrefabSetup.Create(), ref steps);
        RunStep("SoulbinderPrefabSetup", () => SoulbinderPrefabSetup.Create(), ref steps);

        // ═══════════════════════════════════════════════════════════
        // PHASE 2: Animations
        // ═══════════════════════════════════════════════════════════
        EditorUtility.DisplayProgressBar("Master Setup", "Phase 2: Animations...", 0.15f);
        RunStep("AnimationImportSetup", () => AnimationImportSetup.Setup(), ref steps);
        RunStep("MixamoInPlaceFixer", () => MixamoInPlaceFixer.Fix(), ref steps);

        // ═══════════════════════════════════════════════════════════
        // PHASE 3: Animator Controller + Weather Prefabs + Config
        // ═══════════════════════════════════════════════════════════
        EditorUtility.DisplayProgressBar("Master Setup", "Phase 3: Controller & config...", 0.25f);
        RunStep("SetupAnimatorController", () => SetupAllFeatures.SetupAnimatorController(), ref steps);
        RunStep("SetupWeatherPrefabs", () => SetupAllFeatures.SetupWeatherPrefabs(), ref steps);
        RunStep("WireAnimatorToGameConfig", () => SetupAllFeatures.WireAnimatorToGameConfig(), ref steps);
        RunStep("SetupClassModelOverrides", () => SetupClassModelOverrides.Setup(), ref steps);

        // ═══════════════════════════════════════════════════════════
        // PHASE 4: Offline Scene (lobby + services + campfire)
        // ═══════════════════════════════════════════════════════════
        EditorUtility.DisplayProgressBar("Master Setup", "Phase 4: Offline scene...", 0.40f);
        RunStep("CreateOfflineScene", () => CreateOfflineScene.Create(), ref steps);
        RunStep("SetupCampfireScene", () => SetupCampfireScene.Setup(), ref steps);

        // ═══════════════════════════════════════════════════════════
        // PHASE 5: World Scene (terrain + mobs + weather)
        // ═══════════════════════════════════════════════════════════
        EditorUtility.DisplayProgressBar("Master Setup", "Phase 5: World scene cleanup...", 0.50f);
        RunStep("CleanLegacyWorldUI", () => CleanLegacyWorldUI(), ref steps);

        EditorUtility.DisplayProgressBar("Master Setup", "Phase 5: World scene (terrain)...", 0.55f);
        RunStep("SetupTerrainSculpt", () => SetupTerrainSculpt.Setup(), ref steps);

        EditorUtility.DisplayProgressBar("Master Setup", "Phase 5: World scene (mobs)...", 0.65f);
        RunStep("WireMobSpawner", () => WireMobSpawner.Setup(), ref steps);

        EditorUtility.DisplayProgressBar("Master Setup", "Phase 5: World scene (weather)...", 0.70f);
        RunStep("SetupWeatherRenderer", () => SetupWeatherRenderer.Setup(), ref steps);

        // ═══════════════════════════════════════════════════════════
        // PHASE 6: Cross-Scene Wiring
        // ═══════════════════════════════════════════════════════════
        EditorUtility.DisplayProgressBar("Master Setup", "Phase 6: Cross-scene wiring...", 0.80f);
        RunStep("SetupSceneInterestManagement", () => SetupAllFeatures.SetupSceneInterestManagement(), ref steps);

        // ═══════════════════════════════════════════════════════════
        // PHASE 7: Save Everything
        // ═══════════════════════════════════════════════════════════
        EditorUtility.DisplayProgressBar("Master Setup", "Phase 7: Saving...", 0.90f);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        // Save whatever scene is currently active
        var currentScene = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene();
        if (currentScene.isDirty)
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(currentScene);

        // Also save the Offline scene if it's not the active one
        for (int i = 0; i < UnityEditor.SceneManagement.EditorSceneManager.sceneCount; i++)
        {
            var s = UnityEditor.SceneManagement.EditorSceneManager.GetSceneAt(i);
            if (s.isDirty)
                UnityEditor.SceneManagement.EditorSceneManager.SaveScene(s);
        }

        EditorUtility.ClearProgressBar();
        sw.Stop();

        Debug.Log($"[MasterSetup] ══════════════════════════════════════════");
        Debug.Log($"[MasterSetup] COMPLETE! {steps} steps executed in {sw.Elapsed.TotalSeconds:F1}s");
        Debug.Log($"[MasterSetup] ══════════════════════════════════════════");

        EditorUtility.DisplayDialog(
            "Master Setup Complete",
            $"{steps} setup steps executed in {sw.Elapsed.TotalSeconds:F1} seconds.\n\n" +
            "OFFLINE SCENE: Services, campfire, spawn prefabs\n" +
            "WORLD SCENE: Terrain, mobs, weather\n" +
            "PREFABS: All created/updated\n" +
            "ANIMATIONS: Configured + controller wired\n\n" +
            "Ready to Play or build.",
            "OK");
    }

    /// <summary>
    /// Removes legacy UI components from the World scene.
    /// All gameplay UI is created at runtime by GameplayUIManager — the World
    /// scene should only have terrain, mob spawner, weather. Legacy UI was
    /// added by WireCombatComponents which predates the GameplayUIManager pattern.
    /// </summary>
    private static void CleanLegacyWorldUI()
    {
        var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(
            "Assets/_Project/Scenes/World.unity");

        // Remove any "UI Canvas" object in the World scene (legacy from WireCombatComponents)
        var uiCanvas = GameObject.Find("UI Canvas");
        if (uiCanvas != null)
        {
            Object.DestroyImmediate(uiCanvas);
            Debug.Log("[MasterSetup] Removed legacy UI Canvas from World scene.");
        }

        // Remove any standalone UIManager, ChatWindowManager, CombatLogBridge, HUDPanel
        // that might be on other objects
        foreach (var obj in Object.FindObjectsByType<Empire2.Client.UI.Core.UIManager>(FindObjectsSortMode.None))
            Object.DestroyImmediate(obj);
        foreach (var obj in Object.FindObjectsByType<Empire2.Client.UI.Chat.ChatWindowManager>(FindObjectsSortMode.None))
            Object.DestroyImmediate(obj);
        // CombatLogBridge deleted (Constitution XIV) — no cleanup needed
        foreach (var obj in Object.FindObjectsByType<Empire2.Client.UI.Chat.ChatWindowPanel>(FindObjectsSortMode.None))
            Object.DestroyImmediate(obj.gameObject);
        foreach (var obj in Object.FindObjectsByType<Empire2.Client.UI.Panels.HUDPanel>(FindObjectsSortMode.None))
            Object.DestroyImmediate(obj.gameObject);

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);
    }

    private static void RunStep(string name, System.Action action, ref int steps)
    {
        try
        {
            Debug.Log($"[MasterSetup] Running: {name}...");
            action();
            steps++;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[MasterSetup] FAILED: {name} — {e.Message}\n{e.StackTrace}");
        }
    }

    private static void RunStep(string name, System.Func<int> action, ref int steps)
    {
        try
        {
            Debug.Log($"[MasterSetup] Running: {name}...");
            action();
            steps++;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[MasterSetup] FAILED: {name} — {e.Message}\n{e.StackTrace}");
        }
    }
}
#endif
