using System;
using Mirror;
using Empire2.Shared.Messages;
using UnityEngine;

namespace Empire2.Client.Services
{
    /// <summary>
    /// Client-side shop/vendor service. Registers message handlers, caches vendor state,
    /// exposes events for UI. UI never touches Mirror directly (Constitution III).
    /// </summary>
    public class ClientShopService : MonoBehaviour
    {
        public static ClientShopService Instance { get; private set; }

        // Cached state
        public bool IsShopOpen { get; private set; }
        public uint CurrentVendorNetId { get; private set; }
        public ShopItemInfo[] ShopItems { get; private set; }

        // Events for UI
        public event Action<uint, ShopItemInfo[]> OnShopOpened; // vendorNetId, items
        public event Action<bool, string, int> OnShopResult; // success, message, newGold

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            NetworkClient.RegisterHandler<ShopOpenMessage>(HandleShopOpen);
            NetworkClient.RegisterHandler<ShopResultMessage>(HandleShopResult);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;

            if (NetworkClient.active)
            {
                NetworkClient.UnregisterHandler<ShopOpenMessage>();
                NetworkClient.UnregisterHandler<ShopResultMessage>();
            }
        }

        // ── Message Handlers ─────────────────────────────────────

        private void HandleShopOpen(ShopOpenMessage msg)
        {
            IsShopOpen = true;
            CurrentVendorNetId = msg.vendorNetId;
            ShopItems = msg.items;
            OnShopOpened?.Invoke(msg.vendorNetId, msg.items);
        }

        private void HandleShopResult(ShopResultMessage msg)
        {
            OnShopResult?.Invoke(msg.success, msg.message, msg.newGold);
        }

        // ── Public API (called by UI) ────────────────────────────

        public void CloseShop()
        {
            IsShopOpen = false;
            CurrentVendorNetId = 0;
            ShopItems = null;
        }
    }
}
