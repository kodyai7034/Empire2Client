#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

/// <summary>
/// Creates the PlayerCorpse prefab with NetworkIdentity, CapsuleCollider, and PlayerCorpse component.
/// Run via Empire2 > Create PlayerCorpse Prefab.
/// </summary>
public static class CorpsePrefabSetup
{
    private const string PrefabPath = "Assets/_Project/Prefabs/PlayerCorpse.prefab";

    [MenuItem("Empire2/Create PlayerCorpse Prefab")]
    public static void Create()
    {
        // Check if already exists
        var existing = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (existing != null)
        {
            Debug.Log("[CorpsePrefab] PlayerCorpse.prefab already exists. Delete it first to recreate.");
            return;
        }

        var corpse = new GameObject("PlayerCorpse");

        // Network identity (required for Mirror spawning)
        corpse.AddComponent<Mirror.NetworkIdentity>();

        // Collider for raycasting (targeting/interaction)
        var collider = corpse.AddComponent<CapsuleCollider>();
        collider.height = 0.5f;   // Low profile — corpse is lying down
        collider.radius = 0.5f;
        collider.center = new Vector3(0f, 0.25f, 0f);

        // Corpse component
        corpse.AddComponent<Empire2.NetworkBehaviours.PlayerCorpse>();

        // Save as prefab
        var dir = System.IO.Path.GetDirectoryName(PrefabPath);
        if (!System.IO.Directory.Exists(dir))
            System.IO.Directory.CreateDirectory(dir);

        PrefabUtility.SaveAsPrefabAsset(corpse, PrefabPath);
        Object.DestroyImmediate(corpse);

        Debug.Log($"[CorpsePrefab] Created PlayerCorpse prefab at {PrefabPath}");
    }
}
#endif
