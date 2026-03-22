# Empire2 — Animation System Reference

## Overview

Player animations use a **3-layer Mecanim Animator Controller** (`CharacterAnimator.controller`) shared across all race models. The controller is assigned at runtime by `PlayerModel.SpawnModel()` via `GameConfig.playerAnimatorController`. Movement is driven by `CharacterController` — animations are cosmetic only (no root motion).

## Architecture

```
GameConfig.playerAnimatorController (ScriptableObject reference)
    ↓ read at runtime
PlayerModel.SpawnModel() → assigns controller to model Animator
    ↓
PlayerMovement.Update() → sets animator parameters each frame
    ↓
Animator Controller (3 layers) → plays animations
```

### Key Rule: Animations Never Move the Player

The `CharacterController` owns all movement. Animation root motion is **completely disabled**:
- `animator.applyRootMotion = false` (set in `PlayerModel.SpawnModel()`)
- All locomotion clips have Hips XZ displacement stripped (see Import Pipeline below)
- Import settings bake root transform position into pose

If an animation moves the character, the animation is broken — not the movement code.

## Animator Controller Structure

**Asset**: `Assets/_Project/Art/Animations/CharacterAnimator.controller`
**Created by**: `Empire2 > Setup Animator Controller (3-Layer)` (editor script: `SetupAllFeatures.cs`)

### Parameters

| Parameter | Type | Set By | Purpose |
|-----------|------|--------|---------|
| `Speed` | Float | PlayerMovement | 0=idle, ~0.5=walk, 1=run |
| `MoveX` | Float | PlayerMovement | -1=strafe left, 1=strafe right |
| `MoveZ` | Float | PlayerMovement | -1=backwards, 1=forward |
| `IsGrounded` | Bool | PlayerMovement | CharacterController.isGrounded |
| `IsJumping` | Bool | PlayerMovement | Jump button pressed |
| `IsDead` | Bool | PlayerCombat | HP reached 0 |
| `IsSitting` | Bool | PlayerMovement | X key toggle |
| `Attack` | Trigger | PlayerCombat | Melee auto-attack |
| `CastTrigger` | Trigger | PlayerAbilities | Spell cast start |
| `EmoteIndex` | Int | PlayerMovement | -1=none, 0-9=emote animations |

### Layer 0: Base (Locomotion) — Weight 1.0

**2D Freeform Directional Blend Tree** driven by `MoveX` and `MoveZ`:

| Clip | Position (X, Y) | File |
|------|-----------------|------|
| Idle | (0, 0) | `idle.fbx` |
| Walk | (0, 0.5) | `standard_walk.fbx` |
| Run | (0, 1) | `slow_run.fbx` |
| Walk Back | (0, -1) | `walking_backwards.fbx` |
| Strafe Left | (-1, 0) | `left_strafe_walking.fbx` |
| Strafe Right | (1, 0) | `right_strafe_walking.fbx` |

**States**: Locomotion (default) ↔ Jump (IsJumping/IsGrounded transitions)

### Layer 1: Upper Body (Override) — Default Weight 0

Override layer for combat animations that play on the upper body while legs keep running.

**States**: Empty (default) → MeleeAttack (Attack trigger) → Empty | SpellCast (CastTrigger) → Empty

### Layer 2: Full Body Override — Default Weight 0

Override layer for full-body states that replace all locomotion.

**States**: Empty (default) → Death (IsDead) | Sitting (IsSitting) | Emotes (EmoteIndex)

## Animation Clips

### Locomotion (looping)

| File | Clip Name | Source |
|------|-----------|--------|
| `idle.fbx` | Idle | Mixamo |
| `standard_walk.fbx` | Walk | Mixamo |
| `slow_run.fbx` | Run | Mixamo |
| `left_strafe_walking.fbx` | StrafeLeft | Mixamo |
| `right_strafe_walking.fbx` | StrafeRight | Mixamo |
| `walking_backwards.fbx` | WalkBack | Mixamo |

### One-shot (non-looping)

| File | Clip Name | Source |
|------|-----------|--------|
| `standing_jump.fbx` | Jump | Mixamo |
| `sword_and_shield_slash.fbx` | MeleeAttack | Mixamo |
| `standing_1h_magic_attack_01.fbx` | MagicAttack | Mixamo |
| `standing_death_forward_01.fbx` | Death | Mixamo |
| `sitting_idle.fbx` | Sitting | Mixamo |

### Emotes (non-looping, in `Emotes/` subdirectory)

`bow.fbx`, `cheering.fbx`, `crying.fbx`, `happy_hand_gesture.fbx`, `hip_hop_dancing.fbx`, `nod.fbx`, `pointing.fbx`, `salute.fbx`, `shrug.fbx`

## Import Pipeline

Mixamo FBX animations require specific import configuration to work with CharacterController movement. **Three editor scripts** handle this in sequence:

### Step 1: Configure Animation Imports

**Menu**: `Empire2 > Configure Animation Imports`
**Script**: `AnimationImportSetup.cs`

Sets the ModelImporter clip settings for each FBX:
- **Rig type**: Humanoid (enables retargeting across race models)
- **Loop**: enabled for locomotion, disabled for one-shots
- **Root Transform Rotation**: bake into pose (`lockRootRotation = true`)
- **Root Transform Position Y**: bake into pose, height from feet (`lockRootHeightY = true`, `heightFromFeet = true`)
- **Root Transform Position XZ**: bake into pose (`lockRootPositionXZ = true`)

### Step 2: Fix Mixamo In-Place Animations

**Menu**: `Empire2 > Fix Mixamo In-Place Animations`
**Script**: `MixamoInPlaceFixer.cs`

**Critical step.** Even with import settings baking root motion, Mixamo clips can still have hip bone displacement that leaks through Unity's humanoid retargeting. This script directly modifies the animation curves:

- Finds `mixamorig:Hips` bone position curves (X and Z)
- Flattens them to the first frame's value (removes all drift)
- Result: character plays animation perfectly in-place

**Applies to all locomotion clips**: idle, walk, run, strafe left, strafe right, walk backwards.

**Symptoms if skipped**: Character walks forward a few feet during the animation, then snaps back to their actual position when the clip loops. Most visible on walk and run clips.

### Step 3: Setup Animator Controller

**Menu**: `Empire2 > Setup Animator Controller (3-Layer)`
**Script**: `SetupAllFeatures.cs`

Deletes and recreates `CharacterAnimator.controller` with all 3 layers, blend trees, states, and transitions. Uses the clips that were configured in steps 1-2.

**WARNING**: This deletes the old controller asset and creates a new one. Any ScriptableObject references to the controller (like `GameConfig.playerAnimatorController`) will break. Always run Step 4 after this.

### Step 4: Wire Animator to GameConfig

**Menu**: `Empire2 > Wire Animator to GameConfig`
**Script**: `SetupAllFeatures.cs`

Re-links the newly created controller to `GameConfig.playerAnimatorController`. Without this, `PlayerModel.SpawnModel()` can't find the controller and models spawn with no animations.

### All-in-One

**Menu**: `Empire2 > Setup All New Features`

Runs steps 3 + 4 together (plus scene interest management and weather prefabs). Does NOT run steps 1-2, which should be run separately when animation clips are added or re-downloaded from Mixamo.

## Runtime Flow

### Model Spawning (`PlayerModel.cs`)

1. `OnStartClient()` → `SpawnModel(race)`
2. Looks up model prefab from `RaceDefinition` (supports class-specific overrides via `GetModelForClass()`)
3. Instantiates model as child of player transform at local origin
4. Gets or adds `Animator` component on the model
5. Assigns `GameConfig.playerAnimatorController` to the animator
6. Sets `applyRootMotion = false`
7. Adds `RootMotionDisabler` component as safety net

### Animation Driving (`PlayerMovement.cs`)

1. `Update()` caches animator reference from `PlayerModel.CurrentModel` (model spawns after PlayerMovement)
2. Local player: `HandleClientInput()` computes `localMoveX`, `localMoveZ`, `currentSpeed`
3. Remote players: reads from SyncVars `syncMoveX`, `syncMoveZ`, `syncSpeed`
4. `UpdateAnimator()` smooths values via `Mathf.Lerp` and sets parameters

### Parameter Hash Caching

All animator parameter names are cached as static hashes for performance:
```csharp
private static readonly int SpeedHash = Animator.StringToHash("Speed");
// ... etc
```

## Troubleshooting

### No animations playing
1. Check Unity Console for `[PlayerModel] No playerAnimatorController on GameConfig!`
2. Run `Empire2 > Wire Animator to GameConfig`
3. Verify `GameConfig` asset has the controller field filled in Inspector

### Character slides/drifts during walk animation
1. Run `Empire2 > Fix Mixamo In-Place Animations`
2. Then `Empire2 > Setup Animator Controller (3-Layer)`
3. Then `Empire2 > Wire Animator to GameConfig`

### Character sinks into ground during strafe
1. Strafe clips missing from `AnimationImportSetup.cs` — add them
2. Strafe clips missing from `MixamoInPlaceFixer.cs` — add them
3. Re-run the full import pipeline (steps 1-4)

### Animator controller reference breaks after rebuild
The "Setup Animator Controller (3-Layer)" menu item deletes and recreates the .controller asset. This breaks any serialized references. Always run "Wire Animator to GameConfig" afterward.

### Adding new animation clips
1. Download from Mixamo as FBX (with skin if new model, without skin if clip only)
2. Place in `Assets/_Project/Art/Animations/` (or `Emotes/` subdirectory)
3. Add to `AnimationImportSetup.cs` — `ConfigureClip("filename.fbx", "ClipName", loop: true/false)`
4. If locomotion clip: add to `MixamoInPlaceFixer.cs` `ClipsToFix` array
5. If it needs a blend tree position or new state: update `SetupAllFeatures.SetupAnimatorController()`
6. Run the full pipeline: Configure Imports → Fix In-Place → Setup Controller → Wire to GameConfig

### Adding new animator parameters
1. Add parameter in `SetupAllFeatures.SetupAnimatorController()`
2. Add hash cache in `PlayerMovement.cs`: `private static readonly int MyParamHash = Animator.StringToHash("MyParam");`
3. Set the parameter in `UpdateAnimator()` or the relevant method
4. If networked: add a SyncVar for remote player sync

## File Reference

| File | Purpose |
|------|---------|
| `Assets/_Project/Art/Animations/CharacterAnimator.controller` | The shared animator controller asset |
| `Assets/_Project/Art/Animations/*.fbx` | Animation clip source files |
| `Assets/_Project/Art/Animations/Emotes/*.fbx` | Emote animation clips |
| `Assets/_Project/Scripts/NetworkBehaviours/PlayerModel.cs` | Spawns race model, assigns controller |
| `Assets/_Project/Scripts/NetworkBehaviours/PlayerMovement.cs` | Drives animator parameters from input/SyncVars |
| `Assets/_Project/Scripts/NetworkBehaviours/PlayerCombat.cs` | Sets Attack trigger, IsDead, layer weights |
| `Assets/_Project/Scripts/ScriptableObjects/Scripts/GameConfig.cs` | Holds `playerAnimatorController` reference |
| `Assets/_Project/Scripts/ScriptableObjects/Scripts/RaceDefinition.cs` | Model prefab + class overrides per race |
| `Assets/_Project/Scripts/Editor/AnimationImportSetup.cs` | Configures FBX import settings |
| `Assets/_Project/Scripts/Editor/MixamoInPlaceFixer.cs` | Strips Hips XZ displacement from curves |
| `Assets/_Project/Scripts/Editor/SetupAllFeatures.cs` | Creates animator controller + wires to GameConfig |
