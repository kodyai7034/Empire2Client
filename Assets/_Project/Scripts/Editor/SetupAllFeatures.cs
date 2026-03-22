#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using Mirror;

/// <summary>
/// One-click setup for all features specked in session 033-039.
/// Run via Empire2 > Setup All New Features.
/// Creates: 3-layer animator controller, weather particle prefabs,
/// adds SceneInterestManagement to scenes.
/// </summary>
public static class SetupAllFeatures
{
    private const string AnimPath = "Assets/_Project/Art/Animations/";
    private const string EmotePath = "Assets/_Project/Art/Animations/Emotes/";
    private const string ControllerPath = "Assets/_Project/Art/Animations/CharacterAnimator.controller";
    private const string MaskPath = "Assets/_Project/Art/Animations/UpperBodyMask.mask";

    [MenuItem("Empire2/Setup All New Features")]
    public static void SetupAll()
    {
        int steps = 0;
        steps += SetupAnimatorController();
        steps += SetupSceneInterestManagement();
        steps += SetupWeatherPrefabs();
        steps += WireAnimatorToGameConfig();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"[SetupAllFeatures] Complete! {steps} steps executed.");
    }

    [MenuItem("Empire2/Setup Animator Controller (3-Layer)")]
    public static int SetupAnimatorController()
    {
        // Delete old controller if exists
        if (AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(ControllerPath) != null)
            AssetDatabase.DeleteAsset(ControllerPath);

        var controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);

        // ── Parameters ──────────────────────────────────────────
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("MoveX", AnimatorControllerParameterType.Float);
        controller.AddParameter("MoveZ", AnimatorControllerParameterType.Float);
        controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
        controller.AddParameter("IsJumping", AnimatorControllerParameterType.Bool);
        controller.AddParameter("IsDead", AnimatorControllerParameterType.Bool);
        controller.AddParameter("IsSitting", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("CastTrigger", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("EmoteIndex", AnimatorControllerParameterType.Int);

        // ══════════════════════════════════════════════════════════
        // LAYER 0: Base (Locomotion)
        // ══════════════════════════════════════════════════════════
        var baseLayer = controller.layers[0];
        var baseSM = baseLayer.stateMachine;

        // 2D Freeform Directional Blend Tree for locomotion
        var locomotionTree = new BlendTree();
        locomotionTree.name = "Locomotion";
        locomotionTree.blendType = BlendTreeType.FreeformDirectional2D;
        locomotionTree.blendParameter = "MoveX";
        locomotionTree.blendParameterY = "MoveZ";

        // Add motion positions
        AddBlendMotion(locomotionTree, "idle.fbx", 0f, 0f);
        AddBlendMotion(locomotionTree, "standard_walk.fbx", 0f, 0.5f);
        AddBlendMotion(locomotionTree, "slow_run.fbx", 0f, 1f);
        AddBlendMotion(locomotionTree, "walking_backwards.fbx", 0f, -1f);
        AddBlendMotion(locomotionTree, "left_strafe_walking.fbx", -1f, 0f);
        AddBlendMotion(locomotionTree, "right_strafe_walking.fbx", 1f, 0f);

        // Create locomotion state with blend tree
        var locomotionState = baseSM.AddState("Locomotion", new Vector3(300, 0, 0));
        locomotionState.motion = locomotionTree;
        baseSM.defaultState = locomotionState;

        // Save blend tree as sub-asset of the controller
        AssetDatabase.AddObjectToAsset(locomotionTree, controller);

        // Jump state
        var jumpState = baseSM.AddState("Jump", new Vector3(550, 0, 0));
        jumpState.motion = LoadClip(AnimPath, "standing_jump.fbx");

        // Locomotion → Jump
        var toJump = locomotionState.AddTransition(jumpState);
        toJump.AddCondition(AnimatorConditionMode.If, 0, "IsJumping");
        toJump.hasExitTime = false;
        toJump.duration = 0.1f;

        // Jump → Locomotion (when grounded)
        var jumpToLoco = jumpState.AddTransition(locomotionState);
        jumpToLoco.AddCondition(AnimatorConditionMode.If, 0, "IsGrounded");
        jumpToLoco.hasExitTime = true;
        jumpToLoco.exitTime = 0.8f;
        jumpToLoco.duration = 0.15f;

        // ══════════════════════════════════════════════════════════
        // LAYER 1: Upper Body (Override — attack/cast)
        // ══════════════════════════════════════════════════════════
        controller.AddLayer("Upper Body");
        var layers = controller.layers;
        var upperLayer = layers[1];
        upperLayer.defaultWeight = 0f;
        upperLayer.blendingMode = AnimatorLayerBlendingMode.Override;
        // Avatar mask would be set here if we had one — for now override whole body
        controller.layers = layers;

        var upperSM = upperLayer.stateMachine;
        var upperEmpty = upperSM.AddState("Empty", new Vector3(300, 0, 0));
        upperSM.defaultState = upperEmpty;

        var meleeState = upperSM.AddState("MeleeAttack", new Vector3(550, 0, 0));
        meleeState.motion = LoadClip(AnimPath, "sword_and_shield_slash.fbx");

        var castState = upperSM.AddState("SpellCast", new Vector3(550, 80, 0));
        castState.motion = LoadClip(AnimPath, "standing_1h_magic_attack_01.fbx");

        // Empty → MeleeAttack (Attack trigger)
        var toMelee = upperEmpty.AddTransition(meleeState);
        toMelee.AddCondition(AnimatorConditionMode.If, 0, "Attack");
        toMelee.hasExitTime = false;
        toMelee.duration = 0.1f;

        // MeleeAttack → Empty (exit time)
        var meleeToEmpty = meleeState.AddTransition(upperEmpty);
        meleeToEmpty.hasExitTime = true;
        meleeToEmpty.exitTime = 0.9f;
        meleeToEmpty.duration = 0.1f;

        // Empty → SpellCast (CastTrigger)
        var toCast = upperEmpty.AddTransition(castState);
        toCast.AddCondition(AnimatorConditionMode.If, 0, "CastTrigger");
        toCast.hasExitTime = false;
        toCast.duration = 0.1f;

        // SpellCast → Empty (exit time)
        var castToEmpty = castState.AddTransition(upperEmpty);
        castToEmpty.hasExitTime = true;
        castToEmpty.exitTime = 0.9f;
        castToEmpty.duration = 0.1f;

        // ══════════════════════════════════════════════════════════
        // LAYER 2: Full Body Override (death/sit/emotes)
        // ══════════════════════════════════════════════════════════
        controller.AddLayer("Full Body Override");
        layers = controller.layers;
        var overrideLayer = layers[2];
        overrideLayer.defaultWeight = 0f;
        overrideLayer.blendingMode = AnimatorLayerBlendingMode.Override;
        controller.layers = layers;

        var overrideSM = overrideLayer.stateMachine;
        var overrideEmpty = overrideSM.AddState("Empty", new Vector3(300, 0, 0));
        overrideSM.defaultState = overrideEmpty;

        // Death state
        var deathState = overrideSM.AddState("Death", new Vector3(550, 0, 0));
        deathState.motion = LoadClip(AnimPath, "standing_death_forward_01.fbx");

        var toDeath = overrideEmpty.AddTransition(deathState);
        toDeath.AddCondition(AnimatorConditionMode.If, 0, "IsDead");
        toDeath.hasExitTime = false;
        toDeath.duration = 0.2f;

        var deathToEmpty = deathState.AddTransition(overrideEmpty);
        deathToEmpty.AddCondition(AnimatorConditionMode.IfNot, 0, "IsDead");
        deathToEmpty.hasExitTime = false;
        deathToEmpty.duration = 0.2f;

        // Sitting state
        var sitClip = LoadClip(AnimPath, "sitting_idle.fbx");
        if (sitClip != null)
        {
            var sitState = overrideSM.AddState("Sitting", new Vector3(550, 80, 0));
            sitState.motion = sitClip;

            var toSit = overrideEmpty.AddTransition(sitState);
            toSit.AddCondition(AnimatorConditionMode.If, 0, "IsSitting");
            toSit.hasExitTime = false;
            toSit.duration = 0.2f;

            var sitToEmpty = sitState.AddTransition(overrideEmpty);
            sitToEmpty.AddCondition(AnimatorConditionMode.IfNot, 0, "IsSitting");
            sitToEmpty.hasExitTime = false;
            sitToEmpty.duration = 0.2f;
        }

        EditorUtility.SetDirty(controller);
        Debug.Log("[SetupAllFeatures] Animator Controller created: 3 layers, blend tree locomotion, attack/cast/death/sit states.");
        return 1;
    }

    [MenuItem("Empire2/Add SceneInterestManagement to Scenes")]
    public static int SetupSceneInterestManagement()
    {
        int count = 0;
        string[] scenes = { "Assets/_Project/Scenes/World.unity", "Assets/_Project/Scenes/Offline.unity" };

        foreach (var scenePath in scenes)
        {
            if (!System.IO.File.Exists(scenePath.Replace("Assets/", "").Replace("/", "\\")))
            {
                // Try with full path
                if (!AssetDatabase.AssetPathExists(scenePath)) continue;
            }

            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            var nm = Object.FindFirstObjectByType<NetworkManager>();
            if (nm == null)
            {
                Debug.LogWarning($"[SetupAllFeatures] No NetworkManager in {scenePath}");
                continue;
            }

            if (nm.GetComponent<SceneInterestManagement>() == null)
            {
                nm.gameObject.AddComponent<SceneInterestManagement>();
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Debug.Log($"[SetupAllFeatures] Added SceneInterestManagement to {scenePath}");
                count++;
            }
            else
            {
                Debug.Log($"[SetupAllFeatures] SceneInterestManagement already on {scenePath}");
            }
        }

        return count;
    }

    [MenuItem("Empire2/Create Weather Particle Prefabs")]
    public static int SetupWeatherPrefabs()
    {
        string dir = "Assets/_Project/Prefabs/Weather";
        if (!AssetDatabase.IsValidFolder(dir))
            AssetDatabase.CreateFolder("Assets/_Project/Prefabs", "Weather");

        int count = 0;
        count += CreateRainPrefab(dir);
        count += CreateHeavyRainPrefab(dir);
        count += CreateSnowPrefab(dir);
        count += CreateStormPrefab(dir);

        return count;
    }

    // ── Weather Prefab Creators ─────────────────────────────────

    static int CreateRainPrefab(string dir)
    {
        string path = $"{dir}/RainParticles.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null) return 0;

        var go = new GameObject("RainParticles");
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startSpeed = 18f;
        main.startSize = 0.03f;
        main.startLifetime = 1.5f;
        main.startColor = new Color(0.6f, 0.7f, 0.9f, 0.6f);
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.maxParticles = 1000;

        var emission = ps.emission;
        emission.rateOverTime = 500f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(30f, 0.1f, 30f);

        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Stretch;
        renderer.lengthScale = 5f;

        PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        Debug.Log("[SetupAllFeatures] Created RainParticles.prefab");
        return 1;
    }

    static int CreateHeavyRainPrefab(string dir)
    {
        string path = $"{dir}/HeavyRainParticles.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null) return 0;

        var go = new GameObject("HeavyRainParticles");
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startSpeed = 22f;
        main.startSize = 0.04f;
        main.startLifetime = 1.2f;
        main.startColor = new Color(0.5f, 0.6f, 0.8f, 0.7f);
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.maxParticles = 3000;

        var emission = ps.emission;
        emission.rateOverTime = 1500f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(35f, 0.1f, 35f);
        shape.rotation = new Vector3(15f, 0f, 0f); // Wind angle

        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Stretch;
        renderer.lengthScale = 6f;

        PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        Debug.Log("[SetupAllFeatures] Created HeavyRainParticles.prefab");
        return 1;
    }

    static int CreateSnowPrefab(string dir)
    {
        string path = $"{dir}/SnowParticles.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null) return 0;

        var go = new GameObject("SnowParticles");
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startSpeed = 3f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.2f);
        main.startLifetime = 4f;
        main.startColor = Color.white;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.maxParticles = 500;

        var emission = ps.emission;
        emission.rateOverTime = 200f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(30f, 0.1f, 30f);

        var rotation = ps.rotationOverLifetime;
        rotation.enabled = true;
        rotation.z = new ParticleSystem.MinMaxCurve(-90f, 90f);

        PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        Debug.Log("[SetupAllFeatures] Created SnowParticles.prefab");
        return 1;
    }

    static int CreateStormPrefab(string dir)
    {
        string path = $"{dir}/StormParticles.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null) return 0;

        var go = new GameObject("StormParticles");
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startSpeed = 25f;
        main.startSize = 0.05f;
        main.startLifetime = 1f;
        main.startColor = new Color(0.4f, 0.45f, 0.55f, 0.8f);
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.maxParticles = 5000;

        var emission = ps.emission;
        emission.rateOverTime = 2000f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(40f, 0.1f, 40f);
        shape.rotation = new Vector3(20f, 0f, 0f); // Strong wind angle

        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Stretch;
        renderer.lengthScale = 7f;

        PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        Debug.Log("[SetupAllFeatures] Created StormParticles.prefab");
        return 1;
    }

    // ── Helpers ──────────────────────────────────────────────────

    static void AddBlendMotion(BlendTree tree, string filename, float posX, float posY)
    {
        var clip = LoadClip(AnimPath, filename);
        if (clip != null)
            tree.AddChild(clip, new Vector2(posX, posY));
        else
            Debug.LogWarning($"[SetupAllFeatures] Missing animation clip: {filename}");
    }

    static AnimationClip LoadClip(string basePath, string filename)
    {
        var path = basePath + filename;
        var objects = AssetDatabase.LoadAllAssetsAtPath(path);
        if (objects == null) return null;

        foreach (var obj in objects)
        {
            if (obj is AnimationClip clip && !clip.name.StartsWith("__preview__"))
                return clip;
        }
        return null;
    }

    // ── Wire Animator to GameConfig ─────────────────────────────

    [MenuItem("Empire2/Wire Animator to GameConfig")]
    public static int WireAnimatorToGameConfig()
    {
        var controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(ControllerPath);
        if (controller == null)
        {
            Debug.LogWarning("[SetupAllFeatures] CharacterAnimator.controller not found. Run Setup Animator Controller first.");
            return 0;
        }

        var configPath = "Assets/_Project/ScriptableObjects/Definitions/Config/GameConfig.asset";
        var config = AssetDatabase.LoadAssetAtPath<Empire2.ScriptableObjects.GameConfig>(configPath);
        if (config == null)
        {
            Debug.LogWarning($"[SetupAllFeatures] GameConfig not found at {configPath}.");
            return 0;
        }

        config.playerAnimatorController = controller;
        EditorUtility.SetDirty(config);
        Debug.Log("[SetupAllFeatures] Wired CharacterAnimator.controller to GameConfig.playerAnimatorController.");
        return 1;
    }
}
#endif
