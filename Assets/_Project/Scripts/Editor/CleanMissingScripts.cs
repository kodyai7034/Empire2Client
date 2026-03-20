using UnityEngine;
using UnityEditor;

public static class CleanMissingScripts
{
    [MenuItem("Empire2/Clean Missing Scripts from Player Prefab")]
    public static void Clean()
    {
        var path = "Assets/_Project/Prefabs/Player.prefab";
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null)
        {
            Debug.LogError("[CleanScripts] Player.prefab not found.");
            return;
        }

        int removed = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(prefab);
        if (removed > 0)
        {
            EditorUtility.SetDirty(prefab);
            AssetDatabase.SaveAssets();
            Debug.Log($"[CleanScripts] Removed {removed} missing script(s) from Player.prefab");
        }
        else
        {
            Debug.Log("[CleanScripts] No missing scripts found on Player.prefab");
        }
    }
}
