#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

/// <summary>
/// Creates the Soulbinder NPC prefab with NetworkIdentity, CapsuleCollider,
/// and SoulbinderNPC component. Run via Empire2 > Create Soulbinder Prefab.
/// </summary>
public static class SoulbinderPrefabSetup
{
    private const string PrefabPath = "Assets/_Project/Prefabs/SoulbinderNPC.prefab";

    [MenuItem("Empire2/Create Soulbinder Prefab")]
    public static void Create()
    {
        var existing = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (existing != null)
        {
            Debug.Log("[SoulbinderPrefab] SoulbinderNPC.prefab already exists.");
            return;
        }

        var npc = new GameObject("SoulbinderNPC");

        npc.AddComponent<Mirror.NetworkIdentity>();

        var collider = npc.AddComponent<CapsuleCollider>();
        collider.height = 2f;
        collider.radius = 0.5f;
        collider.center = new Vector3(0f, 1f, 0f);

        npc.AddComponent<Empire2.NetworkBehaviours.SoulbinderNPC>();

        var dir = System.IO.Path.GetDirectoryName(PrefabPath);
        if (!System.IO.Directory.Exists(dir))
            System.IO.Directory.CreateDirectory(dir);

        PrefabUtility.SaveAsPrefabAsset(npc, PrefabPath);
        Object.DestroyImmediate(npc);

        Debug.Log($"[SoulbinderPrefab] Created SoulbinderNPC prefab at {PrefabPath}");
    }
}
#endif
