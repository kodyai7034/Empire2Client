using Mirror;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;
using Empire2.Shared.Events;
using Empire2.Shared.Messages;
using Empire2.Shared.Utility;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// Server-authoritative melee auto-attack combat.
    /// Client: press attack key to start, Escape to stop.
    /// Server: timer-based attack loop, damage calculation, death processing.
    /// XP/leveling is handled by PlayerProgression (separate component).
    /// </summary>
    [RequireComponent(typeof(PlayerCharacter))]
    [RequireComponent(typeof(PlayerResources))]
    [RequireComponent(typeof(PlayerTargeting))]
    [RequireComponent(typeof(EntityStateMachine))]
    [RequireComponent(typeof(EntityEffects))]
    public class PlayerCombat : NetworkBehaviour
    {
        [Header("Combat (defaults — override from ScriptableObjects at runtime)")]
        [SerializeField] private float attackSpeed = 3f;
        [SerializeField] private float meleeRange = 3f;

        // Server-only state
        private bool isAutoAttacking;
        private float attackTimer;
        private bool deathProcessed; // Reentrancy guard for ProcessDeath

        // Cached references
        private PlayerCharacter playerCharacter;
        private PlayerResources playerResources;
        private PlayerTargeting playerTargeting;
        private EntityStateMachine stateMachine;
        private EntityEffects entityEffects;
        private PlayerEquipment playerEquipment;

        private static readonly int AttackTriggerHash = Animator.StringToHash("Attack");
        private static readonly int IsDeadHash = Animator.StringToHash("IsDead");

        private void Awake()
        {
            playerCharacter = GetComponent<PlayerCharacter>();
            playerResources = GetComponent<PlayerResources>();
            playerTargeting = GetComponent<PlayerTargeting>();
            stateMachine = GetComponent<EntityStateMachine>();
            entityEffects = GetComponent<EntityEffects>();
            playerEquipment = GetComponent<PlayerEquipment>();
        }

        /// <summary>
        /// Get the effective attack range from equipped weapon (falls back to meleeRange default).
        /// </summary>
        private float GetAttackRange()
        {
            if (playerEquipment == null || GameDatabases.Instance.itemDatabase == null) return meleeRange;
            int weaponId = playerEquipment.GetEquippedItem(EquipSlot.Primary);
            if (weaponId < 0) return meleeRange;
            var weapon = GameDatabases.Instance.itemDatabase.GetItem(weaponId);
            if (weapon == null || weapon.itemType != ItemType.Weapon) return meleeRange;
            return weapon.weaponRange > 0f ? weapon.weaponRange : meleeRange;
        }

        /// <summary>
        /// Get the effective attack speed from equipped weapon (falls back to default).
        /// </summary>
        private float GetAttackSpeed()
        {
            if (playerEquipment == null || GameDatabases.Instance.itemDatabase == null) return attackSpeed;
            int weaponId = playerEquipment.GetEquippedItem(EquipSlot.Primary);
            if (weaponId < 0) return attackSpeed;
            var weapon = GameDatabases.Instance.itemDatabase.GetItem(weaponId);
            if (weapon == null || weapon.itemType != ItemType.Weapon) return attackSpeed;
            return weapon.weaponAttackSpeed > 0f ? weapon.weaponAttackSpeed : attackSpeed;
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

        private void Update()
        {
            if (isLocalPlayer)
                HandleClientInput();
        }

        private void OnServerTick(ServerTickEvent evt)
        {
            ServerUpdate(evt.DeltaTime);
        }

        // ── Client input ────────────────────────────────────────

        private void HandleClientInput()
        {
            // 'A' key to start auto-attack (when we have a target)
            if (UnityEngine.Input.GetKeyDown(KeyCode.A) && playerTargeting.CurrentTarget != null)
                CmdStartAttack();

            // Escape to stop (also clears target via PlayerTargeting)
            // Client sends intent unconditionally — server validates via Command Pattern
            if (UnityEngine.Input.GetKeyDown(KeyCode.Escape))
                CmdStopAttack();
        }

        // ── Commands ────────────────────────────────────────────

        [Command]
        private void CmdStartAttack()
        {
            if (isAutoAttacking) return;

            // Gate: state machine must allow attacking
            if (!stateMachine.CanPerformAction(EntityAction.Attack)) return;

            // Gate: must have a valid target (mobs always, players only in PvP zones)
            var target = playerTargeting.CurrentTarget;
            if (target == null) return;
            bool isMob = target.GetComponent<MobController>() != null;
            bool isPlayer = target.GetComponent<PlayerCharacter>() != null;
            if (!isMob)
            {
                if (!isPlayer) return;
                // PvP zone check: cannot reference Empire2.Server from NetworkBehaviours.
                // For now, PvP on players is disabled unless a PvP flag is added.
                return; // PvP not yet supported without zone manager access
            }

            // Transition to Combat state — abort if transition rejected
            if (!stateMachine.TryTransition(EntityState.Combat))
                return;

            isAutoAttacking = true;
            attackTimer = 0f; // First attack fires immediately
        }

        [Command]
        private void CmdStopAttack()
        {
            StopAutoAttack();
        }

        // ── Server-side attack loop ─────────────────────────────

        private void ServerUpdate(float deltaTime)
        {
            if (!isAutoAttacking) return;

            // Stop if we can no longer attack (stunned, dead, etc.)
            if (!stateMachine.CanPerformAction(EntityAction.Attack))
            {
                // Don't transition — the stun/death already set the state.
                // Just stop the loop. It will restart when player re-initiates.
                isAutoAttacking = false;
                return;
            }

            // Stop if target is gone
            var target = playerTargeting.CurrentTarget;
            if (target == null)
            {
                StopAutoAttack();
                return;
            }

            // Re-validate target type (prevents PvP bypass via retarget during auto-attack)
            var targetMob = target.GetComponent<MobController>();
            if (targetMob == null)
            {
                StopAutoAttack();
                return;
            }

            var targetResources = target.GetComponent<PlayerResources>();

            // Stop if target is dead (check both player and mob)
            bool targetAlive = false;
            if (targetResources != null) targetAlive = targetResources.IsAlive;
            else if (targetMob != null) targetAlive = targetMob.syncCurrentHP > 0;

            if (!targetAlive)
            {
                StopAutoAttack();
                return;
            }

            // Stop if target is out of weapon range (melee or ranged)
            float effectiveRange = GetAttackRange();
            float distance = Vector3.Distance(transform.position, target.transform.position);
            if (distance > effectiveRange)
            {
                // Out of range — pause but don't fully stop (player may walk closer)
                return;
            }

            // Tick timer
            attackTimer -= deltaTime;
            if (attackTimer <= 0f)
            {
                if (targetResources != null)
                    ExecuteAttackPlayer(target, targetResources);
                else if (targetMob != null)
                    ExecuteAttackMob(target, targetMob);

                attackTimer = GetAttackSpeed();
            }
        }

        private void ExecuteAttackPlayer(NetworkIdentity target, PlayerResources targetResources)
        {
            var targetCharacter = target.GetComponent<PlayerCharacter>();
            if (targetCharacter == null) return;

            int strength = entityEffects.GetEffectiveStat(playerCharacter.baseStats, StatType.Strength);
            int damage = DamageCalculator.CalculateMeleeDamage(
                strength,
                playerCharacter.level,
                targetCharacter.level);

            int oldHP = targetResources.currentHP;
            targetResources.ModifyHP(-damage);

            EventBus.Publish(new EntityDamagedEvent(netId, target.netId, damage, ResistType.Magic));
            EventBus.Publish(new ResourceChangedEvent(target.netId, ResourceType.HP, oldHP, targetResources.currentHP, targetResources.maxHP));

            RpcPlayAttackAnimation();

            // Server sends combat text directly (Constitution XIV)
            var targetName = targetCharacter.characterName;
            connectionToClient?.Send(new ChatMessage
            {
                channel = ChatChannel.MyHits,
                text = CombatTextFormatter.FormatDamageDealt(targetName, damage)
            });
            target.connectionToClient?.Send(new ChatMessage
            {
                channel = ChatChannel.IncomingHits,
                text = CombatTextFormatter.FormatDamageTaken(playerCharacter.characterName, damage)
            });

            // Process damage shields on the target (reflects damage back to us)
            var targetEffects = target.GetComponent<EntityEffects>();
            if (targetEffects != null)
                targetEffects.ProcessDamageShields(netId);

            if (!targetResources.IsAlive)
            {
                var targetCombat = target.GetComponent<PlayerCombat>();
                if (targetCombat != null)
                    targetCombat.ProcessDeath(netId);
            }
        }

        private void ExecuteAttackMob(NetworkIdentity target, MobController targetMob)
        {
            int strength = entityEffects.GetEffectiveStat(playerCharacter.baseStats, StatType.Strength);
            int damage = DamageCalculator.CalculateMeleeDamage(
                strength,
                playerCharacter.level,
                targetMob.syncLevel);

            targetMob.TakeDamage(damage, netId);

            RpcPlayAttackAnimation();

            // Server sends combat text directly (Constitution XIV)
            var mobName = target.GetComponent<MobIdentity>()?.syncMobName ?? "Unknown";
            connectionToClient?.Send(new ChatMessage
            {
                channel = ChatChannel.MyHits,
                text = CombatTextFormatter.FormatDamageDealt(mobName, damage)
            });

            // Process damage shields on the mob (reflects damage back to us)
            var targetEffects = target.GetComponent<EntityEffects>();
            if (targetEffects != null)
                targetEffects.ProcessDamageShields(netId);
        }

        // ── Death processing (called on the dying entity) ───────

        [Server]
        public void ProcessDeath(uint killerNetId)
        {
            // Reentrancy guard — prevent double death from simultaneous damage sources
            if (deathProcessed) return;
            deathProcessed = true;

            // Stop our own auto-attack if active
            isAutoAttacking = false;

            // Transition to Dead state
            stateMachine.TryTransition(EntityState.Dead);

            // Publish death event
            EventBus.Publish(new EntityDiedEvent(
                entityNetId: netId,
                killerNetId: killerNetId
            ));

            // Play death animation
            RpcPlayDeathAnimation();

            // Server sends death text + XP award (Constitution XIV)
            string deadName = playerCharacter.characterName;
            if (NetworkServer.spawned.TryGetValue(killerNetId, out var killerIdentity))
            {
                string killerName = killerIdentity.GetComponent<PlayerCharacter>()?.characterName
                    ?? killerIdentity.GetComponent<MobIdentity>()?.syncMobName
                    ?? "Unknown";

                // Death text to killer
                killerIdentity.connectionToClient?.Send(new ChatMessage
                {
                    channel = ChatChannel.System,
                    text = CombatTextFormatter.FormatKill(deadName)
                });

                // Death text to the dying player
                connectionToClient?.Send(new ChatMessage
                {
                    channel = ChatChannel.System,
                    text = CombatTextFormatter.FormatDeath(deadName, killerName)
                });

                int killerLevel = killerIdentity.GetComponent<PlayerCharacter>()?.level ?? 1;
                int baseXP = XPReward.CalculateKillXP(killerLevel, playerCharacter.level);
                EventBus.Publish(new XPAwardRequestedEvent(killerNetId, playerCharacter.level, baseXP));
            }

            // Corpse creation + respawn handled by server managers that subscribe to
            // EntityDiedEvent via EventBus. No direct reference needed.
        }

        // ── Helpers ─────────────────────────────────────────────

        private void StopAutoAttack()
        {
            if (!isAutoAttacking) return;
            isAutoAttacking = false;

            // Return to Idle if we're still in Combat state
            if (stateMachine.CurrentState == EntityState.Combat)
                stateMachine.TryTransition(EntityState.Idle);
        }

        // ── Animation RPCs ──────────────────────────────────────

        // Layer indices matching CharacterAnimator.controller
        private const int UpperBodyLayer = 1;
        private const int FullBodyOverrideLayer = 2;

        [ClientRpc]
        private void RpcPlayAttackAnimation()
        {
            var model = GetComponent<PlayerModel>();
            if (model != null && model.CurrentModel != null)
            {
                var animator = model.CurrentModel.GetComponent<Animator>();
                if (animator != null)
                {
                    // Enable upper body layer for attack, then reset after clip
                    if (UpperBodyLayer < animator.layerCount)
                        animator.SetLayerWeight(UpperBodyLayer, 1f);
                    animator.SetTrigger(AttackTriggerHash);
                    StartCoroutine(ResetLayerWeightAfterDelay(animator, UpperBodyLayer, 0.6f));
                }
            }
        }

        [ClientRpc]
        private void RpcPlayDeathAnimation()
        {
            var model = GetComponent<PlayerModel>();
            if (model != null && model.CurrentModel != null)
            {
                var animator = model.CurrentModel.GetComponent<Animator>();
                if (animator != null)
                {
                    animator.SetBool(IsDeadHash, true);
                    // Death uses full body override layer
                    if (FullBodyOverrideLayer < animator.layerCount)
                        animator.SetLayerWeight(FullBodyOverrideLayer, 1f);
                }
            }
        }

        /// <summary>
        /// Called by ServerGameManager on respawn to reset death animation on clients.
        /// </summary>
        [Server]
        public void ResetDeathAnimation()
        {
            deathProcessed = false; // Reset reentrancy guard on respawn
            RpcResetDeathAnimation();
        }

        [ClientRpc]
        private void RpcResetDeathAnimation()
        {
            var model = GetComponent<PlayerModel>();
            if (model != null && model.CurrentModel != null)
            {
                var animator = model.CurrentModel.GetComponent<Animator>();
                if (animator != null)
                {
                    animator.SetBool(IsDeadHash, false);
                    // Reset full body override on respawn
                    if (FullBodyOverrideLayer < animator.layerCount)
                        animator.SetLayerWeight(FullBodyOverrideLayer, 0f);
                }
            }
        }

        private System.Collections.IEnumerator ResetLayerWeightAfterDelay(Animator anim, int layer, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (anim != null && layer < anim.layerCount)
                anim.SetLayerWeight(layer, 0f);
        }
    }
}
