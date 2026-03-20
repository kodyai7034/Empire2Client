using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Mirror;

public static class RegisterMobPrefab
{
    [MenuItem("Empire2/Register Mob Prefab with NetworkManager")]
    public static void Register()
    {
        // NetworkManager lives in the Boot scene
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Boot.unity");

        var nm = Object.FindFirstObjectByType<NetworkManager>();
        if (nm == null)
        {
            // Try Login scene as fallback
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/Login.unity", OpenSceneMode.Additive);
            nm = Object.FindFirstObjectByType<NetworkManager>();
        }

        if (nm == null)
        {
            Debug.LogError("[RegisterMob] NetworkManager not found in any open scene.");
            return;
        }

        var mobPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Mob.prefab");
        if (mobPrefab == null)
        {
            Debug.LogError("[RegisterMob] Mob.prefab not found.");
            return;
        }

        // Check if already registered
        var so = new SerializedObject(nm);
        var spawnPrefabs = so.FindProperty("spawnPrefabs");

        for (int i = 0; i < spawnPrefabs.arraySize; i++)
        {
            if (spawnPrefabs.GetArrayElementAtIndex(i).objectReferenceValue == mobPrefab)
            {
                Debug.Log("[RegisterMob] Mob.prefab already registered.");
                return;
            }
        }

        spawnPrefabs.InsertArrayElementAtIndex(spawnPrefabs.arraySize);
        spawnPrefabs.GetArrayElementAtIndex(spawnPrefabs.arraySize - 1).objectReferenceValue = mobPrefab;
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();

        Debug.Log("[RegisterMob] Mob.prefab registered as spawnable prefab on NetworkManager.");
    }
}
