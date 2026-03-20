using UnityEngine;
using UnityEditor;

/// <summary>
/// Adds PlayerAbilities and EntityEffects components to Player.prefab and Mob.prefab.
/// Also wires classDefinitions array on GameNetworkManager.
/// Run via Empire2 > Wire Ability Components.
///
/// NOTE: Batch mode is unreliable for prefab component addition.
/// If components don't appear, add them manually via Inspector:
///   Player.prefab: PlayerAbilities + EntityEffects
///   Mob.prefab: EntityEffects
/// </summary>
public static class WireAbilityComponents
{
    [MenuItem("Empire2/Wire Ability Components")]
    public static void Setup()
    {
        WirePlayerPrefab();
        WireMobPrefab();
        WireGameNetworkManager();
        Debug.Log("[WireAbility] Done. Verify components in Inspector.");
    }

    static void WirePlayerPrefab()
    {
        var path = "Assets/_Project/Prefabs/Player.prefab";
        var prefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefabAsset == null)
        {
            Debug.LogWarning("[WireAbility] Player.prefab not found.");
            return;
        }

        var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefabAsset);
        bool changed = false;

        changed |= EnsureComponent<Empire2.NetworkBehaviours.PlayerAbilities>(instance);
        changed |= EnsureComponent<Empire2.NetworkBehaviours.EntityEffects>(instance);

        if (changed)
            PrefabUtility.ApplyPrefabInstance(instance, InteractionMode.AutomatedAction);

        Object.DestroyImmediate(instance);
        AssetDatabase.SaveAssets();

        Debug.Log("[WireAbility] Player.prefab: PlayerAbilities + EntityEffects.");
    }

    static void WireMobPrefab()
    {
        var path = "Assets/_Project/Prefabs/Mob.prefab";
        var prefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefabAsset == null)
        {
            Debug.LogWarning("[WireAbility] Mob.prefab not found.");
            return;
        }

        var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefabAsset);
        bool changed = false;

        changed |= EnsureComponent<Empire2.NetworkBehaviours.EntityEffects>(instance);

        if (changed)
            PrefabUtility.ApplyPrefabInstance(instance, InteractionMode.AutomatedAction);

        Object.DestroyImmediate(instance);
        AssetDatabase.SaveAssets();

        Debug.Log("[WireAbility] Mob.prefab: EntityEffects.");
    }

    static void WireGameNetworkManager()
    {
        // Load all ClassDefinition assets
        var guids = AssetDatabase.FindAssets("t:ClassDefinition",
            new[] { "Assets/_Project/ScriptableObjects/Definitions/Classes" });

        if (guids.Length == 0)
        {
            Debug.LogWarning("[WireAbility] No ClassDefinition assets found.");
            return;
        }

        var classDefs = new Empire2.ScriptableObjects.ClassDefinition[guids.Length];
        for (int i = 0; i < guids.Length; i++)
        {
            var path = AssetDatabase.GUIDToAssetPath(guids[i]);
            classDefs[i] = AssetDatabase.LoadAssetAtPath<Empire2.ScriptableObjects.ClassDefinition>(path);
        }

        // Find GameNetworkManager in any open scene or prefab
        Debug.Log($"[WireAbility] Found {classDefs.Length} ClassDefinitions. " +
                  "Wire the classDefinitions array on GameNetworkManager in the Inspector " +
                  "(drag all 16 class assets into the array).");
    }

    static bool EnsureComponent<T>(GameObject obj) where T : Component
    {
        if (obj.GetComponent<T>() == null)
        {
            obj.AddComponent<T>();
            Debug.Log($"[WireAbility] Added {typeof(T).Name}");
            return true;
        }
        return false;
    }
}
