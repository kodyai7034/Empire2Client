using Mirror;
using Empire2.Shared.Data;
using Empire2.Shared.Events;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(EntityStateMachine))]
    public class PlayerMovement : NetworkBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 6f;
        [SerializeField] private float jumpForce = 8f;
        [SerializeField] private float gravity = -20f;

        [Header("Server Validation")]
        [SerializeField] private float speedToleranceMultiplier = 3f;
        [SerializeField] private float maxTeleportDistance = 50f;

        [Header("Animation")]
        [SerializeField] private float animSmoothTime = 0.1f;

        [SyncVar] private Vector3 syncPosition;
        [SyncVar] private float syncRotationY;
        [SyncVar] private float syncSpeed;
        [SyncVar] private bool syncGrounded;
        [SyncVar] private float syncMoveX;
        [SyncVar] private float syncMoveZ;
        [SyncVar] private bool syncIsJumping;
        [SyncVar] private bool syncIsSitting;
        [SyncVar(hook = nameof(OnEmoteIndexChanged))]
        private int syncEmoteIndex = -1;
        [SyncVar] private float syncWeatherSpeedMul = 1f;

        private CharacterController controller;
        private Animator animator;
        private Vector3 velocity;
        private bool isGrounded;
        private float currentSpeed;
        private float localMoveX;
        private float localMoveZ;

        // Smoothed values for animation blending
        private float smoothMoveX;
        private float smoothMoveZ;
        private float smoothSpeed;

        // Server-only: last validated position for anti-cheat
        private Vector3 lastValidatedPosition;
        private float lastValidationTime;
        private float accumulatedDistance; // Distance since last full validation

        // Animator parameter hashes (cached for performance)
        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
        private static readonly int IsJumpingHash = Animator.StringToHash("IsJumping");
        private static readonly int MoveXHash = Animator.StringToHash("MoveX");
        private static readonly int MoveZHash = Animator.StringToHash("MoveZ");
        private static readonly int IsDeadHash = Animator.StringToHash("IsDead");
        private static readonly int IsSittingHash = Animator.StringToHash("IsSitting");
        private static readonly int EmoteIndexHash = Animator.StringToHash("EmoteIndex");

        // Animator layer indices
        private const int BaseLayer = 0;
        private const int UpperBodyLayer = 1;
        private const int FullBodyOverrideLayer = 2;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            EventBus.Subscribe<StateChangedEvent>(OnStateChanged);
        }

        private void OnDestroy()
        {
            EventBus.Unsubscribe<StateChangedEvent>(OnStateChanged);
        }

        public override void OnStartServer()
        {
            base.OnStartServer();
            lastValidatedPosition = transform.position;
            lastValidationTime = Time.time;
        }

        public override void OnStartLocalPlayer()
        {
            base.OnStartLocalPlayer();

            // Ensure we're above terrain — gravity will handle landing
            var terrain = Terrain.activeTerrain;
            float terrainY = terrain != null
                ? terrain.SampleHeight(transform.position) + terrain.transform.position.y
                : -999f;

            float targetY = terrain != null ? terrainY + 5f : 50f;
            if (transform.position.y < targetY)
            {
                var pos = transform.position;
                pos.y = targetY;
                transform.position = pos;
            }
        }

        private void Update()
        {
            // Find animator if not cached (model spawns after we do)
            if (animator == null)
            {
                var model = GetComponent<PlayerModel>();
                if (model != null && model.CurrentModel != null)
                    animator = model.CurrentModel.GetComponent<Animator>();
            }

            if (isLocalPlayer)
            {
                HandleClientInput();
                UpdateAnimator(localMoveX, localMoveZ, currentSpeed, isGrounded);
            }
            else
            {
                // Interpolate remote players
                transform.position = Vector3.Lerp(transform.position, syncPosition, Time.deltaTime * 10f);
                transform.rotation = Quaternion.Euler(0f, syncRotationY, 0f);
                UpdateAnimator(syncMoveX, syncMoveZ, syncSpeed, syncGrounded);
            }
        }

        private EntityStateMachine stateMachine;

        private void CacheStateMachine()
        {
            if (stateMachine == null)
                stateMachine = GetComponent<EntityStateMachine>();
        }

        private void HandleClientInput()
        {
            // Sit toggle: X key
            if (UnityEngine.Input.GetKeyDown(KeyCode.X))
            {
                CmdToggleSit();
                return;
            }

            // Block movement input while sitting
            CacheStateMachine();
            if (stateMachine != null && stateMachine.CurrentState == EntityState.Sitting)
                return;

            float h = UnityEngine.Input.GetAxisRaw("Horizontal");
            float v = UnityEngine.Input.GetAxisRaw("Vertical");

            // Store raw input for blend tree (before camera rotation)
            localMoveX = h;
            localMoveZ = v;

            Vector3 moveDir = new Vector3(h, 0f, v).normalized;

            // Rotate movement by camera direction
            if (Camera.main != null)
            {
                var camForward = Camera.main.transform.forward;
                var camRight = Camera.main.transform.right;
                camForward.y = 0f;
                camRight.y = 0f;
                camForward.Normalize();
                camRight.Normalize();
                moveDir = camForward * v + camRight * h;
                moveDir = Vector3.ClampMagnitude(moveDir, 1f);
            }

            // Face movement direction
            if (moveDir.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(moveDir);

            isGrounded = controller.isGrounded;
            if (isGrounded && velocity.y < 0f)
                velocity.y = -2f;

            bool jumped = false;
            if (UnityEngine.Input.GetButtonDown("Jump") && isGrounded)
            {
                velocity.y = jumpForce;
                jumped = true;
            }

            velocity.y += gravity * Time.deltaTime;

            // Apply speed modifiers (server-authoritative via SyncVars)
            float effectiveSpeed = moveSpeed * syncWeatherSpeedMul;
            if (isInWater) effectiveSpeed *= swimSpeedMultiplier;

            Vector3 finalMove = moveDir * effectiveSpeed + Vector3.up * velocity.y;
            controller.Move(finalMove * Time.deltaTime);

            // Normalized speed (0 = idle, ~0.5 = walk, 1 = run)
            currentSpeed = moveDir.magnitude;

            // Trigger jump animation
            if (jumped && animator != null)
                animator.SetBool(IsJumpingHash, true);
            else if (isGrounded && animator != null)
                animator.SetBool(IsJumpingHash, false);

            // Clear emote on movement input
            if ((Mathf.Abs(h) > 0.01f || Mathf.Abs(v) > 0.01f) && syncEmoteIndex > -1)
                CmdClearEmote();

            CmdUpdateState(transform.position, transform.eulerAngles.y,
                currentSpeed, isGrounded, localMoveX, localMoveZ,
                !isGrounded && velocity.y > 0f);
        }

        private void UpdateAnimator(float moveX, float moveZ, float speed, bool grounded)
        {
            if (animator == null) return;

            // Smooth values to prevent jerky transitions
            smoothMoveX = Mathf.Lerp(smoothMoveX, moveX, Time.deltaTime / Mathf.Max(animSmoothTime, 0.01f));
            smoothMoveZ = Mathf.Lerp(smoothMoveZ, moveZ, Time.deltaTime / Mathf.Max(animSmoothTime, 0.01f));
            smoothSpeed = Mathf.Lerp(smoothSpeed, speed, Time.deltaTime / Mathf.Max(animSmoothTime, 0.01f));

            animator.SetFloat(MoveXHash, smoothMoveX);
            animator.SetFloat(MoveZHash, smoothMoveZ);
            animator.SetFloat(SpeedHash, smoothSpeed);
            animator.SetBool(IsGroundedHash, grounded);
        }

        [Command]
        private void CmdUpdateState(Vector3 position, float rotationY, float speed,
            bool grounded, float moveX, float moveZ, bool jumping)
        {
            // Validate movement server-side
            if (!ValidateMovement(position))
            {
                // Snap client back to last known good position
                TargetCorrectPosition(connectionToClient, lastValidatedPosition);
                return;
            }

            lastValidatedPosition = position;
            lastValidationTime = Time.time;

            // Clamp client-provided values before writing to SyncVars (prevent cosmetic spoofing)
            speed = Mathf.Clamp01(speed);
            moveX = Mathf.Clamp(moveX, -1f, 1f);
            moveZ = Mathf.Clamp(moveZ, -1f, 1f);
            rotationY = Mathf.Repeat(rotationY, 360f);

            // Update SyncVars for remote clients to interpolate from
            syncPosition = position;
            syncRotationY = rotationY;
            syncSpeed = speed;
            syncGrounded = grounded;
            syncMoveX = moveX;
            syncMoveZ = moveZ;
            syncIsJumping = jumping;

            // In Host mode, server and client share the same GameObject.
            // The local player's CharacterController is the authority on position —
            // writing transform.position here would overwrite it with a stale value,
            // causing rubber-banding. Only set transform for dedicated server
            // (where there is no local CharacterController on this object).
            if (!isClient)
            {
                transform.position = position;
                transform.rotation = Quaternion.Euler(0f, rotationY, 0f);
            }
        }

        /// <summary>
        /// Server-side movement validation. Rejects teleportation and speed hacks.
        /// Returns false if the move is invalid.
        /// </summary>
        [Server]
        private bool ValidateMovement(Vector3 newPosition)
        {
            // Skip validation on first update (lastValidatedPosition not yet set)
            if (lastValidationTime <= 0f)
                return true;

            float distance = Vector3.Distance(lastValidatedPosition, newPosition);
            float elapsed = Time.time - lastValidationTime;

            // Accumulate distance for rapid updates — validate when enough time has passed
            if (elapsed < 0.05f)
            {
                accumulatedDistance += distance;
                lastValidatedPosition = newPosition;
                return true;
            }

            // Include accumulated distance from rapid updates
            distance += accumulatedDistance;
            accumulatedDistance = 0f;

            // Reject obvious teleports
            if (distance > maxTeleportDistance)
            {
                Debug.LogWarning($"[Movement] Teleport rejected for {netId}: {distance:F1}m (max {maxTeleportDistance}m)");
                return false;
            }

            // Reject speed hacks: distance must be within effective speed * elapsed * tolerance
            float validationSpeed = moveSpeed * syncWeatherSpeedMul;
            if (isInWater) validationSpeed *= swimSpeedMultiplier;
            float maxAllowedDistance = validationSpeed * elapsed * speedToleranceMultiplier;
            if (distance > maxAllowedDistance)
            {
                Debug.LogWarning($"[Movement] Speed violation for {netId}: {distance:F1}m in {elapsed:F2}s (max {maxAllowedDistance:F1}m)");
                return false;
            }

            return true;
        }

        [TargetRpc]
        private void TargetCorrectPosition(NetworkConnectionToClient target, Vector3 correctedPosition)
        {
            // Client snaps back to server-validated position
            transform.position = correctedPosition;
        }

        // ── Water ──────────────────────────────────────────────

        [SyncVar] private bool isInWater;
        private WaterVolume currentWaterVolume;

        [SerializeField] private float swimSpeedMultiplier = 0.6f;

        /// <summary>Called by WaterVolume trigger on server when player enters water.</summary>
        [Server]
        public void EnterWater(WaterVolume volume)
        {
            isInWater = true;
            currentWaterVolume = volume;
        }

        /// <summary>Called by WaterVolume trigger on server when player exits water.</summary>
        [Server]
        public void ExitWater()
        {
            isInWater = false;
            currentWaterVolume = null;
        }

        // ── Sit/Stand Toggle ───────────────────────────────────

        [Command]
        private void CmdToggleSit()
        {
            CacheStateMachine();
            var esm = stateMachine;
            if (esm == null) return;

            if (esm.CurrentState == EntityState.Sitting)
            {
                esm.TryTransition(EntityState.Idle);
            }
            else if (esm.CanPerformAction(EntityAction.Sit))
            {
                esm.TryTransition(EntityState.Sitting);
            }
        }

        // ── State Change Animation ─────────────────────────────

        private void OnStateChanged(StateChangedEvent evt)
        {
            // Only handle our own state changes
            if (!isClient || netId != evt.EntityNetId) return;

            bool sitting = (EntityState)evt.NewState == EntityState.Sitting;
            bool dead = (EntityState)evt.NewState == EntityState.Dead;

            if (animator != null)
            {
                animator.SetBool(IsSittingHash, sitting);
                animator.SetBool(IsDeadHash, dead);

                // Full body override layer: active for sitting or death
                if (sitting || dead)
                    SetLayerWeight(FullBodyOverrideLayer, 1f);
                else if ((EntityState)evt.OldState == EntityState.Sitting ||
                         (EntityState)evt.OldState == EntityState.Dead)
                    SetLayerWeight(FullBodyOverrideLayer, 0f);
            }
        }

        // ── Emote Animation ────────────────────────────────────

        /// <summary>Server method: trigger emote animation on all clients via SyncVar.</summary>
        [Server]
        public void ServerPlayEmote(int emoteIndex)
        {
            if (emoteIndex < 0 || emoteIndex > 9) return;
            syncEmoteIndex = emoteIndex;
        }

        [Command]
        private void CmdClearEmote()
        {
            syncEmoteIndex = -1;
        }

        private void OnEmoteIndexChanged(int oldValue, int newValue)
        {
            if (animator == null) return;

            if (newValue > -1)
            {
                animator.SetInteger(EmoteIndexHash, newValue);
                SetLayerWeight(FullBodyOverrideLayer, 1f);
            }
            else
            {
                animator.SetInteger(EmoteIndexHash, -1);
                // Only reset layer if not sitting or dead
                CacheStateMachine();
                if (stateMachine != null &&
                    stateMachine.CurrentState != EntityState.Sitting &&
                    stateMachine.CurrentState != EntityState.Dead)
                {
                    SetLayerWeight(FullBodyOverrideLayer, 0f);
                }
            }
        }

        // ── Weather Effects ─────────────────────────────────────

        /// <summary>Called by ZoneWeatherManager (Server) to set weather speed modifier.</summary>
        [Server]
        public void SetWeatherSpeedMultiplier(float multiplier)
        {
            syncWeatherSpeedMul = multiplier;
        }

        // ── Layer Weight Helper ────────────────────────────────

        private void SetLayerWeight(int layerIndex, float weight)
        {
            if (animator != null && layerIndex < animator.layerCount)
                animator.SetLayerWeight(layerIndex, weight);
        }
    }
}
