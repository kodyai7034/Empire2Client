using Mirror;
using Empire2.Shared.Events;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// Click-to-target system. Client detects clicks and raycasts, server validates and sets target.
    /// Lives in NetworkBehaviours (same as PlayerMovement) because it needs both client input
    /// and server authority on the same component.
    ///
    /// Pattern: client Update() → raycast → [Command] → server validates → [SyncVar] propagates
    /// → hook fires on client → EventBus publishes for UI.
    /// </summary>
    [RequireComponent(typeof(PlayerCharacter))]
    public class PlayerTargeting : NetworkBehaviour
    {
        [Header("Targeting")]
        [SerializeField] private float maxTargetRange = 50f;

        [SyncVar(hook = nameof(OnTargetChanged))]
        private NetworkIdentity syncTarget;

        /// <summary>Current target's NetworkIdentity. Null = no target. Readable on client and server.</summary>
        public NetworkIdentity CurrentTarget => syncTarget;

        private Camera mainCamera;

        // ── Client lifecycle ────────────────────────────────────

        public override void OnStartLocalPlayer()
        {
            base.OnStartLocalPlayer();
            mainCamera = Camera.main;
        }

        private void Update()
        {
            if (!isLocalPlayer) return;
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
                if (mainCamera == null) return;
            }

            if (UnityEngine.Input.GetMouseButtonDown(0))
            {
                bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                if (overUI)
                    return;

                HandleClick();
            }

            // Right-click: loot corpse (EQ-style)
            if (UnityEngine.Input.GetMouseButtonDown(1))
            {
                bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                if (!overUI)
                    HandleRightClick();
            }

            if (UnityEngine.Input.GetKeyDown(KeyCode.Escape) && syncTarget != null)
            {
                CmdClearTarget();
            }
        }

        private void HandleClick()
        {
            var ray = mainCamera.ScreenPointToRay(UnityEngine.Input.mousePosition);

            if (Physics.Raycast(ray, out var hit, maxTargetRange))
            {
                var identity = hit.collider.GetComponentInParent<NetworkIdentity>();
                if (identity != null)
                {
                    CmdRequestTarget(identity);
                    return;
                }
            }

            // Clicked empty space — clear target
            if (syncTarget != null)
                CmdClearTarget();
        }

        private void HandleRightClick()
        {
            var ray = mainCamera.ScreenPointToRay(UnityEngine.Input.mousePosition);

            if (Physics.Raycast(ray, out var hit, maxTargetRange))
            {
                var identity = hit.collider.GetComponentInParent<NetworkIdentity>();
                if (identity != null)
                {
                    // Request loot window — server validates if corpse has loot
                    var inventory = GetComponent<PlayerInventory>();
                    if (inventory != null)
                        inventory.CmdRequestLootWindow(identity.netId);
                }
            }
        }

        // ── SyncVar hook (fires on client when target changes) ──

        private void OnTargetChanged(NetworkIdentity oldTarget, NetworkIdentity newTarget)
        {
            if (!isLocalPlayer) return;

            if (oldTarget != null)
                EventBus.Publish(new EntityTargetClearedEvent(netId));

            if (newTarget != null)
                EventBus.Publish(new EntityTargetedEvent(netId, newTarget.netId));
        }

        // ── Commands (execute on server) ────────────────────────

        [Command]
        private void CmdRequestTarget(NetworkIdentity target)
        {
            if (target == null) return;

            // Validate: in range?
            float distance = Vector3.Distance(transform.position, target.transform.position);
            if (distance > maxTargetRange)
            {
                TargetRpcTargetRejected("Target out of range.");
                return;
            }

            // Valid — set SyncVar (triggers hook on remote clients)
            var oldTarget = syncTarget;
            syncTarget = target;

            // In host mode, SyncVar hooks don't fire for the host player when
            // the server sets the value directly. Manually invoke the hook.
            if (isLocalPlayer)
                OnTargetChanged(oldTarget, target);
        }

        [Command]
        private void CmdClearTarget()
        {
            var oldTarget = syncTarget;
            syncTarget = null;

            if (isLocalPlayer)
                OnTargetChanged(oldTarget, null);
        }

        // ── Server-side forced clear ────────────────────────────

        /// <summary>
        /// Server forcefully clears this player's target.
        /// Called when target entity is destroyed, player dies, or player disconnects.
        /// </summary>
        [Server]
        public void ServerClearTarget()
        {
            syncTarget = null;
        }

        // ── TargetRpc (server → owning client) ──────────────────

        [TargetRpc]
        private void TargetRpcTargetRejected(string reason)
        {
            Debug.Log($"[Targeting] Rejected: {reason}");
        }
    }
}
