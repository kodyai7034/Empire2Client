using Mirror;

namespace Empire2.Shared.Messages
{
    public struct TradeRequestMessage : NetworkMessage
    {
        public uint targetNetId;
    }

    public struct TradeResponseMessage : NetworkMessage
    {
        public bool accepted;
    }

    /// <summary>Server → both traders: current trade state.</summary>
    public struct TradeUpdateMessage : NetworkMessage
    {
        public TradeSlot[] myItems;
        public TradeSlot[] theirItems;
        public int myGoldOffer;
        public int theirGoldOffer;
        public bool theyConfirmed;
    }

    public struct TradeSlot
    {
        public int itemId;
        public int count;
    }

    public struct TradeAddItemMessage : NetworkMessage
    {
        public int inventorySlotIndex;
    }

    public struct TradeSetGoldMessage : NetworkMessage
    {
        public int goldAmount;
    }

    public struct TradeConfirmMessage : NetworkMessage { }

    public struct TradeCancelMessage : NetworkMessage { }

    public struct TradeResultMessage : NetworkMessage
    {
        public bool success;
        public string message;
    }
}
