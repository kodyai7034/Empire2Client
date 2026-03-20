using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Mirror;

public static class Phase4Setup
{
    [MenuItem("Empire2/Phase 4 Setup")]
    public static void Setup()
    {
        UpdatePlayerPrefab();
        SetupBootScene();
        SetupWorldScene();
        AssetDatabase.SaveAssets();
        Debug.Log("[Phase4] Setup complete!");
    }

    static void UpdatePlayerPrefab()
    {
        var path = "Assets/_Project/Prefabs/Player.prefab";
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null) { Debug.LogError("Player.prefab not found"); return; }

        // Open prefab for editing
        var root = PrefabUtility.LoadPrefabContents(path);

        // Add PlayerNameplate if not present
        if (root.GetComponent<Empire2.NetworkBehaviours.PlayerNameplate>() == null)
        {
            root.AddComponent<Empire2.NetworkBehaviours.PlayerNameplate>();
            Debug.Log("[Phase4] Added PlayerNameplate to Player.prefab");
        }

        // Add Animator if not present
        var animator = root.GetComponent<Animator>();
        if (animator == null)
        {
            animator = root.AddComponent<Animator>();
            Debug.Log("[Phase4] Added Animator to Player.prefab");
        }

        // Set animator controller
        var controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
            "Assets/_Project/Art/Animations/CharacterAnimator.controller");
        if (controller != null)
            animator.runtimeAnimatorController = controller;

        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
        Debug.Log("[Phase4] Player.prefab updated");
    }

    static void SetupBootScene()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Boot.unity");

        // SceneFlowManager removed — replaced by ClientStateManager in Offline scene

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void SetupWorldScene()
    {
        // Chat setup is now handled by WireModularUI.Setup()
        // This method is kept for any future World scene wiring needs
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/World.unity");
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }
}
