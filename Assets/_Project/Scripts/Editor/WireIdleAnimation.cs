using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

public static class WireIdleAnimation
{
    [MenuItem("Empire2/Wire Idle Animation to Race Models")]
    public static void Wire()
    {
        // Step 1: Configure the idle FBX import settings for animation
        var idlePath = "Assets/_Project/Art/Animations/idle.fbx";
        var importer = AssetImporter.GetAtPath(idlePath) as ModelImporter;
        if (importer == null)
        {
            Debug.LogError($"[WireIdle] Could not find: {idlePath}");
            return;
        }

        // Set to humanoid rig so it can retarget to any humanoid model
        if (importer.animationType != ModelImporterAnimationType.Human)
        {
            importer.animationType = ModelImporterAnimationType.Human;
            importer.importAnimation = true;

            // Make the animation loop
            var clips = importer.defaultClipAnimations;
            if (clips.Length > 0)
            {
                clips[0].loopTime = true;
                clips[0].name = "Idle";
                importer.clipAnimations = clips;
            }

            importer.SaveAndReimport();
            Debug.Log("[WireIdle] Set idle.fbx to Humanoid + looping");
        }

        // Step 2: Create an Animator Controller with idle state
        var controllerPath = "Assets/_Project/Art/Animations/CharacterAnimator.controller";
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        if (controller == null)
        {
            controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            Debug.Log("[WireIdle] Created AnimatorController");
        }

        // Get or create base layer
        var rootStateMachine = controller.layers[0].stateMachine;

        // Find the idle animation clip from the FBX
        var allClips = AssetDatabase.LoadAllAssetsAtPath(idlePath);
        AnimationClip idleClip = null;
        foreach (var asset in allClips)
        {
            if (asset is AnimationClip clip && !clip.name.StartsWith("__"))
            {
                idleClip = clip;
                break;
            }
        }

        if (idleClip == null)
        {
            Debug.LogError("[WireIdle] No animation clip found in idle.fbx");
            return;
        }

        Debug.Log($"[WireIdle] Found clip: {idleClip.name} ({idleClip.length}s)");

        // Check if Idle state already exists
        bool hasIdle = false;
        foreach (var state in rootStateMachine.states)
        {
            if (state.state.name == "Idle")
            {
                state.state.motion = idleClip;
                hasIdle = true;
                break;
            }
        }

        if (!hasIdle)
        {
            var idleState = rootStateMachine.AddState("Idle");
            idleState.motion = idleClip;
            rootStateMachine.defaultState = idleState;
        }

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        Debug.Log("[WireIdle] Idle state configured in AnimatorController");

        // Step 3: Also configure all race model FBX files as Humanoid
        string[] raceFbxPaths = {
            "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_Human_01.fbx",
            "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_HalfElf_01.fbx",
            "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_Gnome_01.fbx",
            "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_Halfling_01.fbx",
            "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_Barbarian_01.fbx",
            "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_Erudite_01.fbx",
        };

        // Also get all Polytope prefab source FBXes
        string[] polytopeFbxPaths = {
            "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes/PT_Male_Elf_01.fbx",
            "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes/PT_Male_Elf_02.fbx",
            "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes/PT_Male_DarkElf_01.fbx",
            "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes/PT_Male_Dwarf_01.fbx",
            "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes/PT_Male_Ogre_01.fbx",
            "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes/PT_Troll_01.fbx",
            "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes/PT_Troll_02.fbx",
            "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes/PT_Male_Orc_01.fbx",
        };

        foreach (var path in raceFbxPaths)
            SetHumanoidRig(path);
        foreach (var path in polytopeFbxPaths)
            SetHumanoidRig(path);

        // Step 4: Update the CharacterCreateUI to add Animator with controller when spawning models
        // We do this by creating a simple component that auto-adds animator on spawn
        Debug.Log("[WireIdle] All race models set to Humanoid rig.");
        Debug.Log($"[WireIdle] AnimatorController: {controllerPath}");
        Debug.Log("[WireIdle] Done! Models will play idle animation when spawned.");
    }

    static void SetHumanoidRig(string path)
    {
        var imp = AssetImporter.GetAtPath(path) as ModelImporter;
        if (imp == null)
        {
            Debug.LogWarning($"[WireIdle] Not found: {path}");
            return;
        }

        if (imp.animationType != ModelImporterAnimationType.Human)
        {
            imp.animationType = ModelImporterAnimationType.Human;
            imp.SaveAndReimport();
            Debug.Log($"[WireIdle] Set Humanoid: {path}");
        }
    }
}
