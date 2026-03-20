using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Empire2.Shared.Data;
using Empire2.ScriptableObjects;

public static class ProjectSetup
{
    [MenuItem("Empire2/Run Full Setup")]
    public static void RunFullSetup()
    {
        CreateScenes();
        CreateRaceDefinitions();
        CreateClassDefinitions();
        CreateConfigAssets();
        CreatePlayerPrefab();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[ProjectSetup] Full setup complete!");
    }

    static void CreateScenes()
    {
        string[] scenes = { "Boot", "Login", "CharacterSelect", "World" };
        foreach (var name in scenes)
        {
            var path = $"Assets/_Project/Scenes/{name}.unity";
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null) continue;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, path);
            Debug.Log($"[ProjectSetup] Created scene: {path}");
        }
    }

    static void CreateRaceDefinitions()
    {
        CreateRace(RaceType.Human, "Human", 75,75,75,75,75,75, 30,0,25, 30,
            "Versatile and adaptable, humans are found in every corner of the world.");
        CreateRace(RaceType.HighElf, "High Elf", 55,65,85,70,95,80, 25,40,20, 30,
            "Noble and ancient, High Elves are masters of arcane magic.");
        CreateRace(RaceType.DarkElf, "Dark Elf", 60,65,90,75,83,60, 25,30,22, 30,
            "Cunning and agile, Dark Elves dwell in the shadows.");
        CreateRace(RaceType.WoodElf, "Wood Elf", 65,65,95,80,80,75, 25,20,25, 30,
            "Swift and attuned to nature, Wood Elves are masters of the forest.");
        CreateRace(RaceType.HalfElf, "Half Elf", 70,70,85,85,60,75, 28,10,25, 30,
            "Blending human ambition with elven grace.");
        CreateRace(RaceType.Dwarf, "Dwarf", 90,90,70,90,83,45, 35,0,30, 30,
            "Stout and resilient, Dwarves are master craftsmen and fierce warriors.");
        CreateRace(RaceType.Gnome, "Gnome", 60,70,85,85,67,60, 26,20,22, 30,
            "Clever and inventive, Gnomes have a natural affinity for magic.");
        CreateRace(RaceType.Halfling, "Halfling", 70,75,95,90,80,50, 28,10,25, 30,
            "Small but nimble, Halflings are surprisingly tough.");
        CreateRace(RaceType.Barbarian, "Barbarian", 103,95,82,70,60,55, 40,0,35, 25,
            "Towering and powerful, Barbarians hail from the frozen north.");
        CreateRace(RaceType.Ogre, "Ogre", 130,127,70,70,60,37, 50,0,40, 20,
            "Massive and brutish, Ogres are among the strongest beings alive.");
        CreateRace(RaceType.Troll, "Troll", 108,109,83,75,60,40, 45,0,38, 20,
            "Fierce and regenerative, Trolls are fearsome opponents.");
        CreateRace(RaceType.Erudite, "Erudite", 60,70,70,70,83,70, 25,40,20, 30,
            "Scholarly and wise, Erudites are devoted to the pursuit of knowledge.");
        CreateRace(RaceType.Iksar, "Iksar", 70,70,90,85,80,55, 30,10,28, 30,
            "Reptilian and cunning, the Iksar are a proud and ancient race.");
        CreateRace(RaceType.VahShir, "Vah Shir", 90,75,90,70,70,65, 35,0,30, 25,
            "Feline warriors with keen senses and natural agility.");
    }

    static void CreateRace(RaceType type, string displayName,
        int str, int sta, int agi, int dex, int wis, int cha,
        int hp, int mana, int end, int bonusPts, string desc)
    {
        var path = $"Assets/_Project/ScriptableObjects/Definitions/Races/{type}.asset";
        if (AssetDatabase.LoadAssetAtPath<RaceDefinition>(path) != null) return;

        var race = ScriptableObject.CreateInstance<RaceDefinition>();
        race.raceType = type;
        race.displayName = displayName;
        race.description = desc;
        race.baseStats = new CharacterStats
        {
            strength = str, stamina = sta, agility = agi,
            dexterity = dex, wisdom = wis, charisma = cha
        };
        race.baseHP = hp;
        race.baseMana = mana;
        race.baseEndurance = end;
        race.bonusStatPoints = bonusPts;

        AssetDatabase.CreateAsset(race, path);
        Debug.Log($"[ProjectSetup] Created race: {displayName}");
    }

    static void CreateClassDefinitions()
    {
        CreateClass(ClassType.Warrior, "Warrior", 14f, 0f, 8f, false,
            new[] { StatType.Strength, StatType.Stamina },
            "Masters of melee combat, Warriors can wear any armor and wield any weapon.");
        CreateClass(ClassType.Cleric, "Cleric", 10f, 12f, 5f, true,
            new[] { StatType.Wisdom, StatType.Stamina },
            "Divine healers and protectors, Clerics channel the power of the gods.");
        CreateClass(ClassType.Paladin, "Paladin", 12f, 8f, 6f, true,
            new[] { StatType.Strength, StatType.Stamina, StatType.Wisdom },
            "Holy warriors combining martial prowess with divine magic.");
        CreateClass(ClassType.Ranger, "Ranger", 12f, 6f, 7f, true,
            new[] { StatType.Agility, StatType.Dexterity, StatType.Wisdom },
            "Skilled trackers and archers at home in the wilderness.");
        CreateClass(ClassType.ShadowKnight, "Shadow Knight", 12f, 8f, 6f, true,
            new[] { StatType.Strength, StatType.Stamina, StatType.Charisma },
            "Dark warriors who wield unholy magic alongside martial skill.");
        CreateClass(ClassType.Druid, "Druid", 8f, 12f, 5f, true,
            new[] { StatType.Wisdom, StatType.Charisma },
            "Nature priests who command the elements and heal the wounded.");
        CreateClass(ClassType.Monk, "Monk", 12f, 0f, 8f, false,
            new[] { StatType.Agility, StatType.Stamina, StatType.Dexterity },
            "Disciplined martial artists who fight with fists and feet.");
        CreateClass(ClassType.Bard, "Bard", 10f, 6f, 7f, true,
            new[] { StatType.Charisma, StatType.Dexterity },
            "Jack-of-all-trades who weave songs of power.");
        CreateClass(ClassType.Rogue, "Rogue", 10f, 0f, 7f, false,
            new[] { StatType.Agility, StatType.Dexterity },
            "Stealthy assassins who strike from the shadows.");
        CreateClass(ClassType.Shaman, "Shaman", 10f, 10f, 5f, true,
            new[] { StatType.Wisdom, StatType.Stamina, StatType.Charisma },
            "Spiritual leaders who commune with ancestral spirits.");
        CreateClass(ClassType.Necromancer, "Necromancer", 6f, 14f, 4f, true,
            new[] { StatType.Wisdom, StatType.Charisma },
            "Dark casters who command the undead and drain life.");
        CreateClass(ClassType.Wizard, "Wizard", 6f, 14f, 4f, true,
            new[] { StatType.Wisdom },
            "Masters of destructive arcane magic.");
        CreateClass(ClassType.Magician, "Magician", 6f, 14f, 4f, true,
            new[] { StatType.Wisdom },
            "Elemental summoners who conjure powerful pets.");
        CreateClass(ClassType.Enchanter, "Enchanter", 6f, 14f, 4f, true,
            new[] { StatType.Charisma, StatType.Wisdom },
            "Masters of illusion and mental domination.");
        CreateClass(ClassType.Beastlord, "Beastlord", 10f, 6f, 6f, true,
            new[] { StatType.Stamina, StatType.Wisdom, StatType.Agility },
            "Primal warriors bonded with savage animal companions.");
        CreateClass(ClassType.Berserker, "Berserker", 14f, 0f, 8f, false,
            new[] { StatType.Strength, StatType.Stamina },
            "Frenzied warriors who grow more dangerous as battle rages.");
    }

    static void CreateClass(ClassType type, string displayName,
        float hpPerLevel, float manaPerLevel, float endPerLevel,
        bool usesMana, StatType[] primaryStats, string desc)
    {
        var path = $"Assets/_Project/ScriptableObjects/Definitions/Classes/{type}.asset";
        if (AssetDatabase.LoadAssetAtPath<ClassDefinition>(path) != null) return;

        var cls = ScriptableObject.CreateInstance<ClassDefinition>();
        cls.classType = type;
        cls.displayName = displayName;
        cls.description = desc;
        cls.hpPerLevel = hpPerLevel;
        cls.manaPerLevel = manaPerLevel;
        cls.endurancePerLevel = endPerLevel;
        cls.usesMana = usesMana;
        cls.primaryStats = primaryStats;

        AssetDatabase.CreateAsset(cls, path);
        Debug.Log($"[ProjectSetup] Created class: {displayName}");
    }

    static void CreateConfigAssets()
    {
        // XP Curve
        var xpPath = "Assets/_Project/ScriptableObjects/Definitions/Config/XPCurve.asset";
        if (AssetDatabase.LoadAssetAtPath<XPCurveConfig>(xpPath) == null)
        {
            var xp = ScriptableObject.CreateInstance<XPCurveConfig>();
            xp.baseMultiplier = 100f;
            xp.exponent = 2.1f;
            xp.maxLevel = 50;
            AssetDatabase.CreateAsset(xp, xpPath);
            Debug.Log("[ProjectSetup] Created XPCurveConfig");
        }

        // Game Config
        var gcPath = "Assets/_Project/ScriptableObjects/Definitions/Config/GameConfig.asset";
        if (AssetDatabase.LoadAssetAtPath<GameConfig>(gcPath) == null)
        {
            var gc = ScriptableObject.CreateInstance<GameConfig>();
            AssetDatabase.CreateAsset(gc, gcPath);
            Debug.Log("[ProjectSetup] Created GameConfig");
        }
    }

    static void CreatePlayerPrefab()
    {
        var path = "Assets/_Project/Prefabs/Player.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null) return;

        // Create capsule
        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";

        // Add CharacterController (remove default CapsuleCollider first since CharacterController adds its own)
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        var cc = player.AddComponent<CharacterController>();
        cc.height = 2f;
        cc.radius = 0.5f;
        cc.center = new Vector3(0f, 1f, 0f);

        // Add network components
        player.AddComponent<Mirror.NetworkIdentity>();
        // No NetworkTransform — PlayerMovement handles position sync manually
        // via Command/SyncVar to avoid rubber-banding with CharacterController
        player.AddComponent<Empire2.NetworkBehaviours.PlayerCharacter>();
        player.AddComponent<Empire2.NetworkBehaviours.PlayerResources>();
        player.AddComponent<Empire2.NetworkBehaviours.PlayerModel>();
        player.AddComponent<Empire2.NetworkBehaviours.PlayerMovement>();
        player.AddComponent<Empire2.NetworkBehaviours.PlayerCombat>();
        player.AddComponent<Empire2.NetworkBehaviours.PlayerProgression>();
        player.AddComponent<Empire2.NetworkBehaviours.PlayerTargeting>();
        player.AddComponent<Empire2.NetworkBehaviours.EntityStateMachine>();

        // Save as prefab
        PrefabUtility.SaveAsPrefabAsset(player, path);
        Object.DestroyImmediate(player);
        Debug.Log("[ProjectSetup] Created Player.prefab");
    }
}
