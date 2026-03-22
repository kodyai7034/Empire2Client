using Mirror;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;
using Empire2.Shared.Events;
using Empire2.Shared.Utility;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// Server-authoritative ability casting and cooldown tracking.
    /// Client presses hotkey → CmdCastSpell → server validates → executes.
    ///
    /// Follows the EQ/GAS shared database pattern:
    /// - AbilityDatabase ScriptableObject exists on both server and client (same data)
    /// - Server syncs ability indices via SyncList (not full definitions)
    /// - Client resolves indices to AbilityDefinitions locally via the shared database
    /// - Server sends "you know abilities [0, 3, 7]", client looks them up in its local DB
    /// </summary>
    [RequireComponent(typeof(PlayerCharacter))]
    [RequireComponent(typeof(PlayerResources))]
    [RequireComponent(typeof(PlayerTargeting))]
    [RequireComponent(typeof(EntityStateMachine))]
    public class PlayerAbilities : NetworkBehaviour
    {
        /// <summary>
        /// Synced list of ability indices into AbilityDatabase.
        /// Server populates on spawn; clients read for UI and input.
        /// </summary>
        public readonly SyncList<int> knownAbilityIds = new();

        /// <summary>
        /// Local cache of resolved AbilityDefinitions. Populated from knownAbilityIds + abilityDatabase.
        /// Available on both server and client after initialization.
        /// </summary>
        [HideInInspector] public AbilityDefinition[] knownAbilities;

        // Server-only cast state
        private bool isCasting;
        private int castAbilityIndex;
        private uint castTargetNetId;
        private float castElapsed;
        private float castDuration;

        // Server-only cooldown tracking
        private readonly CooldownTracker cooldowns = new();

        // Cached references
        private PlayerCharacter playerCharacter;
        private PlayerResources playerResources;
        private PlayerTargeting playerTargeting;
        private EntityStateMachine stateMachine;
        private EntityEffects entityEffects;

        private void Awake()
        {
            playerCharacter = GetComponent<PlayerCharacter>();
            playerResources = GetComponent<PlayerResources>();
            playerTargeting = GetComponent<PlayerTargeting>();
            stateMachine = GetComponent<EntityStateMachine>();
            entityEffects = GetComponent<EntityEffects>();

            knownAbilityIds.Callback += OnAbilityIdsChanged;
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

        public override void OnStartClient()
        {
            base.OnStartClient();
            // Resolve abilities from whatever IDs are already synced
            ResolveAbilities();
        }

        // ── Initialization ─────────────────────────────────────────

        /// <summary>
        /// Server-side: populate abilities from ClassDefinition.
        /// Converts AbilityDefinitions to database indices and adds to SyncList.
        /// </summary>
        [Server]
        public void InitializeAbilities(ClassDefinition classDef)
        {
            knownAbilityIds.Clear();

            if (classDef == null || classDef.startingAbilities == null || GameDatabases.Instance.abilityDatabase == null)
            {
                knownAbilities = new AbilityDefinition[0];
                Debug.LogWarning("[PlayerAbilities] No class definition, abilities, or database.");
                return;
            }

            foreach (var ability in classDef.startingAbilities)
            {
                int index = GameDatabases.Instance.abilityDatabase.GetIndex(ability);
                if (index >= 0)
                    knownAbilityIds.Add(index);
                else
                    Debug.LogWarning($"[PlayerAbilities] Ability '{ability.abilityName}' not found in AbilityDatabase!");
            }

            // Server also resolves locally
            ResolveAbilities();
            Debug.Log($"[PlayerAbilities] Initialized {knownAbilities.Length} abilities for {classDef.displayName}");
        }

        /// <summary>
        /// Resolve synced ability indices to local AbilityDefinition references.
        /// Called on both server (after init) and client (when SyncList arrives).
        /// </summary>
        private void ResolveAbilities()
        {
            if (GameDatabases.Instance.abilityDatabase == null)
            {
                knownAbilities = new AbilityDefinition[0];
                return;
            }

            knownAbilities = new AbilityDefinition[knownAbilityIds.Count];
            for (int i = 0; i < knownAbilityIds.Count; i++)
            {
                knownAbilities[i] = GameDatabases.Instance.abilityDatabase.GetAbility(knownAbilityIds[i]);
            }
        }

        private void OnAbilityIdsChanged(SyncList<int>.Operation op, int index, int oldItem, int newItem)
        {
            // Re-resolve whenever the synced list changes
            ResolveAbilities();
        }

        // ── Client Input ───────────────────────────────────────────

        private void Update()
        {
            if (isLocalPlayer)
                HandleAbilityInput();
        }

        private void OnServerTick(ServerTickEvent evt)
        {
            ServerUpdate(evt.DeltaTime);
        }

        private void HandleAbilityInput()
        {
            if (knownAbilities == null || knownAbilities.Length == 0) return;

            // Keys 1-8 map to ability indices 0-7
            for (int i = 0; i < Mathf.Min(knownAbilities.Length, 8); i++)
            {
                if (UnityEngine.Input.GetKeyDown(KeyCode.Alpha1 + i))
                {
                    CmdCastSpell(i);
                    return;
                }
            }
        }

        // ── Command ────────────────────────────────────────────────

        [Command]
        private void CmdCastSpell(int abilityIndex)
        {
            if (isCasting) return;

            // Validate ability index
            if (knownAbilities == null || abilityIndex < 0 || abilityIndex >= knownAbilities.Length)
                return;

            var ability = knownAbilities[abilityIndex];
            if (ability == null) return;

            // State check
            if (!stateMachine.CanPerformAction(EntityAction.CastSpell))
            {
                TargetSendSystemMessage(connectionToClient, "You can't cast right now.");
                return;
            }

            // Cooldown check
            if (cooldowns.IsOnCooldown(abilityIndex))
            {
                float remaining = cooldowns.GetRemaining(abilityIndex);
                TargetSendSystemMessage(connectionToClient, $"{ability.abilityName} is not ready ({remaining:F1}s).");
                return;
            }

            // Resource check
            if (!HasSufficientResources(ability))
            {
                string resourceName = ability.costType == ResourceCostType.Mana ? "mana" : "endurance";
                TargetSendSystemMessage(connectionToClient, $"Not enough {resourceName}.");
                return;
            }

            // Target validation
            uint targetNetId = ValidateTarget(ability);
            if (targetNetId == 0 && ability.targetType != AbilityTargetType.Self)
            {
                TargetSendSystemMessage(connectionToClient, "Invalid target.");
                return;
            }

            // Range check (skip for self-target)
            if (ability.targetType != AbilityTargetType.Self && targetNetId != netId)
            {
                if (!IsTargetInRange(targetNetId, ability.range))
                {
                    TargetSendSystemMessage(connectionToClient, "Target is out of range.");
                    return;
                }
            }

            // Start cast
            if (ability.IsInstant)
            {
                ExecuteAbility(abilityIndex, targetNetId);
            }
            else
            {
                StartCast(abilityIndex, targetNetId, ability.castTime);
            }
        }

        // ── Server Update (cast timer + cooldown ticking) ──────────

        private void ServerUpdate(float deltaTime)
        {
            cooldowns.Tick(deltaTime);

            if (!isCasting) return;

            castElapsed += deltaTime;

            // Check if cast should be interrupted (state changed to non-casting)
            if (stateMachine.CurrentState != EntityState.Casting)
            {
                CancelCast();
                return;
            }

            // Cast complete
            if (castElapsed >= castDuration)
            {
                CompleteCast();
            }
        }

        // ── Cast Management ────────────────────────────────────────

        [Server]
        private void StartCast(int abilityIndex, uint targetNetId, float castTime)
        {
            var ability = knownAbilities[abilityIndex];

            isCasting = true;
            castAbilityIndex = abilityIndex;
            castTargetNetId = targetNetId;
            castElapsed = 0f;
            castDuration = castTime;

            stateMachine.TryTransition(EntityState.Casting);

            EventBus.Publish(new SpellCastStartEvent(netId, ability.abilityName, castTime, targetNetId));

            // Sync cast bar to casting player
            TargetRpcShowCastBar(connectionToClient, ability.abilityName, castTime, targetNetId);
        }

        [Server]
        private void CompleteCast()
        {
            var ability = knownAbilities[castAbilityIndex];
            var targetId = castTargetNetId;

            isCasting = false;

            // Validate target is still valid (alive, in range)
            if (ability.targetType != AbilityTargetType.Self && !IsTargetStillValid(targetId, ability))
            {
                TargetSendSystemMessage(connectionToClient, "Your target is no longer valid.");
                stateMachine.TryTransition(EntityState.Idle);
                TargetRpcHideCastBar(connectionToClient);
                return;
            }

            ExecuteAbility(castAbilityIndex, targetId);

            // Return to Idle or Combat
            if (stateMachine.CurrentState == EntityState.Casting)
                stateMachine.TryTransition(EntityState.Idle);

            TargetRpcHideCastBar(connectionToClient);
        }

        [Server]
        private void ExecuteAbility(int abilityIndex, uint targetNetId)
        {
            var ability = knownAbilities[abilityIndex];

            // Validate target exists before deducting resources (prevents mana drain on stale targets)
            NetworkIdentity targetIdentity = null;
            if (ability.targetType == AbilityTargetType.Self)
            {
                targetIdentity = netIdentity;
            }
            else if (!NetworkServer.spawned.TryGetValue(targetNetId, out targetIdentity))
            {
                TargetSendSystemMessage(connectionToClient, "Target no longer exists.");
                return;
            }

            // Deduct resources (after target validation)
            DeductResources(ability);

            // Start cooldown
            if (ability.cooldownDuration > 0f)
                cooldowns.StartCooldown(abilityIndex, ability.cooldownDuration);

            // Execute effect — targetIdentity is guaranteed non-null at this point
            if (targetIdentity == null)
            {
                if (ability.targetType != AbilityTargetType.Self)
                    return;
                targetIdentity = netIdentity;
            }

            switch (ability.effectType)
            {
                case EffectType.DirectDamage:
                    ExecuteDirectDamage(ability, targetIdentity);
                    break;
                case EffectType.Heal:
                    ExecuteHeal(ability, targetIdentity);
                    break;
                case EffectType.DamageShield:
                case EffectType.DoT:
                case EffectType.HoT:
                case EffectType.Buff:
                case EffectType.Debuff:
                    ExecuteDurationEffect(ability, targetIdentity);
                    break;
                case EffectType.Taunt:
                    ExecuteTaunt(ability, targetIdentity);
                    break;
            }

            EventBus.Publish(new SpellCastCompleteEvent(netId, ability.abilityName, targetNetId));

            // Play VFX/SFX on all clients
            RpcPlayAbilityEffects(abilityIndex, targetNetId);

            // Sync cooldown to client
            TargetRpcCooldownSync(connectionToClient, abilityIndex, ability.cooldownDuration);
        }

        // ── Effect Execution (server-side, inline) ─────────────────

        [Server]
        private void ExecuteDirectDamage(AbilityDefinition ability, NetworkIdentity target)
        {
            int scalingStat = GetScalingStat(ability.scalingStat);
            int targetLevel = GetTargetLevel(target);

            int rawDamage = DamageCalculator.CalculateSpellDamage(
                ability.baseAmount, scalingStat, ability.scalingRatio,
                playerCharacter.level, targetLevel);

            // Resist check (using 0 resist for now — resist stats not yet on entities)
            int targetResist = 0;
            float resistMult = DamageCalculator.CalculateResist(targetResist, playerCharacter.level);

            if (resistMult <= 0f)
            {
                EventBus.Publish(new SpellResistedEvent(netId, target.netId, ability.abilityName, ability.damageType, true));
                return;
            }

            int finalDamage = Mathf.Max(1, Mathf.FloorToInt(rawDamage * resistMult));

            if (resistMult < 1f)
                EventBus.Publish(new SpellResistedEvent(netId, target.netId, ability.abilityName, ability.damageType, false));

            ApplyDamageToTarget(target, finalDamage, ability.damageType);
        }

        [Server]
        private void ExecuteHeal(AbilityDefinition ability, NetworkIdentity target)
        {
            int scalingStat = GetScalingStat(ability.scalingStat);

            int healAmount = DamageCalculator.CalculateHealAmount(
                ability.baseAmount, scalingStat, ability.scalingRatio, playerCharacter.level);

            var targetResources = target.GetComponent<PlayerResources>();
            if (targetResources != null)
            {
                int oldHP = targetResources.currentHP;
                targetResources.ModifyHP(healAmount);
                EventBus.Publish(new ResourceChangedEvent(
                    target.netId, ResourceType.HP, oldHP, targetResources.currentHP, targetResources.maxHP));
            }

            // Publish threat event — all engaged mobs subscribe and decide independently.
            // No FindObjectsByType. Each mob's OnThreatGenerated handles it.
            // TargetMobNetId=0 means "all engaged mobs".
            float healThreat = healAmount * 0.5f;
            EventBus.Publish(new ThreatGeneratedEvent(netId, healThreat, targetMobNetId: 0));
        }

        [Server]
        private void ExecuteTaunt(AbilityDefinition ability, NetworkIdentity target)
        {
            var mob = target.GetComponent<MobController>();
            if (mob == null) return;

            // Taunt bonus from AbilityDefinition.baseAmount (data-driven)
            float bonus = ability.baseAmount > 0 ? ability.baseAmount : 100f;
            mob.ApplyTaunt(netId, bonus);
        }

        [Server]
        private void ExecuteDurationEffect(AbilityDefinition ability, NetworkIdentity target)
        {
            var entityEffects = target.GetComponent<EntityEffects>();
            if (entityEffects == null)
            {
                Debug.LogWarning($"[PlayerAbilities] Target netId={target.netId} has no EntityEffects component.");
                return;
            }

            var effect = new ActiveEffect
            {
                effectType = ability.effectType,
                sourceAbilityName = ability.abilityName,
                casterNetId = netId,
                amount = ability.baseAmount,
                damageType = ability.damageType,
                statModifier = ability.statModifier,
                remainingDuration = ability.effectDuration,
                tickInterval = ability.tickInterval,
                tickTimer = ability.tickInterval
            };

            entityEffects.AddEffect(effect);
        }

        [Server]
        private void ApplyDamageToTarget(NetworkIdentity target, int damage, ResistType damageType)
        {
            var targetResources = target.GetComponent<PlayerResources>();
            if (targetResources != null)
            {
                int oldHP = targetResources.currentHP;
                targetResources.ModifyHP(-damage);
                EventBus.Publish(new EntityDamagedEvent(netId, target.netId, damage, damageType));
                EventBus.Publish(new ResourceChangedEvent(
                    target.netId, ResourceType.HP, oldHP, targetResources.currentHP, targetResources.maxHP));

                if (!targetResources.IsAlive)
                {
                    var targetCombat = target.GetComponent<PlayerCombat>();
                    targetCombat?.ProcessDeath(netId);
                }
                return;
            }

            var targetMob = target.GetComponent<MobController>();
            if (targetMob != null)
                targetMob.TakeDamage(damage, netId);
        }

        private int GetScalingStat(StatType scalingStat)
        {
            return entityEffects != null
                ? entityEffects.GetEffectiveStat(playerCharacter.baseStats, scalingStat)
                : playerCharacter.baseStats.GetStat(scalingStat);
        }

        private int GetTargetLevel(NetworkIdentity target)
        {
            var pc = target.GetComponent<PlayerCharacter>();
            if (pc != null) return pc.level;

            var mob = target.GetComponent<MobController>();
            if (mob != null) return mob.syncLevel;

            return 1;
        }

        /// <summary>
        /// Called externally (by EntityStateMachine) when entering Stunned or Dead state.
        /// Cancels any active cast without consuming resources or triggering cooldown.
        /// </summary>
        [Server]
        public void InterruptCast()
        {
            if (!isCasting) return;
            CancelCast();
        }

        [Server]
        private void CancelCast()
        {
            if (!isCasting) return;

            var ability = knownAbilities[castAbilityIndex];
            isCasting = false;

            EventBus.Publish(new SpellInterruptedEvent(netId, ability.abilityName));
            TargetRpcHideCastBar(connectionToClient);
        }

        // ── Validation Helpers ─────────────────────────────────────

        private bool HasSufficientResources(AbilityDefinition ability)
        {
            return ability.costType switch
            {
                ResourceCostType.Mana => playerResources.currentMana >= ability.manaCost,
                ResourceCostType.Endurance => playerResources.currentEndurance >= ability.enduranceCost,
                ResourceCostType.None => true,
                _ => true
            };
        }

        private void DeductResources(AbilityDefinition ability)
        {
            switch (ability.costType)
            {
                case ResourceCostType.Mana:
                    playerResources.ModifyMana(-ability.manaCost);
                    break;
                case ResourceCostType.Endurance:
                    playerResources.ModifyEndurance(-ability.enduranceCost);
                    break;
            }
        }

        private uint ValidateTarget(AbilityDefinition ability)
        {
            if (ability.targetType == AbilityTargetType.Self)
                return netId;

            var target = playerTargeting.CurrentTarget;
            if (target == null)
            {
                // Friendly spells with no target default to self
                if (ability.targetType == AbilityTargetType.Friendly)
                    return netId;
                return 0;
            }

            // Check target type compatibility
            bool isPlayer = target.GetComponent<PlayerCharacter>() != null;
            bool isMob = target.GetComponent<MobController>() != null;

            // Hostile abilities: always allowed on mobs. On players, only in PvP zones.
            if (ability.targetType == AbilityTargetType.Hostile)
            {
                if (isMob) { /* always allowed */ }
                else if (isPlayer)
                {
                    // PvP zone check: query the target player's zone via component
                    // to avoid cross-assembly reference to Empire2.Server.
                    // For now, PvP on players is disabled unless a PvP flag is added.
                    return 0; // PvP not yet supported without zone manager access
                }
                else
                    return 0; // Neither mob nor player
            }

            if (ability.targetType == AbilityTargetType.Friendly && !isPlayer)
                return 0;

            return target.netId;
        }

        private bool IsTargetInRange(uint targetNetId, float range)
        {
            if (!NetworkServer.spawned.TryGetValue(targetNetId, out var targetIdentity))
                return false;
            float distance = Vector3.Distance(transform.position, targetIdentity.transform.position);
            return distance <= range;
        }

        private bool IsTargetStillValid(uint targetNetId, AbilityDefinition ability)
        {
            if (!NetworkServer.spawned.TryGetValue(targetNetId, out var targetIdentity))
                return false;

            var targetResources = targetIdentity.GetComponent<PlayerResources>();
            if (targetResources != null && !targetResources.IsAlive)
                return false;

            var targetMob = targetIdentity.GetComponent<MobController>();
            if (targetMob != null && targetMob.syncCurrentHP <= 0)
                return false;

            return IsTargetInRange(targetNetId, ability.range);
        }

        // ── RPCs ───────────────────────────────────────────────────

        [TargetRpc]
        private void TargetRpcShowCastBar(NetworkConnectionToClient target, string abilityName, float castTime, uint targetNetId)
        {
            EventBus.Publish(new SpellCastStartEvent(netId, abilityName, castTime, targetNetId));
        }

        [TargetRpc]
        private void TargetRpcHideCastBar(NetworkConnectionToClient target)
        {
            // Client handles via SpellCastCompleteEvent or SpellInterruptedEvent
        }

        [TargetRpc]
        private void TargetRpcCooldownSync(NetworkConnectionToClient target, int abilityIndex, float duration)
        {
            EventBus.Publish(new CooldownStartedEvent(abilityIndex, duration));
        }

        [TargetRpc]
        private void TargetSendSystemMessage(NetworkConnectionToClient target, string message)
        {
            EventBus.Publish(new SystemMessageEvent(message));
        }

        // ── VFX / SFX ────────────────────────────────────────────

        [ClientRpc]
        private void RpcPlayAbilityEffects(int abilityIndex, uint targetNetId)
        {
            if (GameDatabases.Instance.abilityDatabase == null || abilityIndex < 0 || abilityIndex >= GameDatabases.Instance.abilityDatabase.Count)
                return;

            var ability = GameDatabases.Instance.abilityDatabase.GetAbility(abilityIndex);
            if (ability == null) return;

            // Cast VFX on caster
            if (ability.castVFXPrefab != null)
                SpawnVFX(ability.castVFXPrefab, transform.position + Vector3.up);

            // Cast SFX on caster
            if (ability.castSFX != null)
                AudioSource.PlayClipAtPoint(ability.castSFX, transform.position);

            // Impact VFX/SFX on target
            if (NetworkClient.spawned.TryGetValue(targetNetId, out var targetIdentity))
            {
                var targetPos = targetIdentity.transform.position + Vector3.up;

                if (ability.impactVFXPrefab != null)
                    SpawnVFX(ability.impactVFXPrefab, targetPos);

                if (ability.impactSFX != null)
                    AudioSource.PlayClipAtPoint(ability.impactSFX, targetPos);
            }
        }

        private static void SpawnVFX(GameObject prefab, Vector3 position)
        {
            var vfx = Instantiate(prefab, position, Quaternion.identity);
            // Auto-destroy after particle system completes (or 3s fallback)
            var ps = vfx.GetComponent<ParticleSystem>();
            float lifetime = ps != null ? ps.main.duration + ps.main.startLifetime.constantMax : 3f;
            Destroy(vfx, lifetime);
        }
    }
}
