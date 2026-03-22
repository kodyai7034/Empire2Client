#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;

/// <summary>
/// Generates 5 starter QuestDefinition assets and populates QuestDatabase.
/// Run via Empire2 > Create Starter Quests. Idempotent.
/// </summary>
public static class CreateStarterQuests
{
    private const string QuestDir = "Assets/_Project/ScriptableObjects/Definitions/Quests";
    private const string ConfigDir = "Assets/_Project/ScriptableObjects/Definitions/Config";
    private const string NpcId = "starter_questgiver";

    // ── Quest Data ────────────────────────────────────────────────

    private struct QuestData
    {
        public int id;
        public string name, assetName, description;
        public int level;
        public QuestObjectiveData[] objectives;
        public int rewardXP, rewardGold;
        public int[] rewardItemIds;
        public int[] prerequisiteQuestIds;
    }

    private static QuestObjectiveData Kill(string mobName, int count, string desc)
        => new QuestObjectiveData
        {
            objectiveType = QuestObjectiveType.KillCount,
            targetId = mobName,
            requiredCount = count,
            description = desc
        };

    private static QuestObjectiveData Collect(int itemId, int count, string desc)
        => new QuestObjectiveData
        {
            objectiveType = QuestObjectiveType.CollectItem,
            targetId = itemId.ToString(),
            requiredCount = count,
            description = desc
        };

    private static readonly QuestData[] Quests = new QuestData[]
    {
        new QuestData
        {
            id = 0, name = "Rat Problem", assetName = "Quest_RatProblem", level = 1,
            description = "Giant rats have infested the area near town. Kill five of them to thin their numbers.",
            objectives = new[] { Kill("Giant Rat", 5, "Kill Giant Rats") },
            rewardXP = 100, rewardGold = 0,
            rewardItemIds = new[] { 28 }, // Minor HP Potion
            prerequisiteQuestIds = null
        },
        new QuestData
        {
            id = 1, name = "Spider Silk Collection", assetName = "Quest_SpiderSilkCollection", level = 2,
            description = "The tailor needs spider silk for repairs. Collect three bundles of silk from the giant spiders nearby.",
            objectives = new[] { Collect(34, 3, "Collect Spider Silk") },
            rewardXP = 150, rewardGold = 5,
            rewardItemIds = new[] { 9 }, // Tattered Cloth Robe
            prerequisiteQuestIds = new[] { 0 }
        },
        new QuestData
        {
            id = 2, name = "Skeleton Menace", assetName = "Quest_SkeletonMenace", level = 3,
            description = "Undead have been rising from the old burial grounds. Destroy four of the decayed skeletons.",
            objectives = new[] { Kill("Decayed Skeleton", 4, "Kill Decayed Skeletons") },
            rewardXP = 200, rewardGold = 10,
            rewardItemIds = new[] { 7 }, // Wooden Shield
            prerequisiteQuestIds = new[] { 1 }
        },
        new QuestData
        {
            id = 3, name = "Orc Scout Report", assetName = "Quest_OrcScoutReport", level = 4,
            description = "Orc scouts and their wolf companions have been spotted near the road. Eliminate three orc pawns and two wolves.",
            objectives = new[] { Kill("Orc Pawn", 3, "Kill Orc Pawns"), Kill("Wolf", 2, "Kill Wolves") },
            rewardXP = 275, rewardGold = 15,
            rewardItemIds = new[] { 14 }, // Cracked Leather Tunic
            prerequisiteQuestIds = new[] { 2 }
        },
        new QuestData
        {
            id = 4, name = "Gnoll Threat", assetName = "Quest_GnollThreat", level = 5,
            description = "A gnoll pup has been rallying others nearby. Slay it and bring back two gnoll ears as proof.",
            objectives = new[] { Kill("Gnoll Pup", 1, "Kill the Gnoll Pup"), Collect(39, 2, "Collect Gnoll Ears") },
            rewardXP = 350, rewardGold = 25,
            rewardItemIds = new[] { 5 }, // Bronze Spear
            prerequisiteQuestIds = new[] { 3 }
        },
    };

    // ── Menu Command ──────────────────────────────────────────────

    [MenuItem("Empire2/Create Starter Quests")]
    public static void Create()
    {
        EnsureDir("Assets/_Project/ScriptableObjects/Definitions", "Quests");
        EnsureDir("Assets/_Project/ScriptableObjects/Definitions", "Config");

        var questAssets = new QuestDefinition[Quests.Length];
        for (int i = 0; i < Quests.Length; i++)
            questAssets[i] = CreateQuestDefinition(Quests[i]);

        CreateOrUpdateQuestDatabase(questAssets);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"[CreateStarterQuests] Created {questAssets.Length} quests, QuestDatabase updated.");
    }

    // ── Quest Generation ──────────────────────────────────────────

    private static QuestDefinition CreateQuestDefinition(QuestData data)
    {
        string path = $"{QuestDir}/{data.assetName}.asset";
        var quest = AssetDatabase.LoadAssetAtPath<QuestDefinition>(path);
        if (quest == null)
        {
            quest = ScriptableObject.CreateInstance<QuestDefinition>();
            AssetDatabase.CreateAsset(quest, path);
        }

        quest.questId = data.id;
        quest.questName = data.name;
        quest.description = data.description;
        quest.objectives = data.objectives;
        quest.rewardXP = data.rewardXP;
        quest.rewardGold = data.rewardGold;
        quest.rewardItemIds = data.rewardItemIds;
        quest.requiredLevel = data.level;
        quest.prerequisiteQuestIds = data.prerequisiteQuestIds;
        quest.giverNpcId = NpcId;
        quest.turnInNpcId = NpcId;

        EditorUtility.SetDirty(quest);
        return quest;
    }

    // ── QuestDatabase ─────────────────────────────────────────────

    private static void CreateOrUpdateQuestDatabase(QuestDefinition[] quests)
    {
        string path = $"{ConfigDir}/QuestDatabase.asset";
        var db = AssetDatabase.LoadAssetAtPath<QuestDatabase>(path);
        if (db == null)
        {
            db = ScriptableObject.CreateInstance<QuestDatabase>();
            AssetDatabase.CreateAsset(db, path);
        }

        db.quests = quests;
        EditorUtility.SetDirty(db);
    }

    // ── Helpers ────────────────────────────────────────────────────

    private static void EnsureDir(string parent, string folder)
    {
        string full = $"{parent}/{folder}";
        if (!AssetDatabase.IsValidFolder(full))
            AssetDatabase.CreateFolder(parent, folder);
    }
}
#endif
