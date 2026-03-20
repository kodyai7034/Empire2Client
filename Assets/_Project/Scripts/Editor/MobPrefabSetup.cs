using UnityEngine;
using UnityEditor;
using UnityEngine.AI;

/// <summary>
/// Creates a single Mob.prefab with the modelPrefabs array wired to Polytope character models.
/// The server sets a SyncVar modelIndex per mob. The client reads it and spawns the correct model.
/// Same pattern as PlayerModel for players.
/// </summary>
public static class MobPrefabSetup
{
    // Model prefab paths — index matches MobDefinition.modelIndex
    // 0 = Goblin, 1 = Orc, 2 = Undead
    private static readonly string[] ModelPaths =
    {
        "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Male_Goblin_01.prefab",
        "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Male_Orc_01.prefab",
        "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Undead_01.prefab",
    };

    [MenuItem("Empire2/Create Mob Prefab")]
    public static void Setup()
    {
        var path = "Assets/_Project/Prefabs/Mob.prefab";

        var mob = new GameObject("Mob");

        // Collider for targeting raycast
        var collider = mob.AddComponent<CapsuleCollider>();
        collider.height = 2f;
        collider.center = new Vector3(0f, 1f, 0f);
        collider.radius = 0.5f;

        // Network
        mob.AddComponent<Mirror.NetworkIdentity>();

        // Mob components: Identity → Resources → Controller (AI+Combat)
        mob.AddComponent<Empire2.NetworkBehaviours.MobIdentity>();
        mob.AddComponent<Empire2.NetworkBehaviours.MobResources>();
        mob.AddComponent<Empire2.NetworkBehaviours.MobController>();

        // NavMesh pathfinding
        var agent = mob.AddComponent<NavMeshAgent>();
        agent.speed = 3.5f;
        agent.angularSpeed = 360f;
        agent.stoppingDistance = 2.5f;
        agent.radius = 0.5f;
        agent.height = 2f;

        // Save prefab first so we can wire serialized fields
        PrefabUtility.SaveAsPrefabAsset(mob, path);
        Object.DestroyImmediate(mob);

        // Load and wire the modelPrefabs array
        var prefabRoot = PrefabUtility.LoadPrefabContents(path);
        var mobIdentity = prefabRoot.GetComponent<Empire2.NetworkBehaviours.MobIdentity>();

        var so = new SerializedObject(mobIdentity);
        var modelsArray = so.FindProperty("modelPrefabs");
        modelsArray.arraySize = ModelPaths.Length;

        for (int i = 0; i < ModelPaths.Length; i++)
        {
            var modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPaths[i]);
            modelsArray.GetArrayElementAtIndex(i).objectReferenceValue = modelAsset;
            if (modelAsset == null)
                Debug.LogWarning($"[MobPrefab] Model not found at index {i}: {ModelPaths[i]}");
            else
                Debug.Log($"[MobPrefab] Wired model index {i}: {modelAsset.name}");
        }

        so.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(prefabRoot, path);
        PrefabUtility.UnloadPrefabContents(prefabRoot);

        // Force Mirror to compute and persist the assetId.
        // When prefabs are created via script, OnValidate() never runs, so _assetId stays 0.
        // Reading identity.assetId in the editor triggers lazy computation from the GUID.
        // SetDirty + SaveAssets persists it to disk so it works in builds too.
        var savedPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        var savedNI = savedPrefab.GetComponent<Mirror.NetworkIdentity>();
        uint computedId = savedNI.assetId; // Triggers editor-only SetupIDs()
        EditorUtility.SetDirty(savedNI);
        AssetDatabase.SaveAssets();

        Debug.Log($"[MobPrefab] assetId={computedId} persisted for Mob.prefab");
        Debug.Log($"[MobPrefab] Created Mob.prefab with {ModelPaths.Length} model prefabs wired.");
    }
}
