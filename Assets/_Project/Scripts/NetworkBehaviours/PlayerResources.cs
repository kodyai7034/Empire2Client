using Mirror;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;
using Empire2.Shared.Events;
using Empire2.Shared.Utility;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// Player resources — HP, mana, endurance. Synced to all clients for health bars and nameplates.
    /// Owns RecalculateMaxResources() — the single source of truth for derived resource values.
    /// Called by PlayerProgression (level-up), PlayerEquipment (equip/unequip), EntityEffects (future).
    /// Pattern: EQEmu-style recalculate-on-change with cached SyncVars.
    /// </summary>
    public class PlayerResources : NetworkBehaviour
    {
        [SyncVar] public int maxHP;
        [SyncVar] public int currentHP;
        [SyncVar] public int maxMana;
        [SyncVar] public int currentMana;
        [SyncVar] public int maxEndurance;
        [SyncVar] public int currentEndurance;

        // Resource scaling parameters — set once at spawn from Race/Class definitions
        // Used by RecalculateMaxResources() on level-up, equip change, buff change
        private int baseHP, baseMana, baseEndurance;
        private float hpPerLevel, manaPerLevel, endurancePerLevel;
        private int baseStamina, baseWisdom;
        private bool scalingInitialized;

        // Regen timer (server-only)
        private float regenTimer;
        private EntityStateMachine stateMachine;
        private PlayerCharacter playerCharacter;
        private GameConfig cachedConfig;

        private void Awake()
        {
            stateMachine = GetComponent<EntityStateMachine>();
            playerCharacter = GetComponent<PlayerCharacter>();
        }

        public override void OnStartServer()
        {
            base.OnStartServer();
            cachedConfig = GameDatabases.Instance?.gameConfig;
            EventBus.Subscribe<ServerTickEvent>(OnServerTick);
        }

        public override void OnStopServer()
        {
            EventBus.Unsubscribe<ServerTickEvent>(OnServerTick);
            base.OnStopServer();
        }

        [Server]
        public void Initialize(CharacterResources resources)
        {
            maxHP = resources.MaxHP;
            currentHP = resources.CurrentHP;
            maxMana = resources.MaxMana;
            currentMana = resources.CurrentMana;
            maxEndurance = resources.MaxEndurance;
            currentEndurance = resources.CurrentEndurance;
        }

        /// <summary>
        /// Store the race/class scaling parameters for RecalculateMaxResources().
        /// Called once at spawn by GameNetworkManager.
        /// </summary>
        [Server]
        public void InitializeScaling(RaceDefinition race, ClassDefinition classDef)
        {
            baseHP = race.baseHP;
            baseMana = race.baseMana;
            baseEndurance = race.baseEndurance;
            hpPerLevel = classDef.hpPerLevel;
            manaPerLevel = classDef.manaPerLevel;
            endurancePerLevel = classDef.endurancePerLevel;
            baseStamina = race.baseStats.stamina;
            baseWisdom = race.baseStats.wisdom;
            scalingInitialized = true;
        }

        /// <summary>
        /// Recalculate max HP/Mana/End from current level and stats.
        /// EQEmu-style recalculate-on-change pattern. Called by:
        /// - PlayerProgression on level-up
        /// - PlayerEquipment on equip/unequip (future: when equipment affects stats)
        /// - EntityEffects when Stamina/Wisdom buffs change (future)
        /// Current resources are clamped to new max (never exceed it).
        /// </summary>
        [Server]
        public void RecalculateMaxResources()
        {
            if (!scalingInitialized) return;

            int stamina = playerCharacter != null
                ? playerCharacter.baseStats.GetStat(StatType.Stamina)
                : baseStamina;
            int wisdom = playerCharacter != null
                ? playerCharacter.baseStats.GetStat(StatType.Wisdom)
                : baseWisdom;
            int level = playerCharacter != null ? playerCharacter.level : 1;

            maxHP = StatCalculator.CalculateMaxHP(baseHP, level, hpPerLevel, stamina, baseStamina);
            maxMana = StatCalculator.CalculateMaxMana(baseMana, level, manaPerLevel, wisdom, baseWisdom);
            maxEndurance = StatCalculator.CalculateMaxEndurance(baseEndurance, level, endurancePerLevel);

            // Clamp current to new max
            currentHP = Mathf.Min(currentHP, maxHP);
            currentMana = Mathf.Min(currentMana, maxMana);
            currentEndurance = Mathf.Min(currentEndurance, maxEndurance);
        }

        private void OnServerTick(ServerTickEvent evt)
        {
            ServerRegenTick(evt.DeltaTime);
        }

        // ── Server-side regeneration ──────────────────────────────

        private void ServerRegenTick(float deltaTime)
        {
            if (!IsAlive) return;
            if (cachedConfig == null) return;

            regenTimer += deltaTime;
            if (regenTimer < cachedConfig.regenTickInterval) return;
            regenTimer = 0f;

            if (stateMachine == null) return;

            var state = stateMachine.CurrentState;

            // Determine regen rates based on stance
            int hpRegen, manaRegen, endRegen;

            if (state == EntityState.Sitting)
            {
                hpRegen = cachedConfig.sittingHPRegen;
                manaRegen = cachedConfig.sittingManaRegen;
                endRegen = cachedConfig.sittingEndRegen;
            }
            else if (state == EntityState.Combat || state == EntityState.Casting)
            {
                hpRegen = cachedConfig.combatHPRegen;
                manaRegen = cachedConfig.combatManaRegen;
                endRegen = cachedConfig.combatEndRegen;
            }
            else
            {
                hpRegen = cachedConfig.standingHPRegen;
                manaRegen = cachedConfig.standingManaRegen;
                endRegen = cachedConfig.standingEndRegen;
            }

            // Apply regen (ModifyHP/Mana/End auto-clamp at max)
            if (currentHP < maxHP && hpRegen > 0)
                ModifyHP(hpRegen);

            if (maxMana > 0 && currentMana < maxMana && manaRegen > 0)
                ModifyMana(manaRegen);

            if (currentEndurance < maxEndurance && endRegen > 0)
                ModifyEndurance(endRegen);
        }

        // ── Server-side resource modification ───────────────────

        [Server]
        public void ModifyHP(int delta)
        {
            currentHP = Mathf.Clamp(currentHP + delta, 0, maxHP);

            // Auto-stand when taking damage while sitting
            if (delta < 0 && stateMachine != null && stateMachine.CurrentState == EntityState.Sitting)
                stateMachine.TryTransition(EntityState.Idle);
        }

        [Server]
        public void ModifyMana(int delta)
        {
            currentMana = Mathf.Clamp(currentMana + delta, 0, maxMana);
        }

        [Server]
        public void ModifyEndurance(int delta)
        {
            currentEndurance = Mathf.Clamp(currentEndurance + delta, 0, maxEndurance);
        }

        public bool IsAlive => currentHP > 0;
        public float HPPercent => maxHP > 0 ? (float)currentHP / maxHP : 0f;
        public float ManaPercent => maxMana > 0 ? (float)currentMana / maxMana : 0f;
        public float EndurancePercent => maxEndurance > 0 ? (float)currentEndurance / maxEndurance : 0f;
    }
}
