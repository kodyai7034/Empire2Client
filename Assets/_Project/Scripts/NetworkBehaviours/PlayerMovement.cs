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

        [SyncVar] private Vector3 syncPosition;
        [SyncVar] private float syncRotationY;
        [SyncVar] private float syncSpeed;
        [SyncVar] private bool syncGrounded;

        private CharacterController controller;
        private Animator animator;
        private Vector3 velocity;
        private bool isGrounded;
        private float currentSpeed;

        // Server-only: last validated position for anti-cheat
        private Vector3 lastValidatedPosition;
        private float lastValidationTime;

        // Animator parameter hashes (cached for performance)
        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
        private static readonly int IsJumpingHash = Animator.StringToHash("IsJumping");

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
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

            if (transform.position.y < 2f)
            {
                var pos = transform.position;
                pos.y = 5f;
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
                UpdateAnimator(currentSpeed, isGrounded);
            }
            else
            {
                // Interpolate remote players
                transform.position = Vector3.Lerp(transform.position, syncPosition, Time.deltaTime * 10f);
                transform.rotation = Quaternion.Euler(0f, syncRotationY, 0f);
                UpdateAnimator(syncSpeed, syncGrounded);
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

            Vector3 finalMove = moveDir * moveSpeed + Vector3.up * velocity.y;
            controller.Move(finalMove * Time.deltaTime);

            // Normalized speed (0 = idle, ~0.5 = walk, 1 = run)
            currentSpeed = moveDir.magnitude;

            // Trigger jump animation
            if (jumped && animator != null)
                animator.SetBool(IsJumpingHash, true);
            else if (isGrounded && animator != null)
                animator.SetBool(IsJumpingHash, false);

            CmdUpdateState(transform.position, transform.eulerAngles.y, currentSpeed, isGrounded);
        }

        private void UpdateAnimator(float speed, bool grounded)
        {
            if (animator == null) return;
            animator.SetFloat(SpeedHash, speed);
            animator.SetBool(IsGroundedHash, grounded);
        }

        [Command]
        private void CmdUpdateState(Vector3 position, float rotationY, float speed, bool grounded)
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

            // Update SyncVars for remote clients to interpolate from
            syncPosition = position;
            syncRotationY = rotationY;
            syncSpeed = speed;
            syncGrounded = grounded;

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

            float elapsed = Time.time - lastValidationTime;
            // Minimum elapsed floor — in host mode, Commands arrive at frame rate
            // which can produce very small deltas that cause false positives
            if (elapsed < 0.05f)
                return true;

            float distance = Vector3.Distance(lastValidatedPosition, newPosition);

            // Reject obvious teleports
            if (distance > maxTeleportDistance)
            {
                Debug.LogWarning($"[Movement] Teleport rejected for {netId}: {distance:F1}m (max {maxTeleportDistance}m)");
                return false;
            }

            // Reject speed hacks: distance must be within moveSpeed * elapsed * tolerance
            float maxAllowedDistance = moveSpeed * elapsed * speedToleranceMultiplier;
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

        private bool isInWater;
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
            var esm = GetComponent<EntityStateMachine>();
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
    }
}
