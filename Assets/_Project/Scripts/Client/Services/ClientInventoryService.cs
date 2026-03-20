using System;
using Mirror;
using Empire2.Shared.Data;
using Empire2.Shared.Messages;
using UnityEngine;

namespace Empire2.Client.Services
{
    /// <summary>
    /// Client-side inventory service. Registers message handlers, caches local state,
    /// exposes events for UI. UI never touches Mirror directly (Constitution III).
    /// </summary>
    public class ClientInventoryService : MonoBehaviour
    {
        public static ClientInventoryService Instance { get; private set; }

        // Cached local state (mirror of server state)
        public InventorySlot[] InventorySlots { get; private set; }
        public int[] EquippedItemIds { get; private set; }

        // Events for UI
        public event Action OnInventoryUpdated;
        public event Action<int> OnInventorySlotUpdated; // slot index
        public event Action OnEquipmentUpdated;
        public event Action<int> OnEquipmentSlotUpdated; // EquipSlot enum int
        public event Action<uint, LootWindowItem[]> OnLootWindowOpened; // corpseNetId, items
        public event Action<bool, string> OnLootResult;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            InventorySlots = new InventorySlot[40];
            for (int i = 0; i < 40; i++)
                InventorySlots[i] = InventorySlot.Empty;

            EquippedItemIds = new int[22];
            for (int i = 0; i < 22; i++)
                EquippedItemIds[i] = -1;
        }

        private void Start()
        {
            NetworkClient.RegisterHandler<InventorySyncMessage>(HandleInventorySync);
            NetworkClient.RegisterHandler<InventorySlotUpdateMessage>(HandleSlotUpdate);
            NetworkClient.RegisterHandler<EquipmentSyncMessage>(HandleEquipmentSync);
            NetworkClient.RegisterHandler<EquipmentSlotUpdateMessage>(HandleEquipSlotUpdate);
            NetworkClient.RegisterHandler<LootWindowMessage>(HandleLootWindow);
            NetworkClient.RegisterHandler<LootResultMessage>(HandleLootResult);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;

            if (NetworkClient.active)
            {
                NetworkClient.UnregisterHandler<InventorySyncMessage>();
                NetworkClient.UnregisterHandler<InventorySlotUpdateMessage>();
                NetworkClient.UnregisterHandler<EquipmentSyncMessage>();
                NetworkClient.UnregisterHandler<EquipmentSlotUpdateMessage>();
                NetworkClient.UnregisterHandler<LootWindowMessage>();
                NetworkClient.UnregisterHandler<LootResultMessage>();
            }
        }

        // ── Message Handlers ─────────────────────────────────────

        private void HandleInventorySync(InventorySyncMessage msg)
        {
            if (msg.slots != null)
            {
                int count = Mathf.Min(msg.slots.Length, InventorySlots.Length);
                for (int i = 0; i < count; i++)
                    InventorySlots[i] = msg.slots[i];
            }
            OnInventoryUpdated?.Invoke();
        }

        private void HandleSlotUpdate(InventorySlotUpdateMessage msg)
        {
            if (msg.slotIndex >= 0 && msg.slotIndex < InventorySlots.Length)
            {
                InventorySlots[msg.slotIndex] = new InventorySlot
                {
                    ItemId = msg.itemId,
                    StackCount = msg.stackCount
                };
            }
            OnInventorySlotUpdated?.Invoke(msg.slotIndex);
            OnInventoryUpdated?.Invoke();
        }

        private void HandleEquipmentSync(EquipmentSyncMessage msg)
        {
            if (msg.equippedItemIds != null)
            {
                int count = Mathf.Min(msg.equippedItemIds.Length, EquippedItemIds.Length);
                for (int i = 0; i < count; i++)
                    EquippedItemIds[i] = msg.equippedItemIds[i];
            }
            OnEquipmentUpdated?.Invoke();
        }

        private void HandleEquipSlotUpdate(EquipmentSlotUpdateMessage msg)
        {
            if (msg.slotEnum >= 0 && msg.slotEnum < EquippedItemIds.Length)
                EquippedItemIds[msg.slotEnum] = msg.itemId;

            OnEquipmentSlotUpdated?.Invoke(msg.slotEnum);
            OnEquipmentUpdated?.Invoke();
        }

        private void HandleLootWindow(LootWindowMessage msg)
        {
            OnLootWindowOpened?.Invoke(msg.corpseNetId, msg.items);
        }

        private void HandleLootResult(LootResultMessage msg)
        {
            OnLootResult?.Invoke(msg.success, msg.message);
        }

        // ── Public API (called by UI) ────────────────────────────

        public void RequestLootWindow(uint corpseNetId)
        {
            var localPlayer = NetworkClient.localPlayer;
            if (localPlayer == null) return;
            var inv = localPlayer.GetComponent<NetworkBehaviours.PlayerInventory>();
            if (inv != null) inv.CmdRequestLootWindow(corpseNetId);
        }

        public void RequestLootItem(uint corpseNetId, int lootIndex)
        {
            var localPlayer = NetworkClient.localPlayer;
            if (localPlayer == null) return;
            var inv = localPlayer.GetComponent<NetworkBehaviours.PlayerInventory>();
            if (inv != null) inv.CmdLootItem(corpseNetId, lootIndex);
        }

        public void RequestDestroyItem(int slotIndex)
        {
            var localPlayer = NetworkClient.localPlayer;
            if (localPlayer == null) return;
            var inv = localPlayer.GetComponent<NetworkBehaviours.PlayerInventory>();
            if (inv != null) inv.CmdDestroyItem(slotIndex);
        }

        public void RequestUseItem(int slotIndex)
        {
            var localPlayer = NetworkClient.localPlayer;
            if (localPlayer == null) return;
            var inv = localPlayer.GetComponent<NetworkBehaviours.PlayerInventory>();
            if (inv != null) inv.CmdUseItem(slotIndex);
        }

        public void RequestEquipFromInventory(int inventorySlotIndex)
        {
            var localPlayer = NetworkClient.localPlayer;
            if (localPlayer == null) return;
            var equip = localPlayer.GetComponent<NetworkBehaviours.PlayerEquipment>();
            if (equip != null) equip.CmdEquipFromInventory(inventorySlotIndex);
        }

        public void RequestUnequip(EquipSlot slot)
        {
            var localPlayer = NetworkClient.localPlayer;
            if (localPlayer == null) return;
            var equip = localPlayer.GetComponent<NetworkBehaviours.PlayerEquipment>();
            if (equip != null) equip.CmdUnequipToInventory((int)slot);
        }
    }
}
