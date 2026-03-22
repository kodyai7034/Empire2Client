using System;
using UnityEngine;

namespace Empire2.ScriptableObjects
{
    [Serializable]
    public struct ShopEntry
    {
        public ItemDefinition item;
        public int priceOverride; // 0 = use item.buyPrice
    }

    /// <summary>
    /// Defines a vendor's inventory. Data-driven — new shops are created by
    /// duplicating and editing this asset, zero code changes.
    /// </summary>
    [CreateAssetMenu(fileName = "NewShop", menuName = "Empire2/Shop Definition")]
    public class ShopDefinition : ScriptableObject
    {
        public string shopName;
        public ShopEntry[] inventory;

        public int GetPrice(int index)
        {
            if (inventory == null || index < 0 || index >= inventory.Length) return -1;
            var entry = inventory[index];
            return entry.priceOverride > 0 ? entry.priceOverride : (entry.item != null ? entry.item.buyPrice : 0);
        }
    }
}
