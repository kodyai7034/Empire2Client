#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Empire2.ScriptableObjects;
using Empire2.NetworkBehaviours;
using Empire2.Shared.Data;

/// <summary>
/// One-click setup for a playable demo. Wires all missing components and creates NPCs.
/// Run via Empire2 > Wire Demo Scene.
///
/// What it does:
/// 1. Adds missing components to Player prefab (Inventory, Equipment, QuestTracker, Progression)
/// 2. Wires ItemDatabase and QuestDatabase to all components that need them
/// 3. Creates a Quest Giver NPC prefab
/// 4. Configures MobSpawner with 30+ spawn entries for all 18 mob types
/// 5. Ensures LootManager exists on the NetworkManager
/// 6. Registers Mob + NPC prefabs in NetworkManager spawnPrefabs
/// </summary>
public static class WireDemoScene
{
    private const string PlayerPrefabPath = "Assets/_Project/Prefabs/Player.prefab";
    private const string MobPrefabPath = "Assets/_Project/Prefabs/Mob.prefab";
    private const string NpcPrefabDir = "Assets/_Project/Prefabs/NPCs";
    private const string QuestGiverPrefabPath = "Assets/_Project/Prefabs/NPCs/QuestGiver.prefab";
    private const string ItemDbPath = "Assets/_Project/ScriptableObjects/Definitions/Config/ItemDatabase.asset";
    private const string QuestDbPath = "Assets/_Project/ScriptableObjects/Definitions/Config/QuestDatabase.asset";
    private const string RaceDbPath = "Assets/_Project/ScriptableObjects/Definitions/Config/RaceDatabase.asset";
    private const string ClassDbPath = "Assets/_Project/ScriptableObjects/Definitions/Config/ClassDatabase.asset";
    private const string RaceDefDir = "Assets/_Project/ScriptableObjects/Definitions/Races";
    private const string ClassDefDir = "Assets/_Project/ScriptableObjects/Definitions/Classes";
    private const string MobDefDir = "Assets/_Project/ScriptableObjects/Definitions/Mobs";

    [MenuItem("Empire2/Wire Demo Scene")]
    public static void WireDemo()
    {
        // Step 0: Ensure GameDatabases registry exists (replaces all per-component wiring)
        EnsureRaceDatabase();
        EnsureClassDatabase();
        CreateGameDatabases.Create();

        int steps = 0;

        // Step 1: Ensure Player prefab has all required components
        steps += WirePlayerPrefab();

        // Step 2: Create Quest Giver NPC prefab
        steps += CreateQuestGiverPrefab();

        // Step 3: Open Offline scene and configure
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Offline.unity");
        steps += WireOfflineScene();

        // Step 4: Save
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.Refresh();

        Debug.Log($"[WireDemo] Done! {steps} changes made. Open the Offline scene and press Play to test.");
    }

    // ── Step 1: Player Prefab ─────────────────────────────────────

    private static int WirePlayerPrefab()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
        if (prefab == null) { Debug.LogError("[WireDemo] Player prefab not found!"); return 0; }

        int changes = 0;

        // Add missing components (databases resolved via GameDatabases.Instance at runtime)
        changes += EnsureComponent<PlayerInventory>(prefab);
        changes += EnsureComponent<PlayerEquipment>(prefab);
        changes += EnsureComponent<PlayerProgression>(prefab);
        changes += EnsureComponent<QuestTracker>(prefab);
        changes += EnsureComponent<PlayerCrafting>(prefab);
        changes += EnsureComponent<PlayerFactionTracker>(prefab);
        changes += EnsureComponent<PlayerGroup>(prefab);

        PrefabUtility.SavePrefabAsset(prefab);
        Debug.Log($"[WireDemo] Player prefab: {changes} components added.");
        return changes;
    }

    // ── Step 2: Quest Giver NPC Prefab ────────────────────────────

    private static int CreateQuestGiverPrefab()
    {
        // Ensure directory
        if (!AssetDatabase.IsValidFolder(NpcPrefabDir))
            AssetDatabase.CreateFolder("Assets/_Project/Prefabs", "NPCs");

        // Check if prefab already exists
        var existing = AssetDatabase.LoadAssetAtPath<GameObject>(QuestGiverPrefabPath);
        if (existing != null)
        {
            Debug.Log("[WireDemo] QuestGiver prefab already exists.");
            return 0;
        }

        // Create new prefab
        var go = new GameObject("QuestGiver");

        // NetworkIdentity required for Mirror
        go.AddComponent<Mirror.NetworkIdentity>();

        // NpcQuestGiver component
        var giver = go.AddComponent<NpcQuestGiver>();

        // Capsule mesh for visibility
        var capsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        capsule.name = "Model";
        capsule.transform.SetParent(go.transform);
        capsule.transform.localPosition = Vector3.zero;
        // Gold color for quest giver
        var renderer = capsule.GetComponent<Renderer>();
        if (renderer != null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if (shader != null)
            {
                var mat = new Material(shader);
                mat.color = new Color(1f, 0.85f, 0.2f);
                renderer.sharedMaterial = mat;
                AssetDatabase.CreateAsset(mat, $"{NpcPrefabDir}/QuestGiverMaterial.mat");
            }
        }
        // Remove capsule collider from child (parent will have one)
        var childCollider = capsule.GetComponent<Collider>();
        if (childCollider != null) Object.DestroyImmediate(childCollider);

        // Add collider to root for targeting
        go.AddComponent<CapsuleCollider>();

        // Save as prefab
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, QuestGiverPrefabPath);
        Object.DestroyImmediate(go);

        // Wire NPC identity fields (databases resolved via GameDatabases.Instance at runtime)
        var giverComp = prefab.GetComponent<NpcQuestGiver>();
        var giverSo = new SerializedObject(giverComp);
        var npcIdProp = giverSo.FindProperty("npcId");
        if (npcIdProp != null) npcIdProp.stringValue = "starter_questgiver";
        var npcNameProp = giverSo.FindProperty("npcName");
        if (npcNameProp != null) npcNameProp.stringValue = "Guard Hamlin";
        giverSo.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SavePrefabAsset(prefab);
        Debug.Log("[WireDemo] Created QuestGiver prefab.");
        return 1;
    }

    // ── Step 3: Wire Offline Scene ────────────────────────────────

    private static int WireOfflineScene()
    {
        int changes = 0;

        // Find NetworkManager in scene
        var nm = Object.FindAnyObjectByType<Empire2.GameNetworkManager>();
        if (nm == null) { Debug.LogError("[WireDemo] GameNetworkManager not found in scene!"); return 0; }

        // Database wiring is handled by GameDatabases.Instance (no per-component wiring needed)

        // Ensure LootManager exists
        if (nm.GetComponent<LootManager>() == null)
        {
            nm.gameObject.AddComponent<LootManager>();
            changes++;
            Debug.Log("[WireDemo] Added LootManager to NetworkManager.");
        }

        // Ensure GroupManager exists
        if (nm.GetComponent<GroupManager>() == null)
        {
            nm.gameObject.AddComponent<GroupManager>();
            changes++;
            Debug.Log("[WireDemo] Added GroupManager to NetworkManager.");
        }

        // Register Mob prefab and QuestGiver prefab in spawnPrefabs
        var nmSo = new SerializedObject(nm);
        var spawnPrefabs = nmSo.FindProperty("spawnPrefabs");
        if (spawnPrefabs != null)
        {
            var mobPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(MobPrefabPath);
            var npcPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(QuestGiverPrefabPath);

            RegisterSpawnPrefab(spawnPrefabs, mobPrefab);
            RegisterSpawnPrefab(spawnPrefabs, npcPrefab);
            nmSo.ApplyModifiedPropertiesWithoutUndo();
            changes++;
        }

        // Find or create MobSpawner and configure spawn entries
        var spawner = Object.FindAnyObjectByType<Empire2.Server.MobSpawner>();
        if (spawner == null)
        {
            spawner = nm.gameObject.AddComponent<Empire2.Server.MobSpawner>();
            changes++;
        }

        // Wire mob prefab to spawner
        var mobPrefabObj = AssetDatabase.LoadAssetAtPath<GameObject>(MobPrefabPath);
        if (mobPrefabObj != null)
        {
            var spawnerSo = new SerializedObject(spawner);
            var mobPrefabProp = spawnerSo.FindProperty("mobPrefab");
            if (mobPrefabProp != null)
            {
                mobPrefabProp.objectReferenceValue = mobPrefabObj;
                spawnerSo.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        changes += ConfigureMobSpawner(spawner);

        // Place Quest Giver NPC in scene (near spawn)
        changes += PlaceQuestGiverInScene();

        EditorUtility.SetDirty(nm.gameObject);
        return changes;
    }

    // ── MobSpawner Configuration ──────────────────────────────────

    private static int ConfigureMobSpawner(Empire2.Server.MobSpawner spawner)
    {
        // Load all 18 mob definitions
        var mobDefs = new List<MobDefinition>();
        var guids = AssetDatabase.FindAssets("t:MobDefinition", new[] { MobDefDir });
        foreach (var guid in guids)
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var def = AssetDatabase.LoadAssetAtPath<MobDefinition>(path);
            if (def != null) mobDefs.Add(def);
        }

        if (mobDefs.Count == 0)
        {
            Debug.LogWarning("[WireDemo] No MobDefinitions found. Run 'Create Starter Mobs' first.");
            return 0;
        }

        // Generate spawn entries — spread mobs across the terrain
        // Terrain is roughly -100 to 100 on X/Z, Y=terrain height
        var entries = new List<SpawnEntry>();
        float baseY = 1f; // Slightly above terrain to avoid clipping

        // Level 1-2 mobs: near spawn (0,0) in a ring at radius 20-40
        AddSpawnsForMob(entries, FindMob(mobDefs, "Giant Rat"), baseY, 20f, 35f, 5);
        AddSpawnsForMob(entries, FindMob(mobDefs, "Giant Snake"), baseY, 25f, 40f, 4);
        AddSpawnsForMob(entries, FindMob(mobDefs, "Giant Spider"), baseY, 30f, 45f, 4);
        AddSpawnsForMob(entries, FindMob(mobDefs, "Will-O-Wisp"), baseY, 35f, 45f, 3);

        // Level 3-5 mobs: middle ring at radius 45-70
        AddSpawnsForMob(entries, FindMob(mobDefs, "Decayed Skeleton"), baseY, 45f, 60f, 4);
        AddSpawnsForMob(entries, FindMob(mobDefs, "Orc Pawn"), baseY, 50f, 65f, 4);
        AddSpawnsForMob(entries, FindMob(mobDefs, "Wolf"), baseY, 50f, 70f, 3);
        AddSpawnsForMob(entries, FindMob(mobDefs, "Gnoll Pup"), baseY, 55f, 70f, 3);

        // Level 6-8 mobs: outer ring at radius 70-100
        AddSpawnsForMob(entries, FindMob(mobDefs, "Gnoll Scout"), baseY, 70f, 90f, 3);
        AddSpawnsForMob(entries, FindMob(mobDefs, "Orc Warrior"), baseY, 75f, 90f, 3);
        AddSpawnsForMob(entries, FindMob(mobDefs, "Zombie"), baseY, 70f, 85f, 3);
        AddSpawnsForMob(entries, FindMob(mobDefs, "Skeleton Archer"), baseY, 75f, 90f, 2);
        AddSpawnsForMob(entries, FindMob(mobDefs, "Wild Boar"), baseY, 80f, 95f, 2);

        // Level 9-10 mobs: far ring at radius 90-120
        AddSpawnsForMob(entries, FindMob(mobDefs, "Orc Centurion"), baseY, 90f, 110f, 2);
        AddSpawnsForMob(entries, FindMob(mobDefs, "Gnoll Fangmaster"), baseY, 95f, 115f, 2);
        AddSpawnsForMob(entries, FindMob(mobDefs, "Skeleton Captain"), baseY, 100f, 115f, 2);
        AddSpawnsForMob(entries, FindMob(mobDefs, "Shadow Wolf"), baseY, 95f, 120f, 2);

        // Boss: single spawn far out
        AddSpawnsForMob(entries, FindMob(mobDefs, "Dragonide Boss"), baseY, 110f, 120f, 1);

        // Write to spawner via SerializedObject
        var so = new SerializedObject(spawner);
        var spawnEntriesProp = so.FindProperty("spawnEntries");
        if (spawnEntriesProp == null)
        {
            Debug.LogWarning("[WireDemo] spawnEntries field not found on MobSpawner.");
            return 0;
        }

        spawnEntriesProp.arraySize = entries.Count;
        for (int i = 0; i < entries.Count; i++)
        {
            var elem = spawnEntriesProp.GetArrayElementAtIndex(i);
            elem.FindPropertyRelative("definition").objectReferenceValue = entries[i].def;
            elem.FindPropertyRelative("position").vector3Value = entries[i].position;
            elem.FindPropertyRelative("rotationY").floatValue = entries[i].rotationY;
        }
        so.ApplyModifiedPropertiesWithoutUndo();

        Debug.Log($"[WireDemo] Configured MobSpawner with {entries.Count} spawn entries across 18 mob types.");
        return 1;
    }

    private struct SpawnEntry
    {
        public MobDefinition def;
        public Vector3 position;
        public float rotationY;
    }

    private static MobDefinition FindMob(List<MobDefinition> defs, string name)
    {
        foreach (var d in defs)
            if (d.mobName == name) return d;
        Debug.LogWarning($"[WireDemo] MobDefinition not found: {name}");
        return null;
    }

    private static void AddSpawnsForMob(List<SpawnEntry> entries, MobDefinition def, float y, float minRadius, float maxRadius, int count)
    {
        if (def == null) return;

        // Distribute evenly around the ring using golden angle
        float angleOffset = entries.Count * 137.5f; // golden angle offset for variety
        for (int i = 0; i < count; i++)
        {
            float angle = (angleOffset + i * (360f / count) + Random.Range(-15f, 15f)) * Mathf.Deg2Rad;
            float radius = Mathf.Lerp(minRadius, maxRadius, (float)i / Mathf.Max(1, count - 1));
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;

            entries.Add(new SpawnEntry
            {
                def = def,
                position = new Vector3(x, y, z),
                rotationY = Random.Range(0f, 360f)
            });
        }
    }

    // ── Place Quest Giver NPC ─────────────────────────────────────

    private static int PlaceQuestGiverInScene()
    {
        // Check if one already exists
        var existing = Object.FindAnyObjectByType<NpcQuestGiver>();
        if (existing != null)
        {
            Debug.Log("[WireDemo] QuestGiver NPC already in scene.");
            return 0;
        }

        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(QuestGiverPrefabPath);
        if (prefab == null)
        {
            Debug.LogWarning("[WireDemo] QuestGiver prefab not found.");
            return 0;
        }

        // Place near spawn point
        var npc = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        npc.name = "QuestGiver_GuardHamlin";
        npc.transform.position = new Vector3(5f, 1f, 5f); // Near origin spawn
        npc.transform.rotation = Quaternion.Euler(0f, 180f, 0f); // Face spawn

        Debug.Log("[WireDemo] Placed QuestGiver NPC at (5, 1, 5) near spawn.");
        return 1;
    }

    // ── Helpers ────────────────────────────────────────────────────

    private static int EnsureComponent<T>(GameObject prefab) where T : Component
    {
        if (prefab.GetComponent<T>() != null) return 0;
        prefab.AddComponent<T>();
        Debug.Log($"[WireDemo] Added {typeof(T).Name} to Player prefab.");
        return 1;
    }

    private static void RegisterSpawnPrefab(SerializedProperty spawnPrefabs, GameObject prefab)
    {
        if (prefab == null) return;

        // Check if already registered
        for (int i = 0; i < spawnPrefabs.arraySize; i++)
        {
            if (spawnPrefabs.GetArrayElementAtIndex(i).objectReferenceValue == prefab)
                return;
        }

        int idx = spawnPrefabs.arraySize;
        spawnPrefabs.InsertArrayElementAtIndex(idx);
        spawnPrefabs.GetArrayElementAtIndex(idx).objectReferenceValue = prefab;
    }

    // ── Database Asset Creation ───────────────────────────────────

    private static RaceDatabase EnsureRaceDatabase()
    {
        var db = AssetDatabase.LoadAssetAtPath<RaceDatabase>(RaceDbPath);
        if (db == null)
        {
            db = ScriptableObject.CreateInstance<RaceDatabase>();
            EnsureDir("Assets/_Project/ScriptableObjects/Definitions", "Config");
            AssetDatabase.CreateAsset(db, RaceDbPath);
            Debug.Log("[WireDemo] Created RaceDatabase asset.");
        }

        // Populate with all RaceDefinition assets
        var guids = AssetDatabase.FindAssets("t:RaceDefinition", new[] { RaceDefDir });
        var races = new List<RaceDefinition>();
        foreach (var guid in guids)
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var race = AssetDatabase.LoadAssetAtPath<RaceDefinition>(path);
            if (race != null) races.Add(race);
        }

        db.races = races.ToArray();
        EditorUtility.SetDirty(db);
        Debug.Log($"[WireDemo] RaceDatabase populated with {races.Count} races.");
        return db;
    }

    private static ClassDatabase EnsureClassDatabase()
    {
        var db = AssetDatabase.LoadAssetAtPath<ClassDatabase>(ClassDbPath);
        if (db == null)
        {
            db = ScriptableObject.CreateInstance<ClassDatabase>();
            EnsureDir("Assets/_Project/ScriptableObjects/Definitions", "Config");
            AssetDatabase.CreateAsset(db, ClassDbPath);
            Debug.Log("[WireDemo] Created ClassDatabase asset.");
        }

        // Populate with all ClassDefinition assets
        var guids = AssetDatabase.FindAssets("t:ClassDefinition", new[] { ClassDefDir });
        var classes = new List<ClassDefinition>();
        foreach (var guid in guids)
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var cls = AssetDatabase.LoadAssetAtPath<ClassDefinition>(path);
            if (cls != null) classes.Add(cls);
        }

        db.classes = classes.ToArray();
        EditorUtility.SetDirty(db);
        Debug.Log($"[WireDemo] ClassDatabase populated with {classes.Count} classes.");
        return db;
    }

    private static void EnsureDir(string parent, string folder)
    {
        string full = $"{parent}/{folder}";
        if (!AssetDatabase.IsValidFolder(full))
            AssetDatabase.CreateFolder(parent, folder);
    }
}
#endif
