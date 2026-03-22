using System.Collections.Generic;
using Mirror;
using Empire2.Shared.Data;
using Empire2.Shared.Events;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// Tracks active effects (damage shields, DoTs, HoTs, buffs, debuffs) on an entity.
    /// Server-authoritative: effects are added/removed/ticked on the server,
    /// synced to clients via SyncList for UI display.
    /// Works on both players and mobs.
    /// </summary>
    public class EntityEffects : NetworkBehaviour
    {
        /// <summary>
        /// Synced list of active effects. Clients read this for buff/debuff display.
        /// </summary>
        public readonly SyncList<ActiveEffect> activeEffects = new();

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

        // ── Server: Add/Remove ─────────────────────────────────────

        /// <summary>
        /// Apply a new effect to this entity. Server-only.
        /// Prevents stacking the same ability (refreshes duration instead).
        /// </summary>
        [Server]
        public void AddEffect(ActiveEffect effect)
        {
            // Check for existing effect from same ability — refresh instead of stack
            for (int i = 0; i < activeEffects.Count; i++)
            {
                if (activeEffects[i].sourceAbilityName == effect.sourceAbilityName)
                {
                    activeEffects[i] = effect; // Refresh duration
                    Debug.Log($"[EntityEffects] Refreshed {effect.sourceAbilityName} on netId={netId}");
                    return;
                }
            }

            activeEffects.Add(effect);
            EventBus.Publish(new EffectAppliedEvent(netId, effect.effectType, effect.sourceAbilityName, effect.remainingDuration));
            Debug.Log($"[EntityEffects] Applied {effect.sourceAbilityName} ({effect.effectType}) to netId={netId}, duration={effect.remainingDuration}s");
        }

        /// <summary>
        /// Remove all active effects. Called on death.
        /// </summary>
        [Server]
        public void ClearAllEffects()
        {
            for (int i = activeEffects.Count - 1; i >= 0; i--)
            {
                EventBus.Publish(new EffectExpiredEvent(netId, activeEffects[i].sourceAbilityName));
            }
            activeEffects.Clear();
        }

        /// <summary>
        /// Check if an effect from a specific ability is active.
        /// </summary>
        public bool HasEffect(string abilityName)
        {
            for (int i = 0; i < activeEffects.Count; i++)
            {
                if (activeEffects[i].sourceAbilityName == abilityName)
                    return true;
            }
            return false;
        }

        // ── Stat Modifier Queries ─────────────────────────────────────

        /// <summary>
        /// Sums all active buff/debuff stat modifiers for the given stat.
        /// Returns raw total (no clamping).
        /// </summary>
        public int GetStatModifierTotal(StatType stat)
        {
            int total = 0;
            for (int i = 0; i < activeEffects.Count; i++)
            {
                var effect = activeEffects[i];
                if ((effect.effectType == EffectType.Buff || effect.effectType == EffectType.Debuff)
                    && effect.statModifier.stat == stat && effect.statModifier.flatBonus != 0)
                {
                    total += effect.statModifier.flatBonus;
                }
            }
            return total;
        }

        /// <summary>
        /// Returns the effective stat value: base + all active modifiers, clamped to minimum 1.
        /// Single source of truth for all systems that need a stat value (combat, abilities, etc.).
        /// </summary>
        public int GetEffectiveStat(CharacterStats baseStats, StatType stat)
        {
            int baseStat = baseStats.GetStat(stat);
            int modifier = GetStatModifierTotal(stat);
            int effective = baseStat + modifier;
            return effective < 1 ? 1 : effective;
        }

        // ── Server: Tick ───────────────────────────────────────────

        private void OnServerTick(ServerTickEvent evt)
        {
            TickEffects(evt.DeltaTime);
        }

        [Server]
        private void TickEffects(float deltaTime)
        {
            for (int i = activeEffects.Count - 1; i >= 0; i--)
            {
                var effect = activeEffects[i];
                effect.Tick(deltaTime);

                // DoT/HoT tick
                if (effect.ShouldTick())
                {
                    ProcessEffectTick(effect);
                }

                // Check expiration
                if (effect.IsExpired)
                {
                    EventBus.Publish(new EffectExpiredEvent(netId, effect.sourceAbilityName));
                    activeEffects.RemoveAt(i);
                    continue;
                }

                // Write back the ticked effect
                activeEffects[i] = effect;
            }
        }

        [Server]
        private void ProcessEffectTick(ActiveEffect effect)
        {
            switch (effect.effectType)
            {
                case EffectType.DoT:
                    ApplyDamage(effect.amount, effect.casterNetId, effect.damageType);
                    break;
                case EffectType.HoT:
                    ApplyHeal(effect.amount);
                    break;
            }
        }

        // ── Server: Damage Shield Processing ───────────────────────

        /// <summary>
        /// Called when this entity is hit by a melee attack.
        /// Returns total reflected damage to apply to the attacker.
        /// Each damage shield fires independently.
        /// </summary>
        [Server]
        public void ProcessDamageShields(uint meleeAttackerNetId)
        {
            for (int i = 0; i < activeEffects.Count; i++)
            {
                var effect = activeEffects[i];
                if (effect.effectType != EffectType.DamageShield) continue;

                // Apply reflected damage to the attacker
                if (!NetworkServer.spawned.TryGetValue(meleeAttackerNetId, out var attackerIdentity))
                    continue;

                // Apply damage to attacker
                var attackerResources = attackerIdentity.GetComponent<PlayerResources>();
                if (attackerResources != null)
                {
                    int oldHP = attackerResources.currentHP;
                    attackerResources.ModifyHP(-effect.amount);
                    EventBus.Publish(new EntityDamagedEvent(netId, meleeAttackerNetId, effect.amount, effect.damageType));
                    EventBus.Publish(new ResourceChangedEvent(meleeAttackerNetId, ResourceType.HP, oldHP, attackerResources.currentHP, attackerResources.maxHP));

                    // Damage shield kill — trigger death on attacker
                    if (!attackerResources.IsAlive)
                    {
                        var attackerCombat = attackerIdentity.GetComponent<PlayerCombat>();
                        attackerCombat?.ProcessDeath(netId);
                    }
                }

                // Also handle mob attackers
                var attackerMob = attackerIdentity.GetComponent<MobController>();
                if (attackerMob != null)
                {
                    attackerMob.TakeDamage(effect.amount, netId);
                }
            }
        }

        // ── Helpers ────────────────────────────────────────────────

        // Cached for tick-rate paths
        private PlayerResources cachedResources;
        private MobController cachedMob;
        private PlayerCombat cachedCombat;
        private bool componentsCached;

        private void CacheComponents()
        {
            if (componentsCached) return;
            cachedResources = GetComponent<PlayerResources>();
            cachedMob = GetComponent<MobController>();
            cachedCombat = GetComponent<PlayerCombat>();
            componentsCached = true;
        }

        [Server]
        private void ApplyDamage(int amount, uint sourceNetId, ResistType damageType)
        {
            CacheComponents();

            if (cachedResources != null)
            {
                int oldHP = cachedResources.currentHP;
                cachedResources.ModifyHP(-amount);
                EventBus.Publish(new EntityDamagedEvent(sourceNetId, netId, amount, damageType));
                EventBus.Publish(new ResourceChangedEvent(netId, ResourceType.HP, oldHP, cachedResources.currentHP, cachedResources.maxHP));

                // DoT kill — trigger death processing (same pattern as melee/spell damage)
                if (!cachedResources.IsAlive && cachedCombat != null)
                    cachedCombat.ProcessDeath(sourceNetId);
                return;
            }

            if (cachedMob != null)
            {
                cachedMob.TakeDamage(amount, sourceNetId);
            }
        }

        [Server]
        private void ApplyHeal(int amount)
        {
            CacheComponents();
            var resources = cachedResources;
            if (resources != null)
            {
                int oldHP = resources.currentHP;
                resources.ModifyHP(amount);
                EventBus.Publish(new ResourceChangedEvent(netId, ResourceType.HP, oldHP, resources.currentHP, resources.maxHP));
            }
        }
    }
}
