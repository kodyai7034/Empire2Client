using UnityEngine;

namespace Empire2.ScriptableObjects
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Empire2/Game Config")]
    public class GameConfig : ScriptableObject
    {
        [Header("Server")]
        public ushort port = 7777;
        public int maxConnections = 100;
        public float saveIntervalSeconds = 300f;

        [Header("Server Tick")]
        [Tooltip("Server game logic tick rate in Hz (1-60). Default 10 = 100ms per tick.")]
        [Range(1, 60)]
        public int serverTickRate = 10;

        [Header("Character")]
        public int maxCharactersPerAccount = 8;
        public int minNameLength = 3;
        public int maxNameLength = 20;

        [Header("Animation")]
        [Tooltip("Shared animator controller for all player race models.")]
        public RuntimeAnimatorController playerAnimatorController;

        [Header("Movement")]
        public float moveSpeed = 6f;
        public float jumpForce = 8f;
        public float gravity = -20f;

        [Header("Targeting")]
        public float maxTargetRange = 50f;

        [Header("Combat")]
        public float meleeRange = 3f;
        public float respawnDelay = 10f;

        [Header("Corpse")]
        [Tooltip("Player corpse decay time in seconds. Default 7 days = 604800.")]
        public float playerCorpseDecaySeconds = 604800f;
        [Tooltip("Mob corpse decay time in seconds. Default 5 minutes = 300.")]
        public float mobCorpseDecaySeconds = 300f;
        [Tooltip("Range at which players can interact with corpses.")]
        public float corpseInteractionRange = 10f;

        [Header("Interest Management")]
        public float visRange = 100f;

        [Header("Threat")]
        public float healThreatMultiplier = 0.5f;
        public float threatHysteresisPercent = 0.1f;
        public float defaultTauntBonus = 100f;

        [Header("Regeneration (per tick)")]
        public float regenTickInterval = 6f;
        public int standingHPRegen = 2;
        public int sittingHPRegen = 5;
        public int combatHPRegen = 0;
        public int standingManaRegen = 3;
        public int sittingManaRegen = 10;
        public int combatManaRegen = 1;
        public int standingEndRegen = 4;
        public int sittingEndRegen = 8;
        public int combatEndRegen = 2;
    }
}
