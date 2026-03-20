using Mirror;
using Empire2.Shared.Data;

namespace Empire2.Shared.Messages
{
    // ── Full State Sync (on login/spawn) ─────────────────────────

    public struct InventorySyncMessage : NetworkMessage
    {
        public InventorySlot[] slots;
    }

    public struct EquipmentSyncMessage : NetworkMessage
    {
        public int[] equippedItemIds;
    }

    // ── Delta Updates (on individual changes) ────────────────────

    public struct InventorySlotUpdateMessage : NetworkMessage
    {
        public int slotIndex;
        public int itemId;
        public int stackCount;
    }

    public struct EquipmentSlotUpdateMessage : NetworkMessage
    {
        public int slotEnum;
        public int itemId;
    }

    // ── Loot Window ──────────────────────────────────────────────

    public struct LootWindowItem
    {
        public int itemId;
        public int count;
        public int index;
    }

    public struct LootWindowMessage : NetworkMessage
    {
        public uint corpseNetId;
        public LootWindowItem[] items;
    }

    public struct LootWindowRequestMessage : NetworkMessage
    {
        public uint corpseNetId;
    }

    public struct LootResultMessage : NetworkMessage
    {
        public bool success;
        public string message;
    }
}
