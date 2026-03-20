using UnityEngine;
using UnityEditor;

/// <summary>
/// Switches all race model FBX files from Humanoid to Generic animation type.
/// Generic avoids the humanoid body position drift issue with Mixamo animations
/// while still supporting bone-based animation via avatar matching.
/// </summary>
public static class SwitchModelsToGeneric
{
    // All character model paths (same list as PlayerPrefabSetup)
    static readonly string[] ModelPaths =
    {
        "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_Human_01.fbx",
        "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Male_Elf_01.prefab",
        "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Male_DarkElf_01.prefab",
        "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Male_Elf_02.prefab",
        "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_HalfElf_01.fbx",
        "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Male_Dwarf_01.prefab",
        "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_Gnome_01.fbx",
        "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_Halfling_01.fbx",
        "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_Barbarian_01.fbx",
        "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Male_Ogre_01.prefab",
        "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Troll_01.prefab",
        "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_Erudite_01.fbx",
        "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Troll_02.prefab",
        "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Male_Orc_01.prefab",
    };

    [MenuItem("Empire2/Switch All Models to Generic Animation")]
    public static void Setup()
    {
        int changed = 0;
        foreach (var path in ModelPaths)
        {
            // Only process FBX files (not prefabs — prefabs reference the FBX)
            if (!path.EndsWith(".fbx")) continue;

            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null)
            {
                Debug.LogWarning($"[ModelSwitch] Not found or not FBX: {path}");
                continue;
            }

            if (importer.animationType != ModelImporterAnimationType.Human)
            {
                importer.animationType = ModelImporterAnimationType.Human;
                importer.SaveAndReimport();
                changed++;
                Debug.Log($"[ModelSwitch] Switched to Generic: {path}");
            }
            else
            {
                Debug.Log($"[ModelSwitch] Already Generic: {path}");
            }
        }

        Debug.Log($"[ModelSwitch] Done. Changed {changed} models to Generic.");
    }
}
