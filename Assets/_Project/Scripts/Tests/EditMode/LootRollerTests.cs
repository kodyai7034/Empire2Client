using NUnit.Framework;
using Empire2.Shared.Data;
using Empire2.Shared.Utility;

namespace Empire2.Tests.EditMode
{
    public class LootRollerTests
    {
        [Test]
        public void EmptyTable_ReturnsNothing()
        {
            var drops = LootRoller.Roll(null);
            Assert.AreEqual(0, drops.Count);

            drops = LootRoller.Roll(new LootTableEntry[0]);
            Assert.AreEqual(0, drops.Count);
        }

        [Test]
        public void GuaranteedDrop_AlwaysDrops()
        {
            var entries = new[]
            {
                new LootTableEntry { itemId = 1, dropChance = 1.0f, minCount = 1, maxCount = 1 }
            };

            for (int i = 0; i < 50; i++)
            {
                var drops = LootRoller.Roll(entries, new System.Random(i));
                Assert.AreEqual(1, drops.Count, $"Seed {i} failed to drop guaranteed item");
                Assert.AreEqual(1, drops[0].ItemId);
                Assert.AreEqual(1, drops[0].Count);
            }
        }

        [Test]
        public void ZeroDrop_NeverDrops()
        {
            var entries = new[]
            {
                new LootTableEntry { itemId = 1, dropChance = 0f, minCount = 1, maxCount = 1 }
            };

            for (int i = 0; i < 50; i++)
            {
                var drops = LootRoller.Roll(entries, new System.Random(i));
                Assert.AreEqual(0, drops.Count, $"Seed {i} dropped item with 0% chance");
            }
        }

        [Test]
        public void CountRange_Respected()
        {
            var entries = new[]
            {
                new LootTableEntry { itemId = 5, dropChance = 1.0f, minCount = 3, maxCount = 7 }
            };

            for (int i = 0; i < 100; i++)
            {
                var drops = LootRoller.Roll(entries, new System.Random(i));
                Assert.AreEqual(1, drops.Count);
                Assert.GreaterOrEqual(drops[0].Count, 3);
                Assert.LessOrEqual(drops[0].Count, 7);
            }
        }

        [Test]
        public void MultipleEntries_RollIndependently()
        {
            var entries = new[]
            {
                new LootTableEntry { itemId = 1, dropChance = 1.0f, minCount = 1, maxCount = 1 },
                new LootTableEntry { itemId = 2, dropChance = 1.0f, minCount = 1, maxCount = 1 },
                new LootTableEntry { itemId = 3, dropChance = 0f, minCount = 1, maxCount = 1 }
            };

            var drops = LootRoller.Roll(entries, new System.Random(42));
            Assert.AreEqual(2, drops.Count);
            Assert.AreEqual(1, drops[0].ItemId);
            Assert.AreEqual(2, drops[1].ItemId);
        }

        [Test]
        public void PartialDropRate_ProducesReasonableDistribution()
        {
            var entries = new[]
            {
                new LootTableEntry { itemId = 1, dropChance = 0.5f, minCount = 1, maxCount = 1 }
            };

            int dropCount = 0;
            int trials = 1000;
            for (int i = 0; i < trials; i++)
            {
                var drops = LootRoller.Roll(entries, new System.Random(i));
                if (drops.Count > 0) dropCount++;
            }

            // 50% drop rate: expect 400-600 drops out of 1000 (generous tolerance)
            Assert.Greater(dropCount, 350, $"Only {dropCount}/1000 dropped for 50% rate");
            Assert.Less(dropCount, 650, $"{dropCount}/1000 dropped for 50% rate");
        }
    }
}
