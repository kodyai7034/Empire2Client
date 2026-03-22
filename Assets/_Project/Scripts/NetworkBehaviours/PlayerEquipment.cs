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
    /// Player equipment — 22 named slots (EQ-style), server-authoritative.
    /// Stat bonuses from equipment are queried by combat/resource systems.
    /// Uses TargetRpc for sync (equipment is private to owning player).
    /// </summary>
    public class PlayerEquipment : NetworkBehaviour
    {
        public const int SlotCount = 22;

        // Server-only: equipped item IDs indexed by EquipSlot enum (-1 = empty)
        private readonly int[] equippedItems = new int[SlotCount];

        private void Awake()
        {
            for (int i = 0; i < SlotCount; i++)
                equippedItems[i] = -1;
        }

        public ItemDatabase Database => GameDatabases.Instance.itemDatabase;

        // ── Server: Equipment Operations ─────────────────────────

        /// <summary>
        /// Equip an item into a specific slot. Returns true if successful.
        /// Caller must handle removing from inventory.
        /// </summary>
        [Server]
        public bool Equip(int itemId, EquipSlot slot)
        {
            if (slot == EquipSlot.None || (int)slot < 0 || (int)slot >= SlotCount)
                return false;

            equippedItems[(int)slot] = itemId;
            SendEquipSlotUpdate(slot);
            RecalculateStats();

            EventBus.Publish(new ItemEquippedEvent(netId, itemId, slot));
            return true;
        }

        /// <summary>
        /// Unequip a slot. Returns the item ID that was in the slot (-1 if empty).
        /// Caller must handle adding to inventory.
        /// </summary>
        [Server]
        public int Unequip(EquipSlot slot)
        {
            if (slot == EquipSlot.None || (int)slot < 0 || (int)slot >= SlotCount)
                return -1;

            int itemId = equippedItems[(int)slot];
            if (itemId < 0) return -1;

            equippedItems[(int)slot] = -1;
            SendEquipSlotUpdate(slot);
            RecalculateStats();

            EventBus.Publish(new ItemUnequippedEvent(netId, itemId, slot));
            return itemId;
        }

        /// <summary>Get stat bonus from a single stat across all equipped items.</summary>
        public int GetEquipmentStatBonus(StatType stat)
        {
            if (GameDatabases.Instance.itemDatabase == null) return 0;

            int total = 0;
            for (int i = 0; i < SlotCount; i++)
            {
                if (equippedItems[i] < 0) continue;
                var def = GameDatabases.Instance.itemDatabase.GetItem(equippedItems[i]);
                if (def == null) continue;
                total += def.statBonuses.GetStat(stat);
            }
            return total;
        }

        /// <summary>Get total stat bonuses from all equipped items.</summary>
        public CharacterStats GetTotalEquipmentStats()
        {
            if (GameDatabases.Instance.itemDatabase == null) return default;

            var total = new CharacterStats();
            for (int i = 0; i < SlotCount; i++)
            {
                if (equippedItems[i] < 0) continue;
                var def = GameDatabases.Instance.itemDatabase.GetItem(equippedItems[i]);
                if (def == null) continue;
                total = total + def.statBonuses;
            }
            return total;
        }

        [Server]
        public int[] GetAllEquippedIds()
        {
            var copy = new int[SlotCount];
            System.Array.Copy(equippedItems, copy, SlotCount);
            return copy;
        }

        [Server]
        public void SetEquippedItems(int[] data)
        {
            if (data == null) return;
            int count = Mathf.Min(data.Length, SlotCount);
            for (int i = 0; i < count; i++)
                equippedItems[i] = data[i];
        }

        public int GetEquippedItem(EquipSlot slot)
        {
            if ((int)slot < 0 || (int)slot >= SlotCount) return -1;
            return equippedItems[(int)slot];
        }

        // ── Server: Stat Recalculation ───────────────────────────

        [Server]
        private void RecalculateStats()
        {
            var resources = GetComponent<PlayerResources>();
            if (resources != null)
                resources.RecalculateMaxResources();
        }

        // ── Server: Sync ─────────────────────────────────────────

        [Server]
        public void SendFullSync(NetworkConnectionToClient conn)
        {
            var copy = new int[SlotCount];
            System.Array.Copy(equippedItems, copy, SlotCount);
            conn.Send(new EquipmentSyncMessage { equippedItemIds = copy });
        }

        [Server]
        private void SendEquipSlotUpdate(EquipSlot slot)
        {
            if (connectionToClient == null) return;
            connectionToClient.Send(new EquipmentSlotUpdateMessage
            {
                slotEnum = (int)slot,
                itemId = equippedItems[(int)slot]
            });
        }

        // ── Commands ─────────────────────────────────────────────

        [Command]
        public void CmdEquipFromInventory(int inventorySlotIndex)
        {
            var inventory = GetComponent<PlayerInventory>();
            if (inventory == null) return;

            var slot = inventory.GetSlot(inventorySlotIndex);
            if (slot.IsEmpty) return;

            if (inventory.Database == null) return;
            var def = inventory.Database.GetItem(slot.ItemId);
            if (def == null || def.equipSlot == EquipSlot.None) return;

            // Validate restrictions
            var character = GetComponent<PlayerCharacter>();
            if (character == null) return;

            string error = InventoryValidator.CanEquip(
                character.level, character.race, character.classType,
                def.requiredLevel, def.allowedRaces, def.allowedClasses,
                def.equipSlot);

            if (error != null)
            {
                connectionToClient.Send(new LootResultMessage { success = false, message = error });
                return;
            }

            // Find best slot (handles paired slots like Ring1/Ring2)
            EquipSlot targetSlot = InventoryValidator.FindBestSlot(def.equipSlot, equippedItems);

            // If slot is occupied, we need space for the swap.
            // RemoveItem frees a slot first, so check AFTER removal.
            int existingItemId = equippedItems[(int)targetSlot];

            // Remove from inventory first (frees the slot)
            inventory.RemoveItem(inventorySlotIndex, 1);

            // Swap existing equipped item to inventory if needed
            if (existingItemId >= 0)
            {
                equippedItems[(int)targetSlot] = -1;
                if (!inventory.AddItem(existingItemId, 1))
                {
                    // Rollback: restore equipped item and return inventory item
                    equippedItems[(int)targetSlot] = existingItemId;
                    inventory.AddItem(slot.ItemId, 1);
                    SendEquipSlotUpdate(targetSlot);
                    connectionToClient.Send(new LootResultMessage { success = false, message = "Inventory is full." });
                    return;
                }
            }

            // Equip new item
            Equip(slot.ItemId, targetSlot);
        }

        [Command]
        public void CmdUnequipToInventory(int equipSlotEnum)
        {
            var slot = (EquipSlot)equipSlotEnum;
            if ((int)slot < 0 || (int)slot >= SlotCount) return;
            if (equippedItems[(int)slot] < 0) return;

            var inventory = GetComponent<PlayerInventory>();
            if (inventory == null || !inventory.HasFreeSlot())
            {
                connectionToClient.Send(new LootResultMessage { success = false, message = "Inventory is full." });
                return;
            }

            int itemId = Unequip(slot);
            if (itemId >= 0)
                inventory.AddItem(itemId, 1);
        }
    }
}
