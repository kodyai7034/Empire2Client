using Mirror;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;
using Empire2.Shared.Events;
using Empire2.Shared.Messages;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// Player inventory — 40 slots, server-authoritative.
    /// Commands validated server-side: range checks, state machine gates, item validation.
    /// Uses TargetRpc for sync (inventory is private to owning player).
    /// </summary>
    public class PlayerInventory : NetworkBehaviour
    {
        public const int SlotCount = 40;

        // Server-only inventory state
        private readonly InventorySlot[] slots = new InventorySlot[SlotCount];

        private void Awake()
        {
            for (int i = 0; i < SlotCount; i++)
                slots[i] = InventorySlot.Empty;
        }

        public ItemDatabase Database => GameDatabases.Instance.itemDatabase;

        // ── Server: Inventory Operations ─────────────────────────

        /// <summary>
        /// Add an item to inventory. Stacks first, then uses empty slot.
        /// Returns true if all items were added.
        /// </summary>
        [Server]
        public bool AddItem(int itemId, int count)
        {
            if (GameDatabases.Instance.itemDatabase == null) return false;
            var def = GameDatabases.Instance.itemDatabase.GetItem(itemId);
            if (def == null) return false;

            int remaining = count;

            // Try stacking into existing slots first
            if (def.maxStackSize > 1)
            {
                for (int i = 0; i < SlotCount && remaining > 0; i++)
                {
                    if (slots[i].ItemId == itemId && slots[i].StackCount < def.maxStackSize)
                    {
                        int canAdd = Mathf.Min(remaining, def.maxStackSize - slots[i].StackCount);
                        slots[i].StackCount += canAdd;
                        remaining -= canAdd;
                        SendSlotUpdate(i);
                    }
                }
            }

            while (remaining > 0)
            {
                int emptySlot = FindEmptySlot();
                if (emptySlot < 0) return false;

                int stackSize = Mathf.Min(remaining, def.maxStackSize);
                slots[emptySlot] = new InventorySlot { ItemId = itemId, StackCount = stackSize };
                remaining -= stackSize;
                SendSlotUpdate(emptySlot);
            }

            return true;
        }

        /// <summary>Remove count items from a specific slot.</summary>
        [Server]
        public bool RemoveItem(int slotIndex, int count)
        {
            if (slotIndex < 0 || slotIndex >= SlotCount) return false;
            if (slots[slotIndex].IsEmpty) return false;
            if (slots[slotIndex].StackCount < count) return false;

            slots[slotIndex].StackCount -= count;
            if (slots[slotIndex].StackCount <= 0)
                slots[slotIndex] = InventorySlot.Empty;

            SendSlotUpdate(slotIndex);
            return true;
        }

        [Server]
        public InventorySlot GetSlot(int index)
        {
            if (index < 0 || index >= SlotCount) return InventorySlot.Empty;
            return slots[index];
        }

        [Server]
        public InventorySlot[] GetAllSlots()
        {
            var copy = new InventorySlot[SlotCount];
            System.Array.Copy(slots, copy, SlotCount);
            return copy;
        }

        [Server]
        public void SetSlots(InventorySlot[] data)
        {
            if (data == null) return;
            int count = Mathf.Min(data.Length, SlotCount);
            for (int i = 0; i < count; i++)
                slots[i] = data[i];
        }

        [Server]
        public void ClearSlot(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= SlotCount) return;
            slots[slotIndex] = InventorySlot.Empty;
            SendSlotUpdate(slotIndex);
        }

        [Server]
        public int DecrementStack(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= SlotCount) return -1;
            if (slots[slotIndex].IsEmpty) return -1;

            int itemId = slots[slotIndex].ItemId;
            slots[slotIndex].StackCount--;
            if (slots[slotIndex].StackCount <= 0)
                slots[slotIndex] = InventorySlot.Empty;

            SendSlotUpdate(slotIndex);
            return itemId;
        }

        public bool HasFreeSlot() => FindEmptySlot() >= 0;

        /// <summary>Check if there are at least N free inventory slots.</summary>
        public bool HasFreeSlots(int count)
        {
            int free = 0;
            for (int i = 0; i < SlotCount; i++)
            {
                if (slots[i].IsEmpty)
                {
                    free++;
                    if (free >= count) return true;
                }
            }
            return false;
        }

        /// <summary>Count total quantity of a specific item across all slots.</summary>
        [Server]
        public int CountItem(int itemId)
        {
            int total = 0;
            for (int i = 0; i < SlotCount; i++)
            {
                if (slots[i].ItemId == itemId)
                    total += slots[i].StackCount;
            }
            return total;
        }

        /// <summary>Remove count of an item by item ID, searching across all slots.</summary>
        [Server]
        public bool RemoveItemById(int itemId, int count)
        {
            if (CountItem(itemId) < count) return false;

            int remaining = count;
            for (int i = 0; i < SlotCount && remaining > 0; i++)
            {
                if (slots[i].ItemId == itemId)
                {
                    int removeFromSlot = Mathf.Min(remaining, slots[i].StackCount);
                    slots[i].StackCount -= removeFromSlot;
                    remaining -= removeFromSlot;

                    if (slots[i].StackCount <= 0)
                        slots[i] = InventorySlot.Empty;

                    SendSlotUpdate(i);
                }
            }
            return true;
        }

        private int FindEmptySlot()
        {
            for (int i = 0; i < SlotCount; i++)
            {
                if (slots[i].IsEmpty) return i;
            }
            return -1;
        }

        // ── Server: Sync ─────────────────────────────────────────

        [Server]
        public void SendFullSync(NetworkConnectionToClient conn)
        {
            var copy = new InventorySlot[SlotCount];
            System.Array.Copy(slots, copy, SlotCount);
            conn.Send(new InventorySyncMessage { slots = copy });
        }

        [Server]
        private void SendSlotUpdate(int slotIndex)
        {
            if (connectionToClient == null) return;
            connectionToClient.Send(new InventorySlotUpdateMessage
            {
                slotIndex = slotIndex,
                itemId = slots[slotIndex].ItemId,
                stackCount = slots[slotIndex].StackCount
            });
        }

        // ── Commands (client → server, validated) ────────────────

        [Command]
        public void CmdRequestLootWindow(uint corpseNetId)
        {
            var lootMgr = LootManager.Instance;
            if (lootMgr == null || !lootMgr.HasLoot(corpseNetId))
            {
                connectionToClient.Send(new LootResultMessage { success = false, message = "Nothing to loot." });
                return;
            }

            // Ownership check — player corpses can only be looted by their owner
            var pc = GetComponent<PlayerCharacter>();
            if (pc != null && !lootMgr.CanPlayerLoot(corpseNetId, pc.characterId))
            {
                connectionToClient.Send(new LootResultMessage { success = false, message = "This is not your corpse." });
                return;
            }

            // Range check
            if (!IsCorpseInRange(corpseNetId, lootMgr.LootRange))
            {
                connectionToClient.Send(new LootResultMessage { success = false, message = "Too far away." });
                return;
            }

            var items = lootMgr.GetLootWindowItems(corpseNetId);
            connectionToClient.Send(new LootWindowMessage
            {
                corpseNetId = corpseNetId,
                items = items
            });
        }

        [Command]
        public void CmdLootItem(uint corpseNetId, int lootIndex)
        {
            var lootMgr = LootManager.Instance;
            if (lootMgr == null)
            {
                connectionToClient.Send(new LootResultMessage { success = false, message = "Loot not available." });
                return;
            }

            // Ownership check (Constitution XVI — every Command validates independently)
            var pc = GetComponent<PlayerCharacter>();
            if (pc != null && !lootMgr.CanPlayerLoot(corpseNetId, pc.characterId))
            {
                connectionToClient.Send(new LootResultMessage { success = false, message = "This is not your corpse." });
                return;
            }

            // Range check
            if (!IsCorpseInRange(corpseNetId, lootMgr.LootRange))
            {
                connectionToClient.Send(new LootResultMessage { success = false, message = "Too far away." });
                return;
            }

            if (!lootMgr.TryLootItem(corpseNetId, lootIndex, out int itemId, out int count))
            {
                connectionToClient.Send(new LootResultMessage { success = false, message = "Item already looted." });
                return;
            }

            if (!AddItem(itemId, count))
            {
                lootMgr.ReturnLootItem(corpseNetId, lootIndex);
                connectionToClient.Send(new LootResultMessage { success = false, message = "Inventory is full." });
                return;
            }

            connectionToClient.Send(new LootResultMessage { success = true, message = "" });
            EventBus.Publish(new ItemLootedEvent(netId, itemId, count));

            // Cleanup corpse loot if all items looted (safe — item already in inventory)
            lootMgr.CleanupIfEmpty(corpseNetId, netId);
        }

        [Command]
        public void CmdDestroyItem(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= SlotCount) return;
            if (slots[slotIndex].IsEmpty) return;

            int itemId = slots[slotIndex].ItemId;
            slots[slotIndex] = InventorySlot.Empty;
            SendSlotUpdate(slotIndex);

            EventBus.Publish(new ItemDestroyedEvent(netId, itemId, slotIndex));
        }

        [Command]
        public void CmdUseItem(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= SlotCount) return;
            if (slots[slotIndex].IsEmpty) return;

            if (GameDatabases.Instance.itemDatabase == null) return;
            var def = GameDatabases.Instance.itemDatabase.GetItem(slots[slotIndex].ItemId);
            if (def == null || def.itemType != ItemType.Consumable)
            {
                connectionToClient.Send(new LootResultMessage { success = false, message = "Cannot use this item." });
                return;
            }

            // State machine gate — can't use items while dead, stunned, etc.
            var stateMachine = GetComponent<EntityStateMachine>();
            if (stateMachine != null && !stateMachine.CanPerformAction(EntityAction.UseItem))
            {
                connectionToClient.Send(new LootResultMessage { success = false, message = "Cannot use items right now." });
                return;
            }

            var resources = GetComponent<PlayerResources>();
            if (resources == null)
            {
                connectionToClient.Send(new LootResultMessage { success = false, message = "Cannot use items." });
                return;
            }

            // Apply consumable effect
            switch (def.consumeEffect.effectType)
            {
                case ConsumableEffectType.HealHP:
                    resources.ModifyHP(def.consumeEffect.amount);
                    break;
                case ConsumableEffectType.RestoreMana:
                    resources.ModifyMana(def.consumeEffect.amount);
                    break;
                case ConsumableEffectType.RestoreEndurance:
                    resources.ModifyEndurance(def.consumeEffect.amount);
                    break;
            }

            int itemId = slots[slotIndex].ItemId;

            // Decrement stack
            slots[slotIndex].StackCount--;
            if (slots[slotIndex].StackCount <= 0)
                slots[slotIndex] = InventorySlot.Empty;

            SendSlotUpdate(slotIndex);
            EventBus.Publish(new ItemConsumedEvent(netId, itemId));
        }

        // ── Helpers ──────────────────────────────────────────────

        private bool IsCorpseInRange(uint corpseNetId, float maxRange)
        {
            if (!NetworkServer.spawned.TryGetValue(corpseNetId, out var corpseIdentity))
                return false;

            float distance = Vector3.Distance(transform.position, corpseIdentity.transform.position);
            return distance <= maxRange;
        }
    }
}
