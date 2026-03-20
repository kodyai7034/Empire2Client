using NUnit.Framework;
using Empire2.Shared.Data;
using Empire2.Shared.Utility;

namespace Empire2.Tests
{
    [TestFixture]
    public class InventorySerializerTests
    {
        // ── Inventory Round-Trip ────────────────────────────────────

        [Test]
        public void Inventory_EmptySlots_RoundTrips()
        {
            var slots = new InventorySlot[5];
            for (int i = 0; i < 5; i++)
                slots[i] = InventorySlot.Empty;

            string json = InventorySerializer.SerializeInventory(slots);
            var result = InventorySerializer.DeserializeInventory(json, 5);

            Assert.AreEqual(5, result.Length);
            for (int i = 0; i < 5; i++)
                Assert.IsTrue(result[i].IsEmpty, $"Slot {i} should be empty");
        }

        [Test]
        public void Inventory_SingleItem_RoundTrips()
        {
            var slots = new InventorySlot[40];
            for (int i = 0; i < 40; i++)
                slots[i] = InventorySlot.Empty;

            slots[3] = new InventorySlot { ItemId = 7, StackCount = 5 };

            string json = InventorySerializer.SerializeInventory(slots);
            var result = InventorySerializer.DeserializeInventory(json, 40);

            Assert.AreEqual(7, result[3].ItemId);
            Assert.AreEqual(5, result[3].StackCount);
            Assert.IsTrue(result[0].IsEmpty);
            Assert.IsTrue(result[39].IsEmpty);
        }

        [Test]
        public void Inventory_MultipleItems_RoundTrips()
        {
            var slots = new InventorySlot[10];
            for (int i = 0; i < 10; i++)
                slots[i] = InventorySlot.Empty;

            slots[0] = new InventorySlot { ItemId = 1, StackCount = 20 };
            slots[5] = new InventorySlot { ItemId = 12, StackCount = 1 };
            slots[9] = new InventorySlot { ItemId = 99, StackCount = 3 };

            string json = InventorySerializer.SerializeInventory(slots);
            var result = InventorySerializer.DeserializeInventory(json, 10);

            Assert.AreEqual(1, result[0].ItemId);
            Assert.AreEqual(20, result[0].StackCount);
            Assert.AreEqual(12, result[5].ItemId);
            Assert.AreEqual(1, result[5].StackCount);
            Assert.AreEqual(99, result[9].ItemId);
            Assert.AreEqual(3, result[9].StackCount);
        }

        [Test]
        public void Inventory_NullInput_ReturnsEmptyArray()
        {
            string json = InventorySerializer.SerializeInventory(null);
            Assert.AreEqual("[]", json);

            var result = InventorySerializer.DeserializeInventory(null, 5);
            Assert.AreEqual(5, result.Length);
            Assert.IsTrue(result[0].IsEmpty);
        }

        [Test]
        public void Inventory_EmptyJsonString_ReturnsEmptySlots()
        {
            var result = InventorySerializer.DeserializeInventory("[]", 40);
            Assert.AreEqual(40, result.Length);
            for (int i = 0; i < 40; i++)
                Assert.IsTrue(result[i].IsEmpty);
        }

        [Test]
        public void Inventory_OutOfBoundsSlot_Ignored()
        {
            // Manually craft JSON with slot index beyond capacity
            string json = "[{\"i\":5,\"n\":1,\"s\":999}]";
            var result = InventorySerializer.DeserializeInventory(json, 10);

            for (int i = 0; i < 10; i++)
                Assert.IsTrue(result[i].IsEmpty, $"Slot {i} should be empty — out-of-bounds index ignored");
        }

        // ── Equipment Round-Trip ────────────────────────────────────

        [Test]
        public void Equipment_EmptySlots_RoundTrips()
        {
            var equip = new int[22];
            for (int i = 0; i < 22; i++)
                equip[i] = -1;

            string json = InventorySerializer.SerializeEquipment(equip);
            var result = InventorySerializer.DeserializeEquipment(json, 22);

            Assert.AreEqual(22, result.Length);
            for (int i = 0; i < 22; i++)
                Assert.AreEqual(-1, result[i]);
        }

        [Test]
        public void Equipment_WithItems_RoundTrips()
        {
            var equip = new int[22];
            for (int i = 0; i < 22; i++)
                equip[i] = -1;

            equip[0] = 5;   // Head slot
            equip[6] = 12;  // Primary hand
            equip[21] = 99; // Last slot

            string json = InventorySerializer.SerializeEquipment(equip);
            var result = InventorySerializer.DeserializeEquipment(json, 22);

            Assert.AreEqual(5, result[0]);
            Assert.AreEqual(12, result[6]);
            Assert.AreEqual(99, result[21]);
            Assert.AreEqual(-1, result[1]);
            Assert.AreEqual(-1, result[10]);
        }

        [Test]
        public void Equipment_NullInput_ReturnsEmptyJson()
        {
            string json = InventorySerializer.SerializeEquipment(null);
            Assert.AreEqual("{}", json);

            var result = InventorySerializer.DeserializeEquipment(null, 22);
            Assert.AreEqual(22, result.Length);
            Assert.AreEqual(-1, result[0]);
        }

        [Test]
        public void Equipment_EmptyJsonObject_ReturnsEmptySlots()
        {
            var result = InventorySerializer.DeserializeEquipment("{}", 22);
            Assert.AreEqual(22, result.Length);
            for (int i = 0; i < 22; i++)
                Assert.AreEqual(-1, result[i]);
        }

        [Test]
        public void Equipment_OutOfBoundsSlot_Ignored()
        {
            string json = "{\"999\":5}";
            var result = InventorySerializer.DeserializeEquipment(json, 22);

            for (int i = 0; i < 22; i++)
                Assert.AreEqual(-1, result[i], $"Slot {i} should be empty — out-of-bounds ignored");
        }
    }
}
