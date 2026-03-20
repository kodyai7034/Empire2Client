using UnityEngine;
using UnityEditor;

public static class PlayerPrefabSetup
{
    static readonly string[] RaceModelPaths = {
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

    [MenuItem("Empire2/Setup Player Prefab (Race Models)")]
    public static void Setup()
    {
        var path = "Assets/_Project/Prefabs/Player.prefab";
        var root = PrefabUtility.LoadPrefabContents(path);

        // Ensure all required components exist
        EnsureComponent<Empire2.NetworkBehaviours.PlayerCharacter>(root);
        EnsureComponent<Empire2.NetworkBehaviours.PlayerResources>(root);
        var model = EnsureComponent<Empire2.NetworkBehaviours.PlayerModel>(root);

        // Wire race model prefabs on PlayerModel
        var so = new SerializedObject(model);

        var modelsArray = so.FindProperty("raceModelPrefabs");
        modelsArray.arraySize = RaceModelPaths.Length;
        for (int i = 0; i < RaceModelPaths.Length; i++)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(RaceModelPaths[i]);
            modelsArray.GetArrayElementAtIndex(i).objectReferenceValue = asset;
            if (asset == null)
                Debug.LogWarning($"Missing: {RaceModelPaths[i]}");
        }

        // Wire animator controller
        var controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
            "Assets/_Project/Art/Animations/CharacterAnimator.controller");
        so.FindProperty("animatorController").objectReferenceValue = controller;

        so.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
        Debug.Log("[PlayerPrefab] Race models + animator wired to Player.prefab (PlayerModel component)");
    }

    static T EnsureComponent<T>(GameObject obj) where T : Component
    {
        var comp = obj.GetComponent<T>();
        if (comp == null)
            comp = obj.AddComponent<T>();
        return comp;
    }
}
