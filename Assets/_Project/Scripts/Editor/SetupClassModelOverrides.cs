#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;
using System.Collections.Generic;

/// <summary>
/// Assigns class-specific model variants to all RaceDefinition assets.
/// Polytope pack convention: _01 = light, _02 = medium, _03 = heavy, _04 = robed/caster.
/// Maps: Melee plate classes → _03 (heavy), Caster classes → _04 or Wizard prefab,
///       Rogue/ranger → _02 (medium), Default → _01 (light).
/// Run via Empire2 > Setup Class Model Overrides.
/// </summary>
public static class SetupClassModelOverrides
{
    private const string PrefabDir = "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/";

    // Class archetype groupings for model selection
    static readonly ClassType[] PlateClasses = {
        ClassType.Warrior, ClassType.Paladin, ClassType.ShadowKnight, ClassType.Berserker
    };
    static readonly ClassType[] LeatherClasses = {
        ClassType.Ranger, ClassType.Rogue, ClassType.Monk, ClassType.Bard, ClassType.Beastlord
    };
    static readonly ClassType[] CasterClasses = {
        ClassType.Wizard, ClassType.Magician, ClassType.Necromancer, ClassType.Enchanter
    };
    static readonly ClassType[] PriestClasses = {
        ClassType.Cleric, ClassType.Druid, ClassType.Shaman
    };

    // Map race types to Polytope prefab name stems
    static readonly Dictionary<RaceType, string> RacePrefabStems = new()
    {
        [RaceType.Human] = "PT_Male_Elf",       // Use Elf models for Human (closest match)
        [RaceType.HighElf] = "PT_Male_Elf",
        [RaceType.DarkElf] = "PT_Male_DarkElf",
        [RaceType.WoodElf] = "PT_Male_Elf",
        [RaceType.HalfElf] = "PT_Male_Elf",
        [RaceType.Dwarf] = "PT_Male_Dwarf",
        [RaceType.Gnome] = "PT_Male_Dwarf",     // Use Dwarf models for Gnome (closest match)
        [RaceType.Halfling] = "PT_Male_Dwarf",   // Use Dwarf models for Halfling
        [RaceType.Barbarian] = "PT_Male_Orc",    // Use Orc models for Barbarian (large build)
        [RaceType.Ogre] = "PT_Male_Ogre",
        [RaceType.Troll] = "PT_Troll",
        [RaceType.Erudite] = "PT_Male_Elf",     // Use Elf models for Erudite (scholarly look)
        [RaceType.Iksar] = "PT_Male_Orc",       // Use Orc models for Iksar (closest reptilian)
        [RaceType.VahShir] = "PT_Male_Orc",     // Use Orc models for Vah Shir (large build)
    };

    [MenuItem("Empire2/Setup Class Model Overrides")]
    public static void Setup()
    {
        var raceDb = GameDatabases.Instance?.raceDatabase;
        if (raceDb == null || raceDb.races == null)
        {
            Debug.LogError("[ClassModels] RaceDatabase not found. Run Empire2 > Create GameDatabases first.");
            return;
        }

        int configured = 0;
        foreach (var raceDef in raceDb.races)
        {
            if (raceDef == null) continue;

            if (!RacePrefabStems.TryGetValue(raceDef.raceType, out string stem))
            {
                Debug.LogWarning($"[ClassModels] No prefab stem for {raceDef.raceType}, skipping.");
                continue;
            }

            // Load all available variants for this race
            var light = LoadPrefab(stem, "_01");    // Light/basic
            var medium = LoadPrefab(stem, "_02");   // Medium/leather
            var heavy = LoadPrefab(stem, "_03");    // Heavy/plate
            var robed = LoadPrefab(stem, "_04");    // Robed/caster
            var wizard = LoadPrefab("PT_Wizard", "_01"); // Fallback wizard model for casters

            // If race has fewer than 4 variants, use what's available
            if (heavy == null) heavy = medium ?? light;
            if (medium == null) medium = light;
            if (robed == null) robed = wizard ?? light;

            // Build class overrides
            var overrides = new List<ClassModelOverride>();

            // Plate wearers → heavy variant (_03)
            foreach (var cls in PlateClasses)
            {
                if (heavy != null && RaceClassRestrictions.IsAllowed(raceDef.raceType, cls))
                    overrides.Add(new ClassModelOverride { classType = cls, modelPrefab = heavy });
            }

            // Leather wearers → medium variant (_02)
            foreach (var cls in LeatherClasses)
            {
                if (medium != null && RaceClassRestrictions.IsAllowed(raceDef.raceType, cls))
                    overrides.Add(new ClassModelOverride { classType = cls, modelPrefab = medium });
            }

            // Casters → robed variant (_04) or wizard
            foreach (var cls in CasterClasses)
            {
                if (robed != null && RaceClassRestrictions.IsAllowed(raceDef.raceType, cls))
                    overrides.Add(new ClassModelOverride { classType = cls, modelPrefab = robed });
            }

            // Priests → robed variant (same as casters)
            foreach (var cls in PriestClasses)
            {
                if (robed != null && RaceClassRestrictions.IsAllowed(raceDef.raceType, cls))
                    overrides.Add(new ClassModelOverride { classType = cls, modelPrefab = robed });
            }

            raceDef.classModelOverrides = overrides.ToArray();
            EditorUtility.SetDirty(raceDef);
            configured++;

            Debug.Log($"[ClassModels] {raceDef.raceType}: {overrides.Count} class overrides " +
                      $"(plate={heavy?.name ?? "none"}, leather={medium?.name ?? "none"}, robe={robed?.name ?? "none"})");
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"[ClassModels] Configured {configured} races with class-specific model overrides.");
    }

    static GameObject LoadPrefab(string stem, string suffix)
    {
        string path = $"{PrefabDir}{stem}{suffix}.prefab";
        return AssetDatabase.LoadAssetAtPath<GameObject>(path);
    }
}
#endif
