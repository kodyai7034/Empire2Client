#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

/// <summary>
/// Creates standardized Animator Controllers for each mob creature model.
/// Uses animation clips from the Heroic Fantasy Creatures pack FBX files,
/// mapped to our standard parameters: Attack (trigger), IsDead (bool), Speed (float).
///
/// Run via Empire2 > Create Mob Animators. Idempotent.
/// </summary>
public static class CreateMobAnimators
{
    private const string CreatureRoot = "Assets/HEROIC FANTASY CREATURES FULL PACK VOL 1";
    private const string OutputDir = "Assets/_Project/Art/Animations/MobControllers";

    // Map from mob name to creature subfolder and preferred clip names
    private struct MobAnimConfig
    {
        public string mobName;
        public string creatureFolder; // relative to CreatureRoot
        public string idleClip;      // substring match in FBX filename
        public string walkClip;
        public string runClip;
        public string attackClip;
        public string deathClip;
        public string hitClip;
    }

    private static readonly MobAnimConfig[] Configs = new MobAnimConfig[]
    {
        new MobAnimConfig { mobName="GiantRat",        creatureFolder="Fantasy Animals Pack/Giant Rat",                  idleClip="Idle",    walkClip="walk",    runClip="Run",       attackClip="JumpBite",             deathClip="Death",   hitClip="GetHitFront" },
        new MobAnimConfig { mobName="GiantSnake",      creatureFolder="Fantasy Animals Pack/Giant Viper",                idleClip="Idle",    walkClip="Crawl",   runClip="Crawl",     attackClip="Bite",                 deathClip="Death",   hitClip="GetHitFront" },
        new MobAnimConfig { mobName="GiantSpider",     creatureFolder="Fantasy Animals Pack/Darkness Spider",            idleClip="Idle",    walkClip="CrawlNormal", runClip="CrawlThreat", attackClip="Bite",            deathClip="Death",   hitClip="GetHitFront" },
        new MobAnimConfig { mobName="WillOWisp",       creatureFolder="Demonic Creatures Pack/Evil Watcher",             idleClip="Idle",    walkClip="Walk",    runClip="Walk",      attackClip="Attack",               deathClip="Death",   hitClip="GetHit" },
        new MobAnimConfig { mobName="DecayedSkeleton", creatureFolder="Living Dead Pack/Undead",                         idleClip="Idle",    walkClip="Walk",    runClip="Run",       attackClip="2HitComboWeapon",      deathClip="Death",   hitClip="GetHitFront" },
        new MobAnimConfig { mobName="OrcPawn",         creatureFolder="Must Have Fantasy Villains Pack/Orc",             idleClip="Idle",    walkClip="Walk",    runClip="Run",       attackClip="2HitComboA",           deathClip="Death",   hitClip="GetHitFront" },
        new MobAnimConfig { mobName="Wolf",            creatureFolder="Fantasy Animals Pack/Fantasy Wolf",               idleClip="Idle",    walkClip="Walk",    runClip="Run",       attackClip="Bite",                 deathClip="Death",   hitClip="GetHitFront" },
        new MobAnimConfig { mobName="GnollPup",        creatureFolder="Must Have Fantasy Villains Pack/Kobold",          idleClip="Idle",    walkClip="Walk",    runClip="Run",       attackClip="2HitCombo1",           deathClip="Death",   hitClip="GetHitFront" },
        new MobAnimConfig { mobName="GnollScout",      creatureFolder="Must Have Fantasy Villains Pack/Goblin",          idleClip="Idle",    walkClip="Walk",    runClip="Run",       attackClip="2HitComboDaggers",     deathClip="Death",   hitClip="GetHitFront" },
        new MobAnimConfig { mobName="OrcWarrior",      creatureFolder="Must Have Fantasy Villains Pack/Hobgoblin",       idleClip="Idle",    walkClip="Walk",    runClip="Run",       attackClip="Attack1",              deathClip="Death",   hitClip="GetHitFront" },
        new MobAnimConfig { mobName="Zombie",          creatureFolder="Living Dead Pack/Ghoul",                          idleClip="Idle",    walkClip="Walk",    runClip="Run",       attackClip="Attack1",              deathClip="Death",   hitClip="GetHitFront" },
        new MobAnimConfig { mobName="SkeletonArcher",  creatureFolder="Living Dead Pack/Skeleton Knight",                idleClip="Idle",    walkClip="Walk",    runClip="Run",       attackClip="1HandedAttack1",       deathClip="Death",   hitClip="GetHitFront" },
        new MobAnimConfig { mobName="WildBoar",        creatureFolder="Must Have Fantasy Villains Pack/Troll",           idleClip="Idle",    walkClip="Walk",    runClip="Run",       attackClip="Attack1",              deathClip="Death",   hitClip="GetHitFront" },
        new MobAnimConfig { mobName="OrcCenturion",    creatureFolder="Must Have Fantasy Villains Pack/Ogre",            idleClip="Idle",    walkClip="Walk",    runClip="Run",       attackClip="Attack1",              deathClip="Death",   hitClip="GetHitFront" },
        new MobAnimConfig { mobName="GnollFangmaster", creatureFolder="Must Have Fantasy Villains Pack/Cyclops",         idleClip="Idle",    walkClip="Walk",    runClip="Run",       attackClip="2HitComboAttack",      deathClip="Death",   hitClip="GetHitFront" },
        new MobAnimConfig { mobName="SkeletonCaptain", creatureFolder="Living Dead Pack/Mummy",                          idleClip="Idle",    walkClip="Walk",    runClip="Run",       attackClip="2HitCombo",            deathClip="Death",   hitClip="GetHitFront" },
        new MobAnimConfig { mobName="ShadowWolf",      creatureFolder="Mythological Creatures Pack/Werewolf",            idleClip="Idle",    walkClip="Walk",    runClip="Run",       attackClip="ClawsAttackLeft",      deathClip="Death",   hitClip="GetHitFront" },
        new MobAnimConfig { mobName="DragonideBoss",   creatureFolder="Fantasy Lizards Pack/Dragonide",                  idleClip="Idle",    walkClip="Walk",    runClip="Run",       attackClip="2HitComboForwardUnarmed", deathClip="Death", hitClip="GetHitFront" },
    };

    [MenuItem("Empire2/Create Mob Animators")]
    public static void Create()
    {
        // Ensure output directory
        if (!AssetDatabase.IsValidFolder("Assets/_Project/Art/Animations"))
            AssetDatabase.CreateFolder("Assets/_Project/Art", "Animations");
        if (!AssetDatabase.IsValidFolder(OutputDir))
            AssetDatabase.CreateFolder("Assets/_Project/Art/Animations", "MobControllers");

        int created = 0;
        int failed = 0;

        foreach (var config in Configs)
        {
            string fbxDir = $"{CreatureRoot}/{config.creatureFolder}/FBX Files";
            if (!Directory.Exists(fbxDir))
            {
                // Try without "FBX Files" subfolder
                fbxDir = $"{CreatureRoot}/{config.creatureFolder}";
            }

            var clips = LoadClipsFromDirectory(fbxDir, config);
            if (clips.idle == null)
            {
                Debug.LogWarning($"[MobAnimators] No idle clip found for {config.mobName} in {fbxDir}");
                failed++;
                continue;
            }

            CreateAnimatorController(config.mobName, clips);
            created++;
        }

        // Now assign controllers to the model prefabs on the Mob prefab
        AssignControllersToModels();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"[MobAnimators] Created {created} Animator Controllers ({failed} failed). Assigned to Mob prefab models.");
    }

    // ── Clip Loading ──────────────────────────────────────────────

    private struct ClipSet
    {
        public AnimationClip idle, walk, run, attack, death, hit;
    }

    private static ClipSet LoadClipsFromDirectory(string dir, MobAnimConfig config)
    {
        var clips = new ClipSet();

        // Extract embedded animation clips from FBX model assets
        var allClips = new List<(string name, AnimationClip clip)>();
        var fbxFiles = AssetDatabase.FindAssets("t:Model", new[] { dir });
        foreach (var guid in fbxFiles)
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var subAssets = AssetDatabase.LoadAllAssetsAtPath(path);
            foreach (var sub in subAssets)
            {
                if (sub is AnimationClip clip && !clip.name.StartsWith("__preview__"))
                    allClips.Add((clip.name, clip));
            }
        }

        // Match clips by config preferences (substring match, case-insensitive)
        clips.idle = FindClip(allClips, config.idleClip);
        clips.walk = FindClip(allClips, config.walkClip);
        clips.run = FindClip(allClips, config.runClip) ?? clips.walk;
        clips.attack = FindClip(allClips, config.attackClip);
        clips.death = FindClip(allClips, config.deathClip);
        clips.hit = FindClip(allClips, config.hitClip);

        return clips;
    }

    private static AnimationClip FindClip(List<(string name, AnimationClip clip)> clips, string search)
    {
        if (string.IsNullOrEmpty(search)) return null;

        // Exact match first
        foreach (var (name, clip) in clips)
            if (name == search) return clip;

        // Substring match (case-insensitive), prefer non-_RM clips
        foreach (var (name, clip) in clips)
            if (name.IndexOf(search, System.StringComparison.OrdinalIgnoreCase) >= 0 && !name.EndsWith("_RM"))
                return clip;

        // Any substring match
        foreach (var (name, clip) in clips)
            if (name.IndexOf(search, System.StringComparison.OrdinalIgnoreCase) >= 0)
                return clip;

        return null;
    }

    // ── Animator Controller Creation ──────────────────────────────

    private static void CreateAnimatorController(string mobName, ClipSet clips)
    {
        string path = $"{OutputDir}/{mobName}_Controller.controller";

        // Delete existing to recreate cleanly
        if (AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(path) != null)
            AssetDatabase.DeleteAsset(path);

        var controller = AnimatorController.CreateAnimatorControllerAtPath(path);

        // Parameters (matching MobController.cs expectations)
        controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("IsDead", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);

        var rootStateMachine = controller.layers[0].stateMachine;

        // States
        var idleState = rootStateMachine.AddState("Idle");
        idleState.motion = clips.idle;
        rootStateMachine.defaultState = idleState;

        var walkState = rootStateMachine.AddState("Walk");
        walkState.motion = clips.walk ?? clips.idle;

        var runState = rootStateMachine.AddState("Run");
        runState.motion = clips.run ?? clips.walk ?? clips.idle;

        var attackState = rootStateMachine.AddState("Attack");
        attackState.motion = clips.attack ?? clips.idle;

        var deathState = rootStateMachine.AddState("Dead");
        deathState.motion = clips.death ?? clips.idle;

        var hitState = rootStateMachine.AddState("GetHit");
        hitState.motion = clips.hit ?? clips.idle;

        // Transitions: Idle ↔ Walk (Speed threshold)
        var idleToWalk = idleState.AddTransition(walkState);
        idleToWalk.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        idleToWalk.hasExitTime = false;
        idleToWalk.duration = 0.15f;

        var walkToIdle = walkState.AddTransition(idleState);
        walkToIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        walkToIdle.hasExitTime = false;
        walkToIdle.duration = 0.15f;

        // Walk ↔ Run (Speed threshold)
        var walkToRun = walkState.AddTransition(runState);
        walkToRun.AddCondition(AnimatorConditionMode.Greater, 3f, "Speed");
        walkToRun.hasExitTime = false;
        walkToRun.duration = 0.15f;

        var runToWalk = runState.AddTransition(walkState);
        runToWalk.AddCondition(AnimatorConditionMode.Less, 3f, "Speed");
        runToWalk.hasExitTime = false;
        runToWalk.duration = 0.15f;

        // Any State → Attack (trigger)
        var anyToAttack = rootStateMachine.AddAnyStateTransition(attackState);
        anyToAttack.AddCondition(AnimatorConditionMode.If, 0, "Attack");
        anyToAttack.hasExitTime = false;
        anyToAttack.duration = 0.1f;

        // Attack → Idle (exit time)
        var attackToIdle = attackState.AddTransition(idleState);
        attackToIdle.hasExitTime = true;
        attackToIdle.exitTime = 0.9f;
        attackToIdle.duration = 0.15f;

        // Any State → Dead (bool)
        var anyToDead = rootStateMachine.AddAnyStateTransition(deathState);
        anyToDead.AddCondition(AnimatorConditionMode.If, 0, "IsDead");
        anyToDead.hasExitTime = false;
        anyToDead.duration = 0.1f;

        // Dead → Idle (IsDead false, for respawn)
        var deadToIdle = deathState.AddTransition(idleState);
        deadToIdle.AddCondition(AnimatorConditionMode.IfNot, 0, "IsDead");
        deadToIdle.hasExitTime = false;
        deadToIdle.duration = 0.2f;

        // Any State → GetHit (auto-return)
        // Hit handled via trigger would be better, but keeping simple for now

        EditorUtility.SetDirty(controller);
    }

    // ── Assign Controllers to Mob Prefab Models ───────────────────

    private static void AssignControllersToModels()
    {
        var mobPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Mob.prefab");
        if (mobPrefab == null) { Debug.LogWarning("[MobAnimators] Mob prefab not found."); return; }

        var identity = mobPrefab.GetComponent<Empire2.NetworkBehaviours.MobIdentity>();
        if (identity == null) { Debug.LogWarning("[MobAnimators] MobIdentity not found on Mob prefab."); return; }

        var so = new SerializedObject(identity);
        var modelPrefabsProp = so.FindProperty("modelPrefabs");
        if (modelPrefabsProp == null) return;

        int assigned = 0;
        for (int i = 0; i < modelPrefabsProp.arraySize && i < Configs.Length; i++)
        {
            var modelPrefab = modelPrefabsProp.GetArrayElementAtIndex(i).objectReferenceValue as GameObject;
            if (modelPrefab == null) continue;

            // Load our custom controller
            string controllerPath = $"{OutputDir}/{Configs[i].mobName}_Controller.controller";
            var controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(controllerPath);
            if (controller == null) continue;

            // Check if model has an Animator, add if missing
            var animator = modelPrefab.GetComponent<Animator>();
            if (animator == null)
            {
                // Can't add component to asset prefab directly — need to instantiate,
                // modify, and save back. But for asset store prefabs, we'll just log a note.
                Debug.Log($"[MobAnimators] Model {modelPrefab.name} needs Animator component added manually, then assign controller: {controllerPath}");
                continue;
            }

            // Assign our controller
            animator.runtimeAnimatorController = controller;
            EditorUtility.SetDirty(modelPrefab);
            assigned++;
        }

        so.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SavePrefabAsset(mobPrefab);
        Debug.Log($"[MobAnimators] Assigned {assigned} controllers to model prefabs.");
    }
}
#endif
