using Mirror;

namespace Empire2.Shared.Messages
{
    /// <summary>Server → Client: shop inventory for display.</summary>
    public struct ShopOpenMessage : NetworkMessage
    {
        public uint vendorNetId;
        public ShopItemInfo[] items;
    }

    public struct ShopItemInfo
    {
        public int itemId;
        public int price;
    }

    /// <summary>Server → Client: result of a buy/sell transaction.</summary>
    public struct ShopResultMessage : NetworkMessage
    {
        public bool success;
        public string message;
        public int newGold;
    }
}
