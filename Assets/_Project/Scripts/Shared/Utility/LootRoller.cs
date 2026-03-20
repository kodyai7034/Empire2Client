using System.Collections.Generic;
using Empire2.Shared.Data;

namespace Empire2.Shared.Utility
{
    public struct LootDrop
    {
        public int ItemId;
        public int Count;
    }

    public static class LootRoller
    {
        /// <summary>
        /// Roll against a loot table's entries. Each entry rolls independently.
        /// Uses System.Random for testability (pass seed for deterministic tests).
        /// </summary>
        public static List<LootDrop> Roll(LootTableEntry[] entries, System.Random rng = null)
        {
            var drops = new List<LootDrop>();
            if (entries == null || entries.Length == 0)
                return drops;

            rng ??= new System.Random();

            for (int i = 0; i < entries.Length; i++)
            {
                var entry = entries[i];
                float roll = (float)rng.NextDouble();
                if (roll < entry.dropChance)
                {
                    int count = entry.minCount;
                    if (entry.maxCount > entry.minCount)
                        count = rng.Next(entry.minCount, entry.maxCount + 1);

                    if (count < 1) count = 1;

                    drops.Add(new LootDrop { ItemId = entry.itemId, Count = count });
                }
            }

            return drops;
        }
    }
}
