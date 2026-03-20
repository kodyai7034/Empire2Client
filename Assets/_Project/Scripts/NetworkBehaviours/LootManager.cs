using System.Collections.Generic;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;
using Empire2.Shared.Events;
using Empire2.Shared.Messages;
using Empire2.Shared.Utility;
using Mirror;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    public struct LootItem
    {
        public int ItemId;
        public int Count;
        public bool Looted;
    }

    /// <summary>
    /// Server-side loot management. Tracks corpse loot, handles despawn timers.
    /// Lives in NetworkBehaviours layer because Commands on PlayerInventory need access.
    /// Subscribes to EntityDiedEvent to auto-generate loot on mob death (no direct coupling).
    /// </summary>
    public class LootManager : MonoBehaviour
    {
        public static LootManager Instance { get; private set; }

        [SerializeField] private float corpseLootDespawnTime = 300f; // 5 minutes
        [SerializeField] private float lootRange = 10f; // Max distance to loot a corpse

        private readonly Dictionary<uint, List<LootItem>> corpseLoot = new();
        private readonly Dictionary<uint, float> corpseTimers = new();

        public float LootRange => lootRange;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;

            EventBus.Subscribe<EntityDiedEvent>(OnEntityDied);
            EventBus.Subscribe<ServerTickEvent>(OnServerTick);
        }

        private void OnDestroy()
        {
            EventBus.Unsubscribe<EntityDiedEvent>(OnEntityDied);
            EventBus.Unsubscribe<ServerTickEvent>(OnServerTick);
            if (Instance == this) Instance = null;
        }

        private void OnServerTick(ServerTickEvent evt)
        {
            if (!NetworkServer.active) return;
            if (corpseTimers.Count == 0) return;
            TickDespawnTimers(evt.DeltaTime);
        }

        // ── EventBus: Mob Death → Loot Generation ────────────────

        private void OnEntityDied(EntityDiedEvent evt)
        {
            if (!NetworkServer.active) return;

            // Only generate loot for mobs, not players
            if (!NetworkServer.spawned.TryGetValue(evt.EntityNetId, out var identity))
                return;

            var mob = identity.GetComponent<MobController>();
            if (mob == null) return;

            // Get loot table from MobDefinition via the mob's config
            var lootTable = mob.GetLootTable();
            if (lootTable == null) return;

            GenerateLoot(evt.EntityNetId, lootTable);
        }

        // ── Loot Operations ──────────────────────────────────────

        public void GenerateLoot(uint mobNetId, LootTable lootTable)
        {
            if (lootTable == null || lootTable.entries == null || lootTable.entries.Length == 0)
                return;

            var drops = LootRoller.Roll(lootTable.entries);
            if (drops.Count == 0) return;

            var items = new List<LootItem>();
            foreach (var drop in drops)
            {
                items.Add(new LootItem
                {
                    ItemId = drop.ItemId,
                    Count = drop.Count,
                    Looted = false
                });
            }

            corpseLoot[mobNetId] = items;
            corpseTimers[mobNetId] = corpseLootDespawnTime;
            Debug.Log($"[LootManager] Generated {items.Count} loot items for mob netId={mobNetId}");
        }

        public bool HasLoot(uint mobNetId)
        {
            if (!corpseLoot.TryGetValue(mobNetId, out var items))
                return false;

            for (int i = 0; i < items.Count; i++)
            {
                if (!items[i].Looted)
                    return true;
            }
            return false;
        }

        public LootWindowItem[] GetLootWindowItems(uint mobNetId)
        {
            if (!corpseLoot.TryGetValue(mobNetId, out var items))
                return new LootWindowItem[0];

            var result = new List<LootWindowItem>();
            for (int i = 0; i < items.Count; i++)
            {
                if (!items[i].Looted)
                {
                    result.Add(new LootWindowItem
                    {
                        itemId = items[i].ItemId,
                        count = items[i].Count,
                        index = i
                    });
                }
            }
            return result.ToArray();
        }

        public bool TryLootItem(uint mobNetId, int index, out int itemId, out int count)
        {
            itemId = -1;
            count = 0;

            if (!corpseLoot.TryGetValue(mobNetId, out var items))
                return false;

            if (index < 0 || index >= items.Count)
                return false;

            var item = items[index];
            if (item.Looted)
                return false;

            itemId = item.ItemId;
            count = item.Count;

            item.Looted = true;
            items[index] = item;

            if (!HasLoot(mobNetId))
                ClearLoot(mobNetId);

            return true;
        }

        /// <summary>
        /// Return a looted item to the corpse. Called when inventory is full.
        /// </summary>
        public void ReturnLootItem(uint mobNetId, int index)
        {
            if (!corpseLoot.TryGetValue(mobNetId, out var items))
                return;
            if (index < 0 || index >= items.Count)
                return;

            var item = items[index];
            item.Looted = false;
            items[index] = item;
        }

        public void ClearLoot(uint mobNetId)
        {
            corpseLoot.Remove(mobNetId);
            corpseTimers.Remove(mobNetId);
        }

        // ── Despawn Timers ───────────────────────────────────────

        // Reusable lists to avoid per-tick allocations
        private readonly List<uint> tickKeys = new();
        private readonly List<uint> tickExpired = new();

        private void TickDespawnTimers(float deltaTime)
        {
            tickKeys.Clear();
            tickKeys.AddRange(corpseTimers.Keys);
            tickExpired.Clear();

            foreach (var netId in tickKeys)
            {
                float remaining = corpseTimers[netId] - deltaTime;
                if (remaining <= 0f)
                    tickExpired.Add(netId);
                else
                    corpseTimers[netId] = remaining;
            }

            foreach (var netId in tickExpired)
                ClearLoot(netId);
        }
    }
}
