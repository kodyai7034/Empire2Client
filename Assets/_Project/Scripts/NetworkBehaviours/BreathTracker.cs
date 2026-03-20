using Mirror;
using Empire2.Shared.Data;
using Empire2.Shared.Events;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// Tracks breath while underwater. Server-authoritative.
    /// When breath runs out, applies drowning damage via PlayerResources.
    /// Syncs breath percentage to client for HUD display.
    /// </summary>
    [RequireComponent(typeof(PlayerResources))]
    public class BreathTracker : NetworkBehaviour
    {
        [Header("Breath Config")]
        [SerializeField] private float maxBreathSeconds = 60f;
        [SerializeField] private float refillRate = 2f; // Refills 2x faster than depletion
        [SerializeField] private float drowningDamagePercent = 0.1f; // 10% max HP per tick
        [SerializeField] private float drowningTickInterval = 3f;

        [SyncVar] public float breathPercent = 1f; // 1 = full, 0 = drowning

        private float currentBreath;
        private float drowningTimer;
        private bool isSubmerged;
        private PlayerResources playerResources;

        private void Awake()
        {
            playerResources = GetComponent<PlayerResources>();
            currentBreath = maxBreathSeconds;
        }

        public override void OnStartServer()
        {
            base.OnStartServer();
            EventBus.Subscribe<ServerTickEvent>(OnServerTick);
        }

        public override void OnStopServer()
        {
            EventBus.Unsubscribe<ServerTickEvent>(OnServerTick);
            base.OnStopServer();
        }

        [Server]
        public void SetSubmerged(bool submerged)
        {
            isSubmerged = submerged;
            if (!submerged)
                drowningTimer = 0f;
        }

        private void OnServerTick(ServerTickEvent evt)
        {
            if (isSubmerged)
            {
                currentBreath -= evt.DeltaTime;
                if (currentBreath <= 0f)
                {
                    currentBreath = 0f;
                    // Drowning damage
                    drowningTimer -= evt.DeltaTime;
                    if (drowningTimer <= 0f)
                    {
                        int damage = Mathf.Max(1, (int)(playerResources.maxHP * drowningDamagePercent));
                        playerResources.ModifyHP(-damage);
                        drowningTimer = drowningTickInterval;

                        EventBus.Publish(new SystemMessageEvent("You are drowning!", ChatChannel.System));
                    }
                }
            }
            else
            {
                // Refill breath when surfaced
                if (currentBreath < maxBreathSeconds)
                {
                    currentBreath += evt.DeltaTime * refillRate;
                    if (currentBreath > maxBreathSeconds)
                        currentBreath = maxBreathSeconds;
                }
            }

            breathPercent = currentBreath / maxBreathSeconds;
        }
    }
}
