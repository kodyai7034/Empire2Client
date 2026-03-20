using NUnit.Framework;
using Empire2.Shared.Data;

namespace Empire2.Tests.EditMode
{
    public class InventorySlotTests
    {
        [Test]
        public void EmptySlot_IsEmpty()
        {
            var slot = InventorySlot.Empty;
            Assert.IsTrue(slot.IsEmpty);
            Assert.AreEqual(-1, slot.ItemId);
            Assert.AreEqual(0, slot.StackCount);
        }

        [Test]
        public void DefaultSlot_IsEmpty()
        {
            var slot = new InventorySlot();
            Assert.IsTrue(slot.IsEmpty);
        }

        [Test]
        public void PopulatedSlot_IsNotEmpty()
        {
            var slot = new InventorySlot { ItemId = 5, StackCount = 3 };
            Assert.IsFalse(slot.IsEmpty);
            Assert.AreEqual(5, slot.ItemId);
            Assert.AreEqual(3, slot.StackCount);
        }

        [Test]
        public void ZeroStackCount_IsEmpty()
        {
            var slot = new InventorySlot { ItemId = 5, StackCount = 0 };
            Assert.IsTrue(slot.IsEmpty);
        }

        [Test]
        public void NegativeItemId_IsEmpty()
        {
            var slot = new InventorySlot { ItemId = -1, StackCount = 5 };
            Assert.IsTrue(slot.IsEmpty);
        }
    }
}
