using System;
using Mirror;
using Empire2.Shared.Messages;
using UnityEngine;

namespace Empire2.Client.Services
{
    /// <summary>
    /// Client-side trade service. Registers message handlers, caches trade window state,
    /// exposes events for UI. UI never touches Mirror directly (Constitution III).
    /// </summary>
    public class ClientTradeService : MonoBehaviour
    {
        public static ClientTradeService Instance { get; private set; }

        // Cached trade state
        public bool IsTrading { get; private set; }
        public TradeSlot[] MyItems { get; private set; }
        public TradeSlot[] TheirItems { get; private set; }
        public int MyGoldOffer { get; private set; }
        public int TheirGoldOffer { get; private set; }
        public bool TheyConfirmed { get; private set; }

        // Events for UI
        public event Action OnTradeUpdated;
        public event Action<bool, string> OnTradeResult;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            NetworkClient.RegisterHandler<TradeUpdateMessage>(HandleTradeUpdate);
            NetworkClient.RegisterHandler<TradeResultMessage>(HandleTradeResult);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;

            if (NetworkClient.active)
            {
                NetworkClient.UnregisterHandler<TradeUpdateMessage>();
                NetworkClient.UnregisterHandler<TradeResultMessage>();
            }
        }

        // ── Message Handlers ─────────────────────────────────────

        private void HandleTradeUpdate(TradeUpdateMessage msg)
        {
            IsTrading = true;
            MyItems = msg.myItems;
            TheirItems = msg.theirItems;
            MyGoldOffer = msg.myGoldOffer;
            TheirGoldOffer = msg.theirGoldOffer;
            TheyConfirmed = msg.theyConfirmed;
            OnTradeUpdated?.Invoke();
        }

        private void HandleTradeResult(TradeResultMessage msg)
        {
            if (msg.success || msg.message == "Trade cancelled." || msg.message == "Trade complete!")
                ClearTrade();
            OnTradeResult?.Invoke(msg.success, msg.message);
        }

        // ── Public API (called by UI) ────────────────────────────

        public void RequestTrade(uint targetNetId)
        {
            NetworkClient.Send(new TradeRequestMessage { targetNetId = targetNetId });
        }

        public void AcceptTrade()
        {
            NetworkClient.Send(new TradeResponseMessage { accepted = true });
        }

        public void DeclineTrade()
        {
            NetworkClient.Send(new TradeResponseMessage { accepted = false });
        }

        public void AddItem(int inventorySlotIndex)
        {
            NetworkClient.Send(new TradeAddItemMessage { inventorySlotIndex = inventorySlotIndex });
        }

        public void SetGold(int amount)
        {
            NetworkClient.Send(new TradeSetGoldMessage { goldAmount = amount });
        }

        public void Confirm()
        {
            NetworkClient.Send(new TradeConfirmMessage());
        }

        public void Cancel()
        {
            NetworkClient.Send(new TradeCancelMessage());
        }

        private void ClearTrade()
        {
            IsTrading = false;
            MyItems = null;
            TheirItems = null;
            MyGoldOffer = 0;
            TheirGoldOffer = 0;
            TheyConfirmed = false;
        }
    }
}
