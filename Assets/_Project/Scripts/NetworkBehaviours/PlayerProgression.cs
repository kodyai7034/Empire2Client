using Mirror;
using Empire2.Shared.Data;
using Empire2.Shared.Events;
using Empire2.Shared.Utility;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// Handles XP accumulation, level-up processing, and resource recalculation on level up.
    /// Separated from PlayerCombat per constitution Principle IV (single domain responsibility).
    /// </summary>
    [RequireComponent(typeof(PlayerCharacter))]
    [RequireComponent(typeof(PlayerResources))]
    public class PlayerProgression : NetworkBehaviour
    {
        private const int MaxLevel = 50;

        private const float DeathXPLossPercent = 0.05f;

        private PlayerCharacter playerCharacter;
        private PlayerResources playerResources;

        private void Awake()
        {
            playerCharacter = GetComponent<PlayerCharacter>();
            playerResources = GetComponent<PlayerResources>();
        }

        public override void OnStartServer()
        {
            base.OnStartServer();
            EventBus.Subscribe<EntityDiedEvent>(OnEntityDied);
        }

        public override void OnStopServer()
        {
            EventBus.Unsubscribe<EntityDiedEvent>(OnEntityDied);
            base.OnStopServer();
        }

        private void OnEntityDied(EntityDiedEvent evt)
        {
            // Only process death for our own entity
            if (evt.EntityNetId != netId) return;

            int xpLoss = XPReward.CalculateDeathXPLoss(
                playerCharacter.experience, playerCharacter.level, DeathXPLossPercent);

            if (xpLoss > 0)
            {
                playerCharacter.experience -= xpLoss;
                EventBus.Publish(new SystemMessageEvent(
                    $"You have lost {xpLoss} experience.",
                    ChatChannel.GameMessages));
            }
        }

        /// <summary>
        /// Award XP and process any resulting level-ups. Server-only.
        /// Handles multi-level-up from a single XP grant.
        /// </summary>
        [Server]
        public void AwardXP(int amount)
        {
            if (amount <= 0) return;
            playerCharacter.experience += amount;

            while (playerCharacter.level < MaxLevel)
            {
                int xpNeeded = XPCurve.TotalXPForLevel(playerCharacter.level + 1);
                if (playerCharacter.experience < xpNeeded)
                    break;

                ProcessLevelUp();
            }
        }

        [Server]
        private void ProcessLevelUp()
        {
            int oldLevel = playerCharacter.level;
            playerCharacter.level++;

            // Recalculate max resources for new level (EQEmu-style recalc-on-change)
            playerResources.RecalculateMaxResources();

            // Full heal on level up
            playerResources.ModifyHP(playerResources.maxHP);
            playerResources.ModifyMana(playerResources.maxMana);
            playerResources.ModifyEndurance(playerResources.maxEndurance);

            EventBus.Publish(new LevelUpEvent(
                entityNetId: netId,
                oldLevel: oldLevel,
                newLevel: playerCharacter.level
            ));

            EventBus.Publish(new SystemMessageEvent(
                $"You have reached level {playerCharacter.level}!",
                ChatChannel.GameMessages
            ));
        }
    }
}
