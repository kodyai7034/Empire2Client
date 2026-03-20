using Empire2.Client.Services;
using Empire2.Client.UI.Core;
using Empire2.NetworkBehaviours;
using Empire2.Shared.Events;
using UnityEngine;
using UnityEngine.UI;

namespace Empire2.Client.UI.Panels
{
    /// <summary>
    /// Target frame panel. Subscribes to EventBus targeting events — no direct coupling
    /// to the targeting input system or Mirror networking.
    /// Shows target's name, level, class, and HP bar.
    /// Supports both player targets (PlayerCharacter) and mob targets (MobController).
    /// </summary>
    public class TargetPanel : UIPanel
    {
        [Header("Target Elements")]
        [SerializeField] private Text targetName;
        [SerializeField] private Text targetLevel;
        [SerializeField] private Slider targetHPBar;

        // Player target
        private PlayerCharacter targetPlayer;
        private PlayerResources targetPlayerResources;

        // Mob target
        private MobController targetMob;

        // Which type is active
        private bool isMobTarget;

        protected override void Awake()
        {
            base.Awake();
            // Subscribe in Awake, not Start — Start doesn't run on inactive GameObjects.
            // TargetPanel starts hidden and needs to receive events to Show() itself.
            EventBus.Subscribe<EntityTargetedEvent>(OnEntityTargeted);
            EventBus.Subscribe<EntityTargetClearedEvent>(OnEntityTargetCleared);
        }

        protected override void OnDestroy()
        {
            EventBus.Unsubscribe<EntityTargetedEvent>(OnEntityTargeted);
            EventBus.Unsubscribe<EntityTargetClearedEvent>(OnEntityTargetCleared);
            base.OnDestroy();
        }

        private void OnEntityTargeted(EntityTargetedEvent evt)
        {
            Debug.Log($"[TargetPanel] OnEntityTargeted received: netId={evt.TargetNetId}");

            // Try player first
            targetPlayer = EntityLookup.FindComponent<PlayerCharacter>(evt.TargetNetId);
            if (targetPlayer != null)
            {
                targetPlayerResources = EntityLookup.FindComponent<PlayerResources>(evt.TargetNetId);
                targetMob = null;
                isMobTarget = false;
                Show();
                return;
            }

            // Try mob
            targetMob = EntityLookup.FindComponent<MobController>(evt.TargetNetId);
            Debug.Log($"[TargetPanel] Player={targetPlayer != null} Mob={targetMob != null} netId={evt.TargetNetId}");
            if (targetMob != null)
            {
                targetPlayer = null;
                targetPlayerResources = null;
                isMobTarget = true;
                Debug.Log($"[TargetPanel] Showing mob target: {targetMob.syncMobName}");
                Show();
                return;
            }

            // Neither — unknown target type
            Debug.LogWarning($"[TargetPanel] Could not find PlayerCharacter or MobController on netId={evt.TargetNetId}");
            ClearTarget();
        }

        private void OnEntityTargetCleared(EntityTargetClearedEvent evt)
        {
            ClearTarget();
        }

        private void ClearTarget()
        {
            targetPlayer = null;
            targetPlayerResources = null;
            targetMob = null;
            isMobTarget = false;
            Hide();
        }

        private void Update()
        {
            if (isMobTarget)
                UpdateMobTarget();
            else
                UpdatePlayerTarget();
        }

        private void UpdatePlayerTarget()
        {
            if (targetPlayer == null) return;

            if (targetName != null)
                targetName.text = $"{targetPlayer.characterName} ({targetPlayer.classType})";

            if (targetLevel != null)
                targetLevel.text = $"Level {targetPlayer.level}";

            if (targetHPBar != null && targetPlayerResources != null)
                targetHPBar.value = targetPlayerResources.HPPercent;
        }

        private void UpdateMobTarget()
        {
            if (targetMob == null) return;

            if (targetName != null)
                targetName.text = $"{targetMob.syncMobName} ({targetMob.syncClassType})";

            if (targetLevel != null)
                targetLevel.text = $"Level {targetMob.syncLevel}";

            if (targetHPBar != null && targetMob.syncMaxHP > 0)
                targetHPBar.value = (float)targetMob.syncCurrentHP / targetMob.syncMaxHP;
        }
    }
}
