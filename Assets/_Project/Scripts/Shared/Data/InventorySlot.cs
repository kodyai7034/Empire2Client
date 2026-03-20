using System;

namespace Empire2.Shared.Data
{
    [Serializable]
    public struct InventorySlot
    {
        public int ItemId;
        public int StackCount;

        public bool IsEmpty => ItemId < 0 || StackCount <= 0;

        public static InventorySlot Empty => new InventorySlot { ItemId = -1, StackCount = 0 };
    }
}
