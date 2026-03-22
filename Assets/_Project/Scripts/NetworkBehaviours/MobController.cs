using Mirror;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;
using Empire2.Shared.Events;
using Empire2.Shared.Messages;
using Empire2.Shared.StateMachine;
using Empire2.Shared.Utility;
using UnityEngine;
using UnityEngine.AI;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// Mob AI and combat behavior. Server-authoritative.
    /// Identity (name/level/class/model) lives on MobIdentity.
    /// Resources (HP/Mana) live on MobResources.
    /// This component owns: state machine, threat, combat, death, respawn, pathfinding.
    /// </summary>
    [RequireComponent(typeof(MobIdentity))]
    [RequireComponent(typeof(MobResources))]
    public class MobController : NetworkBehaviour
    {
        [SyncVar] public int syncState;

        // Facade properties — external systems read these without knowing about MobIdentity/MobResources
        public string syncMobName => mobIdentity != null ? mobIdentity.syncMobName : "";
        public int syncLevel => mobIdentity != null ? mobIdentity.syncLevel : 1;
        public ClassType syncClassType => mobIdentity != null ? mobIdentity.syncClassType : ClassType.Warrior;
        public int syncMaxHP => mobResources != null ? mobResources.syncMaxHP : 0;
        public int syncCurrentHP => mobResources != null ? mobResources.syncCurrentHP : 0;

        // Server-only: AI + combat state
        private StateMachine<NpcState> stateMachine;
        private NetworkIdentity currentTarget;
        private float attackTimer;
        private float attackSpeed;
        private float meleeRange;
        private float aggroRange;
        private float leashRange;
        private float respawnDelay;
        private float respawnTimer;
        private bool isDead;
        private NavMeshAgent navAgent;
        private readonly ThreatTable threatTable = new();

        // Cached sibling references
        private MobIdentity mobIdentity;
        private MobResources mobResources;
        private EntityEffects entityEffects;

        // Animation hashes
        private static readonly int AttackTriggerHash = Animator.StringToHash("Attack");
        private static readonly int IsDeadHash = Animator.StringToHash("IsDead");

        // ── Lifecycle ───────────────────────────────────────────

        private void Awake()
        {
            mobIdentity = GetComponent<MobIdentity>();
            mobResources = GetComponent<MobResources>();
            entityEffects = GetComponent<EntityEffects>();
        }

        // Cached weather multiplier — updated via ZoneWeatherChangedEvent
        private float aggroWeatherMultiplier = 1f;

        public override void OnStartServer()
        {
            base.OnStartServer();
            EventBus.Subscribe<ThreatGeneratedEvent>(OnThreatGenerated);
            EventBus.Subscribe<ServerTickEvent>(OnServerTick);
            EventBus.Subscribe<ZoneWeatherChangedEvent>(OnZoneWeatherChanged);
        }

        public override void OnStopServer()
        {
            EventBus.Unsubscribe<ThreatGeneratedEvent>(OnThreatGenerated);
            EventBus.Unsubscribe<ServerTickEvent>(OnServerTick);
            EventBus.Unsubscribe<ZoneWeatherChangedEvent>(OnZoneWeatherChanged);
            base.OnStopServer();
        }

        private void OnZoneWeatherChanged(ZoneWeatherChangedEvent evt)
        {
            if (evt.ZoneId == mobIdentity.zoneId)
                aggroWeatherMultiplier = evt.AggroRangeMultiplier;
        }

        // ── Initialization ──────────────────────────────────────

        [Server]
        public void Initialize(MobDefinition def)
        {
            attackSpeed = def.attackSpeed;
            meleeRange = def.meleeRange;
            aggroRange = def.aggroRange;
            leashRange = def.leashRange;
            respawnDelay = def.respawnDelay;

            stateMachine = StateConfig.CreateNpcStateMachine();
            syncState = (int)stateMachine.CurrentState;

            navAgent = GetComponent<NavMeshAgent>();
            if (navAgent != null)
            {
                if (NavMesh.SamplePosition(mobIdentity.spawnPosition, out _, 5f, NavMesh.AllAreas))
                    navAgent.stoppingDistance = meleeRange * 0.8f;
                else
                {
                    Debug.LogWarning($"[MobController] No NavMesh at {mobIdentity.spawnPosition} — disabling NavMeshAgent for {def.mobName}");
                    navAgent.enabled = false;
                }
            }
        }

        // ── Server Tick ─────────────────────────────────────────

        private void OnServerTick(ServerTickEvent evt)
        {
            if (stateMachine == null) return;

            switch ((NpcState)syncState)
            {
                case NpcState.Idle:
                    UpdateIdle();
                    break;
                case NpcState.Chase:
                    UpdateChase();
                    break;
                case NpcState.Attack:
                    UpdateAttack(evt.DeltaTime);
                    break;
                case NpcState.Dead:
                    UpdateDead(evt.DeltaTime);
                    break;
            }
        }

        // ── AI States ───────────────────────────────────────────

        private void UpdateIdle()
        {
            // Weather reduces aggro range (fog, storm, etc.)
            // aggroWeatherMultiplier is cached from ZoneWeatherChangedEvent — no cross-assembly reference
            var player = FindClosestPlayerInRange(aggroRange * aggroWeatherMultiplier);
            if (player != null)
            {
                threatTable.AddThreat(player.netId, 1f);
                SetTargetFromThreat();
            }
        }

        private void UpdateChase()
        {
            if (!IsTargetValid())
            {
                HandleTargetLost();
                return;
            }

            // Leash check — too far from spawn, reset and heal
            // Skip if spawnPosition was never set (zero vector = uninitialized mob)
            float distFromSpawn = Vector3.Distance(transform.position, mobIdentity.spawnPosition);
            if (mobIdentity.spawnPosition.sqrMagnitude > 0.01f && distFromSpawn > leashRange)
            {
                ResetToSpawn();
                return;
            }

            if (navAgent != null && navAgent.enabled)
                navAgent.SetDestination(currentTarget.transform.position);

            float distance = Vector3.Distance(transform.position, currentTarget.transform.position);
            if (distance <= meleeRange)
            {
                TransitionTo(NpcState.Attack);
                attackTimer = 0f;
            }
        }

        private void UpdateAttack(float deltaTime)
        {
            if (!IsTargetValid())
            {
                HandleTargetLost();
                return;
            }

            float distance = Vector3.Distance(transform.position, currentTarget.transform.position);
            if (distance > meleeRange * 1.5f)
            {
                TransitionTo(NpcState.Chase);
                return;
            }

            if (navAgent != null && navAgent.enabled)
                navAgent.ResetPath();

            var direction = currentTarget.transform.position - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(direction.normalized);

            attackTimer -= deltaTime;
            if (attackTimer <= 0f)
            {
                ExecuteAttack();
                attackTimer = attackSpeed;
            }
        }

        private void UpdateDead(float deltaTime)
        {
            respawnTimer -= deltaTime;
            if (respawnTimer <= 0f)
            {
                // Don't respawn while corpse still has loot — wait for loot timer or full loot
                var lootMgr = LootManager.Instance;
                if (lootMgr != null && lootMgr.HasLoot(netId))
                    return;

                Respawn();
            }
        }

        // ── Combat ──────────────────────────────────────────────

        private void ExecuteAttack()
        {
            if (currentTarget == null) return;

            var targetResources = currentTarget.GetComponent<PlayerResources>();
            var targetCharacter = currentTarget.GetComponent<PlayerCharacter>();
            if (targetResources == null || targetCharacter == null) return;
            if (!targetResources.IsAlive) return;

            int strength = entityEffects != null
                ? entityEffects.GetEffectiveStat(mobIdentity.stats, StatType.Strength)
                : mobIdentity.stats.GetStat(StatType.Strength);
            int damage = DamageCalculator.CalculateMeleeDamage(
                strength, mobIdentity.syncLevel, targetCharacter.level);

            int oldHP = targetResources.currentHP;
            targetResources.ModifyHP(-damage);

            EventBus.Publish(new EntityDamagedEvent(
                attackerNetId: netId, targetNetId: currentTarget.netId,
                amount: damage, damageType: ResistType.Physical));

            EventBus.Publish(new ResourceChangedEvent(
                entityNetId: currentTarget.netId, resourceType: ResourceType.HP,
                oldValue: oldHP, newValue: targetResources.currentHP, maxValue: targetResources.maxHP));

            RpcPlayAttackAnimation();

            // Server sends combat text directly (Constitution XIV)
            currentTarget.connectionToClient?.Send(new ChatMessage
            {
                channel = ChatChannel.IncomingHits,
                text = Shared.Utility.CombatTextFormatter.FormatDamageTaken(mobIdentity.syncMobName, damage)
            });

            if (!targetResources.IsAlive)
            {
                var targetCombat = currentTarget.GetComponent<PlayerCombat>();
                if (targetCombat != null)
                    targetCombat.ProcessDeath(netId);
                HandleTargetLost();
            }
        }

        /// <summary>Called by PlayerCombat/PlayerAbilities when a player hits this mob.</summary>
        [Server]
        public void TakeDamage(int amount, uint attackerNetId)
        {
            if (isDead) return;

            mobResources.ModifyHP(-amount);
            threatTable.AddThreat(attackerNetId, amount);
            EvaluateTopThreat();

            EventBus.Publish(new EntityDamagedEvent(
                attackerNetId: attackerNetId, targetNetId: netId,
                amount: amount, damageType: ResistType.Physical));

            if (!mobResources.IsAlive)
                ProcessDeath(attackerNetId);
        }

        /// <summary>Get this mob's loot table (read by LootManager on death).</summary>
        public LootTable GetLootTable() => mobIdentity.GetLootTable();

        // ── Threat ──────────────────────────────────────────────

        [Server]
        public void ApplyTaunt(uint taunterNetId, float bonus)
        {
            var (_, topThreat) = threatTable.GetTopThreat();
            threatTable.SetThreat(taunterNetId, topThreat + bonus);
            EvaluateTopThreat();
        }

        public bool IsEngagedWith(uint playerNetId)
        {
            return threatTable.HasPlayer(playerNetId) ||
                   (currentTarget != null && currentTarget.netId == playerNetId);
        }

        private void OnThreatGenerated(ThreatGeneratedEvent evt)
        {
            if (isDead) return;
            if (evt.TargetMobNetId != 0 && evt.TargetMobNetId != netId) return;
            if (evt.TargetMobNetId == 0 && !IsEngagedWith(evt.SourceNetId)) return;

            threatTable.AddThreat(evt.SourceNetId, evt.Amount);
            EvaluateTopThreat();
        }

        [Server]
        private void EvaluateTopThreat()
        {
            uint currentNetId = currentTarget != null ? currentTarget.netId : 0;
            uint topNetId = threatTable.GetTopTarget(currentNetId);

            if (topNetId == 0)
            {
                if (currentTarget != null) HandleTargetLost();
                return;
            }

            if (topNetId != currentNetId)
            {
                if (NetworkServer.spawned.TryGetValue(topNetId, out var newTarget))
                {
                    currentTarget = newTarget;
                    if ((NpcState)syncState == NpcState.Idle)
                        TransitionTo(NpcState.Chase);
                }
            }
        }

        private void SetTargetFromThreat()
        {
            var (topId, _) = threatTable.GetTopThreat();
            if (topId == 0) return;
            if (NetworkServer.spawned.TryGetValue(topId, out var target))
            {
                currentTarget = target;
                TransitionTo(NpcState.Chase);
                RpcPlayAggroSFX();
            }
        }

        // ── Death & Respawn ─────────────────────────────────────

        [Server]
        private void ProcessDeath(uint killerNetId)
        {
            isDead = true;
            stateMachine.ForceState(NpcState.Dead);
            syncState = (int)NpcState.Dead;

            if (navAgent != null) navAgent.enabled = false;
            currentTarget = null;
            threatTable.Clear();

            EventBus.Publish(new EntityDiedEvent(entityNetId: netId, killerNetId: killerNetId));

            if (NetworkServer.spawned.TryGetValue(killerNetId, out var killerIdentity))
            {
                var killerCharacter = killerIdentity.GetComponent<PlayerCharacter>();
                int killerLevel = killerCharacter != null ? killerCharacter.level : 1;
                int baseXP = XPReward.CalculateKillXP(killerLevel, mobIdentity.syncLevel);
                EventBus.Publish(new XPAwardRequestedEvent(killerNetId, mobIdentity.syncLevel, baseXP));
            }

            respawnTimer = respawnDelay;
            RpcPlayDeathAnimation();
        }

        [Server]
        private void Respawn()
        {
            isDead = false;
            threatTable.Clear();
            mobResources.ResetToFull();

            transform.position = mobIdentity.spawnPosition;
            if (navAgent != null)
            {
                navAgent.enabled = true;
                navAgent.Warp(mobIdentity.spawnPosition);
            }

            stateMachine.ForceState(NpcState.Idle);
            syncState = (int)NpcState.Idle;
            currentTarget = null;
            RpcResetDeathAnimation();
        }

        // ── Target Management ───────────────────────────────────

        private bool IsTargetValid()
        {
            if (currentTarget == null) return false;
            var resources = currentTarget.GetComponent<PlayerResources>();
            return resources != null && resources.IsAlive;
        }

        private void HandleTargetLost()
        {
            if (currentTarget != null)
                threatTable.RemovePlayer(currentTarget.netId);
            currentTarget = null;

            var players = threatTable.GetAllPlayers();
            foreach (var pid in players)
            {
                if (!NetworkServer.spawned.TryGetValue(pid, out var identity))
                { threatTable.RemovePlayer(pid); continue; }
                var resources = identity.GetComponent<PlayerResources>();
                if (resources == null || !resources.IsAlive)
                    threatTable.RemovePlayer(pid);
            }

            var (topId, _) = threatTable.GetTopThreat();
            if (topId != 0 && NetworkServer.spawned.TryGetValue(topId, out var nextTarget))
            {
                currentTarget = nextTarget;
                TransitionTo(NpcState.Chase);
            }
            else
            {
                ResetToSpawn();
            }
        }

        [Server]
        private void ResetToSpawn()
        {
            threatTable.Clear();
            currentTarget = null;
            mobResources.ResetToFull();

            if (navAgent != null && navAgent.enabled)
                navAgent.SetDestination(mobIdentity.spawnPosition);

            TransitionTo(NpcState.Idle);
        }

        private NetworkIdentity FindClosestPlayerInRange(float range)
        {
            NetworkIdentity closest = null;
            float closestDist = range;
            var mobScene = gameObject.scene;
            foreach (var kvp in NetworkServer.connections)
            {
                if (kvp.Value.identity == null) continue;
                // Zone filter: only consider players in the same scene
                if (kvp.Value.identity.gameObject.scene != mobScene) continue;
                var resources = kvp.Value.identity.GetComponent<PlayerResources>();
                if (resources == null || !resources.IsAlive) continue;
                float dist = Vector3.Distance(transform.position, kvp.Value.identity.transform.position);
                if (dist < closestDist) { closestDist = dist; closest = kvp.Value.identity; }
            }
            return closest;
        }

        private void TransitionTo(NpcState newState)
        {
            if (stateMachine.TryTransition(newState))
                syncState = (int)stateMachine.CurrentState;
        }

        // ── Animation RPCs ──────────────────────────────────────

        [ClientRpc]
        private void RpcPlayAttackAnimation()
        {
            var model = mobIdentity.CurrentModel;
            if (model != null)
            {
                var animator = model.GetComponent<Animator>();
                if (animator != null) animator.SetTrigger(AttackTriggerHash);
            }

            if (mobIdentity.attackSFX != null)
                AudioSource.PlayClipAtPoint(mobIdentity.attackSFX, transform.position);
        }

        [ClientRpc]
        private void RpcPlayDeathAnimation()
        {
            var model = mobIdentity.CurrentModel;
            if (model != null)
            {
                var animator = model.GetComponent<Animator>();
                if (animator != null) animator.SetBool(IsDeadHash, true);
            }

            if (mobIdentity.deathSFX != null)
                AudioSource.PlayClipAtPoint(mobIdentity.deathSFX, transform.position);
        }

        [ClientRpc]
        public void RpcResetDeathAnimation()
        {
            var model = mobIdentity.CurrentModel;
            if (model != null)
            {
                var animator = model.GetComponent<Animator>();
                if (animator != null) animator.SetBool(IsDeadHash, false);
            }
        }

        [ClientRpc]
        private void RpcPlayAggroSFX()
        {
            if (mobIdentity.aggroSFX != null)
                AudioSource.PlayClipAtPoint(mobIdentity.aggroSFX, transform.position);
        }
    }
}
