using UnityEngine;
using UnityEditor;
using kcp2k;
using UnityEditor.SceneManagement;
using Mirror;

public static class BootSceneSetup
{
    [MenuItem("Empire2/Setup Boot Scene")]
    public static void Setup()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Boot.unity");

        // Remove default camera and light if present
        foreach (var go in scene.GetRootGameObjects())
        {
            if (go.name == "Main Camera" || go.name == "Directional Light")
                Object.DestroyImmediate(go);
        }

        // Create NetworkManager object
        var nmObj = new GameObject("NetworkManager");

        // KCP Transport
        var kcp = nmObj.AddComponent<KcpTransport>();

        // GameNetworkManager
        var gnm = nmObj.AddComponent<Empire2.GameNetworkManager>();

        // Set transport on NetworkManager via serialized property
        // NetworkManager.transport is set via the component reference
        var so = new SerializedObject(gnm);
        so.FindProperty("transport").objectReferenceValue = kcp;

        // Set player prefab
        var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Player.prefab");
        so.FindProperty("playerPrefab").objectReferenceValue = playerPrefab;

        // Don't auto-create player (we do it manually after char select)
        so.FindProperty("autoCreatePlayer").boolValue = false;

        // Max connections
        so.FindProperty("maxConnections").intValue = 100;

        so.ApplyModifiedPropertiesWithoutUndo();

        // ServerAuthenticator
        var auth = nmObj.AddComponent<Empire2.Server.ServerAuthenticator>();

        // Link authenticator to network manager
        var so2 = new SerializedObject(gnm);
        so2.FindProperty("authenticator").objectReferenceValue = auth;
        so2.ApplyModifiedPropertiesWithoutUndo();

        // SpatialHashingInterestManagement
        var spatial = nmObj.AddComponent<SpatialHashingInterestManagement>();
        var so3 = new SerializedObject(spatial);
        so3.FindProperty("visRange").intValue = 100;
        so3.ApplyModifiedPropertiesWithoutUndo();

        // Add a simple camera for the boot scene
        var camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        camObj.AddComponent<Camera>();

        // Add a light
        var lightObj = new GameObject("Directional Light");
        var light = lightObj.AddComponent<Light>();
        light.type = LightType.Directional;
        lightObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        EditorSceneManager.SaveScene(scene);
        Debug.Log("[BootSceneSetup] Boot scene configured with NetworkManager, KCP, Auth, and SpatialHashing.");

        // Add all scenes to build settings
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/_Project/Scenes/Boot.unity", true),
            new EditorBuildSettingsScene("Assets/_Project/Scenes/Login.unity", true),
            new EditorBuildSettingsScene("Assets/_Project/Scenes/CharacterSelect.unity", true),
            new EditorBuildSettingsScene("Assets/_Project/Scenes/World.unity", true),
        };
        Debug.Log("[BootSceneSetup] Build settings updated with all 4 scenes.");
    }
}
