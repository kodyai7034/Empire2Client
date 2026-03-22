#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;
using Empire2.NetworkBehaviours;

/// <summary>
/// Generates all 18 starter zone MobDefinition ScriptableObjects and wires creature
/// model prefabs to the Mob prefab's MobIdentity.modelPrefabs array.
/// Run via Empire2 > Create Starter Mobs. Idempotent — safe to re-run.
/// </summary>
public static class CreateStarterMobs
{
    private const string MobAssetDir = "Assets/_Project/ScriptableObjects/Definitions/Mobs";
    private const string MobPrefabPath = "Assets/_Project/Prefabs/Mob.prefab";
    private const string CreatureRoot = "Assets/HEROIC FANTASY CREATURES FULL PACK VOL 1";

    // ── Mob Data ──────────────────────────────────────────────────

    private struct MobData
    {
        public string name;
        public int level;
        public int str, sta, agi, dex, intel, wis, cha;
        public int baseHP;
        public float hpPerLevel;
        public int baseMana;
        public float manaPerLevel;
        public float attackSpeed;
        public float aggroRange;
        public float respawnDelay;
        public string prefabSubPath; // relative to CreatureRoot
        public bool isBoss;
    }

    private static readonly MobData[] Mobs = new MobData[]
    {
        // Level 1-2: Starter creatures
        new MobData { name = "Giant Rat",         level = 1,  str = 20, sta = 20, agi = 25, dex = 20, intel = 13, wis = 13, cha = 10, baseHP = 35,  hpPerLevel = 10, attackSpeed = 2.5f, aggroRange = 10f, respawnDelay = 30f,  prefabSubPath = "Fantasy Animals Pack/Giant Rat/Prefabs/GiantRat_PBR.prefab" },
        new MobData { name = "Giant Snake",       level = 1,  str = 22, sta = 18, agi = 28, dex = 22, intel = 13, wis = 13, cha = 10, baseHP = 40,  hpPerLevel = 10, attackSpeed = 2.0f, aggroRange = 10f, respawnDelay = 30f,  prefabSubPath = "Fantasy Animals Pack/Giant Viper/Prefabs/GiantViper_PBR.prefab" },
        new MobData { name = "Giant Spider",      level = 2,  str = 28, sta = 25, agi = 30, dex = 25, intel = 16, wis = 13, cha = 10, baseHP = 55,  hpPerLevel = 12, attackSpeed = 2.5f, aggroRange = 12f, respawnDelay = 30f,  prefabSubPath = "Fantasy Animals Pack/Darkness Spider/Prefabs/DarknessSpider_PBR.prefab" },
        new MobData { name = "Will-O-Wisp",       level = 2,  str = 18, sta = 22, agi = 20, dex = 18, intel = 25, wis = 22, cha = 16, baseHP = 45,  hpPerLevel = 10, baseMana = 100, manaPerLevel = 10, attackSpeed = 3.0f, aggroRange = 15f, respawnDelay = 30f, prefabSubPath = "Demonic Creatures Pack/Evil Watcher/Prefabs/EvilWatcher.prefab" },

        // Level 3-5: Mid-starter
        new MobData { name = "Decayed Skeleton",  level = 3,  str = 32, sta = 30, agi = 25, dex = 25, intel = 13, wis = 13, cha = 10, baseHP = 70,  hpPerLevel = 14, attackSpeed = 2.5f, aggroRange = 12f, respawnDelay = 30f,  prefabSubPath = "Living Dead Pack/Undead/Prefabs/Undead_PBR.prefab" },
        new MobData { name = "Orc Pawn",          level = 4,  str = 38, sta = 35, agi = 30, dex = 28, intel = 16, wis = 16, cha = 13, baseHP = 90,  hpPerLevel = 16, attackSpeed = 2.5f, aggroRange = 15f, respawnDelay = 30f,  prefabSubPath = "Must Have Fantasy Villains Pack/Orc/Prefabs/Orc_PBR.prefab" },
        new MobData { name = "Wolf",              level = 4,  str = 35, sta = 32, agi = 40, dex = 35, intel = 13, wis = 16, cha = 10, baseHP = 80,  hpPerLevel = 14, attackSpeed = 2.0f, aggroRange = 18f, respawnDelay = 30f,  prefabSubPath = "Fantasy Animals Pack/Fantasy Wolf/Prefabs/M_FantasyWolf_PBR.prefab" },
        new MobData { name = "Gnoll Pup",         level = 5,  str = 40, sta = 38, agi = 35, dex = 30, intel = 19, wis = 16, cha = 13, baseHP = 110, hpPerLevel = 18, attackSpeed = 2.5f, aggroRange = 12f, respawnDelay = 30f,  prefabSubPath = "Must Have Fantasy Villains Pack/Kobold/Prefabs/Kobold_PBR.prefab" },

        // Level 6-8: Intermediate
        new MobData { name = "Gnoll Scout",       level = 6,  str = 48, sta = 42, agi = 42, dex = 38, intel = 22, wis = 19, cha = 16, baseHP = 140, hpPerLevel = 20, attackSpeed = 2.0f, aggroRange = 18f, respawnDelay = 30f,  prefabSubPath = "Must Have Fantasy Villains Pack/Goblin/Prefabs/Goblin_PBR.prefab" },
        new MobData { name = "Orc Warrior",       level = 6,  str = 50, sta = 45, agi = 35, dex = 32, intel = 19, wis = 16, cha = 13, baseHP = 150, hpPerLevel = 22, attackSpeed = 2.5f, aggroRange = 15f, respawnDelay = 30f,  prefabSubPath = "Must Have Fantasy Villains Pack/Hobgoblin/Prefabs/Hobgoblin_PBR.prefab" },
        new MobData { name = "Zombie",            level = 7,  str = 45, sta = 50, agi = 20, dex = 20, intel = 16, wis = 13, cha = 10, baseHP = 180, hpPerLevel = 24, attackSpeed = 3.0f, aggroRange = 10f, respawnDelay = 30f,  prefabSubPath = "Living Dead Pack/Ghoul/Prefabs/Ghoul_PBR.prefab" },
        new MobData { name = "Skeleton Archer",   level = 7,  str = 40, sta = 38, agi = 45, dex = 48, intel = 22, wis = 19, cha = 13, baseHP = 130, hpPerLevel = 18, attackSpeed = 2.0f, aggroRange = 20f, respawnDelay = 30f,  prefabSubPath = "Living Dead Pack/Skeleton Knight/Prefabs/SkeletonKnight_PBR.prefab" },
        new MobData { name = "Wild Boar",         level = 8,  str = 55, sta = 52, agi = 35, dex = 30, intel = 13, wis = 16, cha = 10, baseHP = 200, hpPerLevel = 26, attackSpeed = 2.5f, aggroRange = 12f, respawnDelay = 30f,  prefabSubPath = "Must Have Fantasy Villains Pack/Troll/Prefabs/Troll_PBR.prefab" },

        // Level 9-10: Advanced + Boss
        new MobData { name = "Orc Centurion",     level = 9,  str = 62, sta = 58, agi = 40, dex = 38, intel = 22, wis = 19, cha = 16, baseHP = 250, hpPerLevel = 30, attackSpeed = 2.5f, aggroRange = 18f, respawnDelay = 30f,  prefabSubPath = "Must Have Fantasy Villains Pack/Ogre/Prefabs/FatOgre_PBR.prefab" },
        new MobData { name = "Gnoll Fangmaster",  level = 9,  str = 60, sta = 55, agi = 48, dex = 42, intel = 25, wis = 22, cha = 16, baseHP = 240, hpPerLevel = 28, attackSpeed = 2.0f, aggroRange = 20f, respawnDelay = 30f,  prefabSubPath = "Must Have Fantasy Villains Pack/Cyclops/Prefabs/Cyclops_PBR.prefab" },
        new MobData { name = "Skeleton Captain",  level = 10, str = 65, sta = 60, agi = 45, dex = 45, intel = 28, wis = 25, cha = 19, baseHP = 280, hpPerLevel = 32, attackSpeed = 2.5f, aggroRange = 15f, respawnDelay = 30f,  prefabSubPath = "Living Dead Pack/Mummy/Prefabs/Mummy_PBR.prefab" },
        new MobData { name = "Shadow Wolf",       level = 10, str = 68, sta = 55, agi = 60, dex = 55, intel = 22, wis = 22, cha = 13, baseHP = 260, hpPerLevel = 28, attackSpeed = 1.8f, aggroRange = 25f, respawnDelay = 30f,  prefabSubPath = "Mythological Creatures Pack/Werewolf/Prefabs/Werewolf_PBR.prefab" },
        new MobData { name = "Dragonide Boss",    level = 10, str = 98, sta = 90, agi = 50, dex = 45, intel = 35, wis = 30, cha = 22, baseHP = 560, hpPerLevel = 50, attackSpeed = 1.5f, aggroRange = 30f, respawnDelay = 120f, prefabSubPath = "Fantasy Lizards Pack/Dragonide/Prefabs/Dragonide_PBR.prefab", isBoss = true },
    };

    // ── Menu Command ──────────────────────────────────────────────

    [MenuItem("Empire2/Create Starter Mobs")]
    public static void Create()
    {
        // Ensure output directory exists
        if (!AssetDatabase.IsValidFolder(MobAssetDir))
        {
            string parent = System.IO.Path.GetDirectoryName(MobAssetDir).Replace("\\", "/");
            AssetDatabase.CreateFolder(parent, "Mobs");
        }

        // Delete old placeholder mob definitions
        DeleteOldMobDefinitions();

        // Generate all 18 MobDefinitions
        int created = 0;
        for (int i = 0; i < Mobs.Length; i++)
        {
            CreateMobDefinition(Mobs[i], i);
            created++;
        }

        // Update Mob prefab with creature model references
        int modelCount = UpdateMobPrefabModels();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"[CreateStarterMobs] Created {created} MobDefinitions, updated Mob prefab with {modelCount} models.");
    }

    // ── Create/Update a MobDefinition Asset ───────────────────────

    private static void CreateMobDefinition(MobData data, int modelIndex)
    {
        string assetName = data.name.Replace(" ", "").Replace("-", "").Replace("'", "");
        string assetPath = $"{MobAssetDir}/{assetName}.asset";

        // Load existing or create new
        var mob = AssetDatabase.LoadAssetAtPath<MobDefinition>(assetPath);
        if (mob == null)
        {
            mob = ScriptableObject.CreateInstance<MobDefinition>();
            AssetDatabase.CreateAsset(mob, assetPath);
        }

        // Populate all fields
        mob.mobName = data.name;
        mob.level = data.level;
        mob.raceType = RaceType.Human;
        mob.classType = ClassType.Warrior;

        mob.baseStats = new CharacterStats();
        mob.baseStats.SetStat(StatType.Strength, data.str);
        mob.baseStats.SetStat(StatType.Stamina, data.sta);
        mob.baseStats.SetStat(StatType.Agility, data.agi);
        mob.baseStats.SetStat(StatType.Dexterity, data.dex);
        mob.baseStats.SetStat(StatType.Intelligence, data.intel);
        mob.baseStats.SetStat(StatType.Wisdom, data.wis);
        mob.baseStats.SetStat(StatType.Charisma, data.cha);

        mob.baseHP = data.baseHP;
        mob.hpPerLevel = data.hpPerLevel;
        mob.baseMana = data.baseMana;
        mob.manaPerLevel = data.manaPerLevel;
        mob.baseEndurance = 100;
        mob.endurancePerLevel = 5f;

        mob.attackSpeed = data.attackSpeed;
        mob.aggroRange = data.aggroRange;
        mob.meleeRange = 3f;
        mob.respawnDelay = data.respawnDelay;

        mob.modelIndex = modelIndex;
        mob.factionId = 0;
        mob.factionHit = 10;
        mob.lootTable = null; // Will be wired when items are created (Priority 3)

        EditorUtility.SetDirty(mob);
    }

    // ── Update Mob Prefab Model Array ─────────────────────────────

    private static int UpdateMobPrefabModels()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(MobPrefabPath);
        if (prefab == null)
        {
            Debug.LogWarning($"[CreateStarterMobs] Mob prefab not found at {MobPrefabPath}");
            return 0;
        }

        var identity = prefab.GetComponent<MobIdentity>();
        if (identity == null)
        {
            Debug.LogWarning("[CreateStarterMobs] MobIdentity component not found on Mob prefab.");
            return 0;
        }

        // Use SerializedObject to modify the prefab's private serialized field
        var so = new SerializedObject(identity);
        var modelPrefabsProp = so.FindProperty("modelPrefabs");

        if (modelPrefabsProp == null)
        {
            Debug.LogWarning("[CreateStarterMobs] modelPrefabs field not found on MobIdentity.");
            return 0;
        }

        modelPrefabsProp.arraySize = Mobs.Length;
        int loaded = 0;

        for (int i = 0; i < Mobs.Length; i++)
        {
            string fullPath = $"{CreatureRoot}/{Mobs[i].prefabSubPath}";
            var creaturePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(fullPath);

            if (creaturePrefab == null)
            {
                Debug.LogWarning($"[CreateStarterMobs] Creature prefab not found: {fullPath}");
            }
            else
            {
                loaded++;
            }

            modelPrefabsProp.GetArrayElementAtIndex(i).objectReferenceValue = creaturePrefab;
        }

        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(prefab);
        PrefabUtility.SavePrefabAsset(prefab);

        return loaded;
    }

    // ── Cleanup Old Definitions ───────────────────────────────────

    private static void DeleteOldMobDefinitions()
    {
        string[] oldAssets = { "ForestSpider", "OrcShaman", "SkeletonWarrior" };
        foreach (string name in oldAssets)
        {
            string path = $"{MobAssetDir}/{name}.asset";
            if (AssetDatabase.LoadAssetAtPath<MobDefinition>(path) != null)
            {
                AssetDatabase.DeleteAsset(path);
                Debug.Log($"[CreateStarterMobs] Deleted old mob definition: {name}");
            }
        }
    }
}
#endif
