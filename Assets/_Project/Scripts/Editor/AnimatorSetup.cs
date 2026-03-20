using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

public static class AnimatorSetup
{
    private const string ControllerPath = "Assets/_Project/Art/Animations/CharacterAnimator.controller";
    private const string AnimPath = "Assets/_Project/Art/Animations/";

    [MenuItem("Empire2/Setup Animator Controller")]
    public static void Setup()
    {
        // Create a fresh controller
        var controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);

        // ── Parameters ──────────────────────────────────────────
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
        controller.AddParameter("IsJumping", AnimatorControllerParameterType.Bool);
        controller.AddParameter("IsDead", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);

        var rootStateMachine = controller.layers[0].stateMachine;

        // ── States ──────────────────────────────────────────────
        var idleState = rootStateMachine.AddState("Idle", new Vector3(300, 0, 0));
        var walkState = rootStateMachine.AddState("Walk", new Vector3(300, 80, 0));
        var runState = rootStateMachine.AddState("Run", new Vector3(300, 160, 0));
        var jumpState = rootStateMachine.AddState("Jump", new Vector3(550, 80, 0));
        var deathState = rootStateMachine.AddState("Death", new Vector3(550, 240, 0));
        var attackState = rootStateMachine.AddState("Attack", new Vector3(550, 0, 0));

        rootStateMachine.defaultState = idleState;

        // ── Load animation clips ────────────────────────────────
        idleState.motion = LoadClip("idle.fbx");
        walkState.motion = LoadClip("standard_walk.fbx");
        runState.motion = LoadClip("slow_run.fbx");
        jumpState.motion = LoadClip("standing_jump.fbx");
        deathState.motion = LoadClip("standing_death_forward_01.fbx");
        attackState.motion = LoadClip("sword_and_shield_slash.fbx");

        // ── Transitions ─────────────────────────────────────────

        // Idle → Walk (speed > 0.1)
        var idleToWalk = idleState.AddTransition(walkState);
        idleToWalk.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        idleToWalk.hasExitTime = false;
        idleToWalk.duration = 0.15f;

        // Walk → Idle (speed < 0.1)
        var walkToIdle = walkState.AddTransition(idleState);
        walkToIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        walkToIdle.hasExitTime = false;
        walkToIdle.duration = 0.15f;

        // Walk → Run (speed > 0.6)
        var walkToRun = walkState.AddTransition(runState);
        walkToRun.AddCondition(AnimatorConditionMode.Greater, 0.6f, "Speed");
        walkToRun.hasExitTime = false;
        walkToRun.duration = 0.15f;

        // Run → Walk (speed < 0.6)
        var runToWalk = runState.AddTransition(walkState);
        runToWalk.AddCondition(AnimatorConditionMode.Less, 0.6f, "Speed");
        runToWalk.hasExitTime = false;
        runToWalk.duration = 0.15f;

        // Run → Idle (speed < 0.1)
        var runToIdle = runState.AddTransition(idleState);
        runToIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        runToIdle.hasExitTime = false;
        runToIdle.duration = 0.15f;

        // Any → Jump (IsJumping true)
        var anyToJump = rootStateMachine.AddAnyStateTransition(jumpState);
        anyToJump.AddCondition(AnimatorConditionMode.If, 0, "IsJumping");
        anyToJump.hasExitTime = false;
        anyToJump.duration = 0.1f;
        anyToJump.canTransitionToSelf = false;

        // Jump → Idle (IsGrounded true, after exit time)
        var jumpToIdle = jumpState.AddTransition(idleState);
        jumpToIdle.AddCondition(AnimatorConditionMode.If, 0, "IsGrounded");
        jumpToIdle.hasExitTime = true;
        jumpToIdle.exitTime = 0.8f;
        jumpToIdle.duration = 0.15f;

        // Any → Attack (trigger)
        var anyToAttack = rootStateMachine.AddAnyStateTransition(attackState);
        anyToAttack.AddCondition(AnimatorConditionMode.If, 0, "Attack");
        anyToAttack.hasExitTime = false;
        anyToAttack.duration = 0.1f;
        anyToAttack.canTransitionToSelf = false;

        // Attack → Idle (after exit time)
        var attackToIdle = attackState.AddTransition(idleState);
        attackToIdle.hasExitTime = true;
        attackToIdle.exitTime = 0.9f;
        attackToIdle.duration = 0.15f;

        // Any → Death (IsDead true)
        var anyToDeath = rootStateMachine.AddAnyStateTransition(deathState);
        anyToDeath.AddCondition(AnimatorConditionMode.If, 0, "IsDead");
        anyToDeath.hasExitTime = false;
        anyToDeath.duration = 0.2f;
        anyToDeath.canTransitionToSelf = false;

        // ── Save ────────────────────────────────────────────────
        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        Debug.Log("[AnimatorSetup] Animator Controller created with Idle/Walk/Run/Jump/Attack/Death states.");
    }

    static AnimationClip LoadClip(string filename)
    {
        var path = AnimPath + filename;
        // FBX files contain clips as sub-assets
        var objects = AssetDatabase.LoadAllAssetsAtPath(path);
        foreach (var obj in objects)
        {
            if (obj is AnimationClip clip && !clip.name.StartsWith("__preview__"))
                return clip;
        }

        Debug.LogWarning($"[AnimatorSetup] No clip found in {path}");
        return null;
    }
}
