using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Empire2.Shared.Data;

public static class WireRaceModels
{
    // Map RaceType enum order to model asset paths (use _01 variant for each)
    static readonly string[] RaceModelPaths = new string[]
    {
        // Human (0)
        "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_Human_01.fbx",
        // HighElf (1) - use Elf prefab
        "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Male_Elf_01.prefab",
        // DarkElf (2)
        "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Male_DarkElf_01.prefab",
        // WoodElf (3) - use Elf_02 for variety
        "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Male_Elf_02.prefab",
        // HalfElf (4)
        "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_HalfElf_01.fbx",
        // Dwarf (5)
        "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Male_Dwarf_01.prefab",
        // Gnome (6)
        "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_Gnome_01.fbx",
        // Halfling (7)
        "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_Halfling_01.fbx",
        // Barbarian (8)
        "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_Barbarian_01.fbx",
        // Ogre (9)
        "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Male_Ogre_01.prefab",
        // Troll (10)
        "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Troll_01.prefab",
        // Erudite (11)
        "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_Erudite_01.fbx",
        // Iksar (12) - placeholder: use Troll_02 until we get a lizardfolk model
        "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Troll_02.prefab",
        // VahShir (13) - placeholder: use Orc_01 until we get a catfolk model
        "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Male_Orc_01.prefab",
    };

    [MenuItem("Empire2/Wire Race Models to CharCreate")]
    public static void Wire()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/CharacterSelect.unity");

        // Find CharacterCreateUI
        var createUI = Object.FindFirstObjectByType<Empire2.Client.UI.CharacterCreateUI>();
        if (createUI == null)
        {
            Debug.LogError("[WireRaceModels] CharacterCreateUI not found in scene!");
            return;
        }

        // Create model spawn point if it doesn't exist
        var spawnPoint = GameObject.Find("ModelSpawnPoint");
        if (spawnPoint == null)
        {
            spawnPoint = new GameObject("ModelSpawnPoint");
            // Position in front of camera, slightly right of center
            spawnPoint.transform.position = new Vector3(1.5f, -0.5f, 3f);
            spawnPoint.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        }

        // Add a light for the model
        var modelLight = GameObject.Find("ModelLight");
        if (modelLight == null)
        {
            modelLight = new GameObject("ModelLight");
            var light = modelLight.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.5f;
            light.color = new Color(1f, 0.95f, 0.88f);
            modelLight.transform.rotation = Quaternion.Euler(30f, -45f, 0f);
        }

        // Load all race model prefabs/FBX
        var so = new SerializedObject(createUI);
        so.FindProperty("modelSpawnPoint").objectReferenceValue = spawnPoint.transform;

        var prefabArray = so.FindProperty("raceModelPrefabs");
        prefabArray.arraySize = RaceModelPaths.Length;

        for (int i = 0; i < RaceModelPaths.Length; i++)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(RaceModelPaths[i]);
            if (asset == null)
                Debug.LogWarning($"[WireRaceModels] Missing model for {(RaceType)i}: {RaceModelPaths[i]}");
            else
                Debug.Log($"[WireRaceModels] {(RaceType)i} -> {RaceModelPaths[i]}");
            prefabArray.GetArrayElementAtIndex(i).objectReferenceValue = asset;
        }

        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[WireRaceModels] All race models wired. Done.");
    }
}
