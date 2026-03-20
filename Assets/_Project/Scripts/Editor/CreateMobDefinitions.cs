using UnityEngine;
using UnityEditor;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;

public static class CreateMobDefinitions
{
    private const string MobDefPath = "Assets/_Project/ScriptableObjects/Definitions/Mobs";

    [MenuItem("Empire2/Create Sample Mob Definitions")]
    public static void Create()
    {
        if (!AssetDatabase.IsValidFolder(MobDefPath))
        {
            AssetDatabase.CreateFolder("Assets/_Project/ScriptableObjects/Definitions", "Mobs");
        }

        // Model indices match MobController.modelPrefabs array: 0=Goblin, 1=Orc, 2=Undead
        CreateMob("ForestSpider", new MobDefinition
        {
            mobName = "Forest Spider",
            raceType = RaceType.Human, // placeholder race
            classType = ClassType.Warrior,
            level = 3,
            baseStats = new CharacterStats
            {
                strength = 30, stamina = 25, agility = 40,
                dexterity = 35, intelligence = 5, wisdom = 5, charisma = 5
            },
            baseHP = 50,
            baseMana = 0,
            baseEndurance = 50,
            hpPerLevel = 12f,
            manaPerLevel = 0f,
            endurancePerLevel = 3f,
            attackSpeed = 2.0f,
            aggroRange = 12f,
            meleeRange = 2.5f,
            respawnDelay = 20f,
            modelIndex = 0  // Goblin
        });

        CreateMob("SkeletonWarrior", new MobDefinition
        {
            mobName = "Skeleton Warrior",
            raceType = RaceType.Human, // placeholder race
            classType = ClassType.Warrior,
            level = 6,
            baseStats = new CharacterStats
            {
                strength = 55, stamina = 50, agility = 30,
                dexterity = 40, intelligence = 10, wisdom = 10, charisma = 5
            },
            baseHP = 80,
            baseMana = 0,
            baseEndurance = 80,
            hpPerLevel = 14f,
            manaPerLevel = 0f,
            endurancePerLevel = 5f,
            attackSpeed = 2.5f,
            aggroRange = 15f,
            meleeRange = 3f,
            respawnDelay = 30f,
            modelIndex = 1  // Orc
        });

        CreateMob("OrcShaman", new MobDefinition
        {
            mobName = "Orc Shaman",
            raceType = RaceType.Ogre, // closest to orc
            classType = ClassType.Shaman,
            level = 10,
            baseStats = new CharacterStats
            {
                strength = 45, stamina = 60, agility = 25,
                dexterity = 30, intelligence = 40, wisdom = 65, charisma = 20
            },
            baseHP = 100,
            baseMana = 80,
            baseEndurance = 60,
            hpPerLevel = 12f,
            manaPerLevel = 10f,
            endurancePerLevel = 4f,
            attackSpeed = 3.0f,
            aggroRange = 18f,
            meleeRange = 3f,
            respawnDelay = 45f,
            modelIndex = 2  // Undead
        });

        AssetDatabase.SaveAssets();
        Debug.Log("[MobDefs] Created 3 sample mob definitions: Forest Spider, Skeleton Warrior, Orc Shaman");
    }

    static void CreateMob(string fileName, MobDefinition template)
    {
        var asset = ScriptableObject.CreateInstance<MobDefinition>();
        asset.mobName = template.mobName;
        asset.raceType = template.raceType;
        asset.classType = template.classType;
        asset.level = template.level;
        asset.baseStats = template.baseStats;
        asset.baseHP = template.baseHP;
        asset.baseMana = template.baseMana;
        asset.baseEndurance = template.baseEndurance;
        asset.hpPerLevel = template.hpPerLevel;
        asset.manaPerLevel = template.manaPerLevel;
        asset.endurancePerLevel = template.endurancePerLevel;
        asset.attackSpeed = template.attackSpeed;
        asset.aggroRange = template.aggroRange;
        asset.meleeRange = template.meleeRange;
        asset.respawnDelay = template.respawnDelay;
        asset.modelIndex = template.modelIndex;

        AssetDatabase.CreateAsset(asset, $"{MobDefPath}/{fileName}.asset");
        Debug.Log($"[MobDefs] Created {fileName}.asset");
    }
}
