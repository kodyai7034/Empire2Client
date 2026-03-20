using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

/// <summary>
/// Adds all Phase 5 combat components to the Player.prefab and World scene.
/// Run via Empire2 > Wire Combat Components
/// </summary>
public static class WireCombatComponents
{
    [MenuItem("Empire2/Wire Combat Components")]
    public static void Setup()
    {
        WirePlayerPrefab();
        WireWorldScene();
        Debug.Log("[WireCombat] All combat components wired.");
    }

    static void WirePlayerPrefab()
    {
        var path = "Assets/_Project/Prefabs/Player.prefab";

        // Instantiate in scene, modify, save back — more reliable than LoadPrefabContents in batch mode
        var prefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefabAsset);

        bool changed = false;
        changed |= EnsureComponent<Empire2.NetworkBehaviours.PlayerCharacter>(instance);
        changed |= EnsureComponent<Empire2.NetworkBehaviours.PlayerResources>(instance);
        changed |= EnsureComponent<Empire2.NetworkBehaviours.PlayerModel>(instance);
        changed |= EnsureComponent<Empire2.NetworkBehaviours.PlayerMovement>(instance);
        changed |= EnsureComponent<Empire2.NetworkBehaviours.PlayerTargeting>(instance);
        changed |= EnsureComponent<Empire2.NetworkBehaviours.PlayerCombat>(instance);
        changed |= EnsureComponent<Empire2.NetworkBehaviours.PlayerProgression>(instance);
        changed |= EnsureComponent<Empire2.NetworkBehaviours.EntityStateMachine>(instance);
        changed |= EnsureComponent<Empire2.NetworkBehaviours.PlayerNameplate>(instance);

        if (changed)
            PrefabUtility.ApplyPrefabInstance(instance, InteractionMode.AutomatedAction);

        Object.DestroyImmediate(instance);

        // Force asset database save
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[WireCombat] Player.prefab updated with all combat components.");
    }

    static void WireWorldScene()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/World.unity");

        // Find or create UI Canvas for CombatLogBridge
        var uiCanvas = GameObject.Find("UI Canvas");
        if (uiCanvas != null)
        {
            if (uiCanvas.GetComponent<Empire2.Client.UI.Chat.CombatLogBridge>() == null)
            {
                uiCanvas.AddComponent<Empire2.Client.UI.Chat.CombatLogBridge>();
                Debug.Log("[WireCombat] Added CombatLogBridge to UI Canvas.");
            }

            // Ensure ChatWindowManager is present
            if (uiCanvas.GetComponent<Empire2.Client.UI.Chat.ChatWindowManager>() == null)
            {
                uiCanvas.AddComponent<Empire2.Client.UI.Chat.ChatWindowManager>();
                Debug.Log("[WireCombat] Added ChatWindowManager to UI Canvas.");
            }
        }
        else
        {
            Debug.LogWarning("[WireCombat] UI Canvas not found in World scene. Run Wire Modular UI first.");
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static bool EnsureComponent<T>(GameObject obj) where T : Component
    {
        var comp = obj.GetComponent<T>();
        if (comp == null)
        {
            obj.AddComponent<T>();
            Debug.Log($"[WireCombat] Added {typeof(T).Name} to Player.prefab");
            return true;
        }
        return false;
    }
}
