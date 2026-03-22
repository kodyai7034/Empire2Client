using UnityEngine;
using UnityEditor;

/// <summary>
/// Configures Mixamo FBX animation import settings for use with CharacterController movement.
/// - Locomotion clips (idle, walk, run): loop enabled, root motion baked into pose
/// - One-shot clips (jump, attack, death): no loop, root motion baked into pose
/// - All clips: root rotation/position baked so animations never fight the CharacterController
///
/// Run via Empire2 > Configure Animation Imports
/// </summary>
public static class AnimationImportSetup
{
    private const string AnimPath = "Assets/_Project/Art/Animations/";

    [MenuItem("Empire2/Configure Animation Imports")]
    public static void Setup()
    {
        // Locomotion clips — must loop
        ConfigureClip("idle.fbx", "Idle", loop: true);
        ConfigureClip("standard_walk.fbx", "Walk", loop: true);
        ConfigureClip("slow_run.fbx", "Run", loop: true);
        ConfigureClip("left_strafe_walking.fbx", "StrafeLeft", loop: true);
        ConfigureClip("right_strafe_walking.fbx", "StrafeRight", loop: true);
        ConfigureClip("walking_backwards.fbx", "WalkBack", loop: true);

        // One-shot clips — no loop
        ConfigureClip("standing_jump.fbx", "Jump", loop: false);
        ConfigureClip("sword_and_shield_slash.fbx", "MeleeAttack", loop: false);
        ConfigureClip("standing_1h_magic_attack_01.fbx", "MagicAttack", loop: false);
        ConfigureClip("standing_death_forward_01.fbx", "Death", loop: false);

        AssetDatabase.SaveAssets();
        Debug.Log("[AnimImport] All animation clips configured.");
    }

    static void ConfigureClip(string filename, string clipName, bool loop)
    {
        var path = AnimPath + filename;
        var importer = AssetImporter.GetAtPath(path) as ModelImporter;
        if (importer == null)
        {
            Debug.LogWarning($"[AnimImport] Not found: {path}");
            return;
        }

        // ── Rig: Humanoid for retargeting across different character models ──
        if (importer.animationType != ModelImporterAnimationType.Human)
            importer.animationType = ModelImporterAnimationType.Human;

        // ── Animation clip settings ─────────────────────────────
        var clips = importer.clipAnimations;
        if (clips.Length == 0)
            clips = importer.defaultClipAnimations;

        if (clips.Length == 0)
        {
            Debug.LogWarning($"[AnimImport] No clips in {filename}");
            return;
        }

        for (int i = 0; i < clips.Length; i++)
        {
            var clip = clips[i];
            clip.name = clipName;

            // Loop settings
            clip.loopTime = loop;
            clip.loop = loop;

            // Root transform rotation: bake into pose
            // lockRootRotation = bake into pose (animation won't rotate the transform)
            // keepOriginalOrientation = false: discard source rotation, character faces code-driven direction
            clip.lockRootRotation = true;
            clip.keepOriginalOrientation = false;

            // Root transform position Y: bake into pose
            // lockRootHeightY = bake into pose (animation won't move transform vertically)
            // keepOriginalPositionY = false: discard source Y motion
            // heightFromFeet = true: compute height from feet for cleaner grounding
            clip.lockRootHeightY = true;
            clip.keepOriginalPositionY = false;
            clip.heightFromFeet = true;

            // Root transform position XZ: bake into pose
            // lockRootPositionXZ = bake into pose (animation won't move transform horizontally)
            // keepOriginalPositionXZ = false: discard source XZ motion — this is the critical fix.
            // Mixamo walk/run clips have forward displacement in the hip bone.
            // Without discarding it, the model walks forward then snaps back on loop restart.
            clip.lockRootPositionXZ = true;
            clip.keepOriginalPositionXZ = false;

            clips[i] = clip;
        }

        importer.clipAnimations = clips;
        importer.SaveAndReimport();

        Debug.Log($"[AnimImport] Configured {filename} as '{clipName}' (loop={loop}, root motion baked into pose)");
    }
}
