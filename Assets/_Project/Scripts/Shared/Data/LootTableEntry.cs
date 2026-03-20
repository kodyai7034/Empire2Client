using System;

namespace Empire2.Shared.Data
{
    [Serializable]
    public struct LootTableEntry
    {
        public int itemId;
        /// <summary>Drop chance 0.0 to 1.0 (e.g., 0.05 = 5%).</summary>
        public float dropChance;
        public int minCount;
        public int maxCount;
    }
}
