using NUnit.Framework;
using Empire2.Shared.Data;
using Empire2.Shared.Events;
using Empire2.Shared.Utility;

namespace Empire2.Tests.EditMode
{
    public class CorpseSystemTests
    {
        [SetUp]
        public void SetUp() => EventBus.Clear();

        [TearDown]
        public void TearDown() => EventBus.Clear();

        // ── Bind Point Tests ─────────────────────────────────────

        [Test]
        public void BindPoint_DefaultsToZero()
        {
            var pos = new CharacterPosition();
            Assert.AreEqual(0f, pos.BindX);
            Assert.AreEqual(0f, pos.BindY);
            Assert.AreEqual(0f, pos.BindZ);
            Assert.AreEqual(0, pos.BindZoneId);
        }

        [Test]
        public void BindPoint_IsZero_MeansUseRaceSpawn()
        {
            var pos = new CharacterPosition { BindX = 0, BindY = 0, BindZ = 0 };
            float sqr = pos.BindX * pos.BindX + pos.BindY * pos.BindY + pos.BindZ * pos.BindZ;
            Assert.Less(sqr, 0.01f, "Zero bind point should signal 'use race spawn'");
        }

        [Test]
        public void BindPoint_NonZero_IsCustomBind()
        {
            var pos = new CharacterPosition { BindX = 100, BindY = 10, BindZ = -50 };
            float sqr = pos.BindX * pos.BindX + pos.BindY * pos.BindY + pos.BindZ * pos.BindZ;
            Assert.Greater(sqr, 0.01f, "Non-zero bind point should be treated as custom");
        }

        [Test]
        public void CharacterData_Snapshot_PreservesBindPoint()
        {
            var data = new CharacterData
            {
                Position = new CharacterPosition
                {
                    PosX = 1, PosY = 2, PosZ = 3,
                    BindX = 100, BindY = 50, BindZ = -200,
                    BindZoneId = 5
                }
            };

            var snapshot = data.Snapshot();
            Assert.AreEqual(100f, snapshot.Position.BindX);
            Assert.AreEqual(50f, snapshot.Position.BindY);
            Assert.AreEqual(-200f, snapshot.Position.BindZ);
            Assert.AreEqual(5, snapshot.Position.BindZoneId);
        }

        [Test]
        public void BindPoint_Overwrite_ReplacesOldValues()
        {
            var pos = new CharacterPosition
            {
                BindX = 100, BindY = 50, BindZ = -200, BindZoneId = 3
            };

            // Overwrite with new bind point
            pos.BindX = 500;
            pos.BindY = 20;
            pos.BindZ = 300;
            pos.BindZoneId = 7;

            Assert.AreEqual(500f, pos.BindX);
            Assert.AreEqual(20f, pos.BindY);
            Assert.AreEqual(300f, pos.BindZ);
            Assert.AreEqual(7, pos.BindZoneId);
        }

        // ── Inventory Serialization Tests ────────────────────────

        [Test]
        public void InventorySerializer_EmptyInventory_RoundTrips()
        {
            var empty = new InventorySlot[40];
            for (int i = 0; i < 40; i++)
                empty[i] = InventorySlot.Empty;

            string json = InventorySerializer.SerializeInventory(empty);
            var restored = InventorySerializer.DeserializeInventory(json, 40);

            Assert.AreEqual(40, restored.Length);
            for (int i = 0; i < 40; i++)
                Assert.IsTrue(restored[i].IsEmpty);
        }

        [Test]
        public void InventorySerializer_WithItems_RoundTrips()
        {
            var slots = new InventorySlot[40];
            for (int i = 0; i < 40; i++)
                slots[i] = InventorySlot.Empty;

            slots[0] = new InventorySlot { ItemId = 5, StackCount = 3 };
            slots[10] = new InventorySlot { ItemId = 12, StackCount = 1 };

            string json = InventorySerializer.SerializeInventory(slots);
            var restored = InventorySerializer.DeserializeInventory(json, 40);

            Assert.AreEqual(5, restored[0].ItemId);
            Assert.AreEqual(3, restored[0].StackCount);
            Assert.AreEqual(12, restored[10].ItemId);
            Assert.AreEqual(1, restored[10].StackCount);
            Assert.IsTrue(restored[1].IsEmpty);
        }

        // ── CorpseRecord Tests ───────────────────────────────────

        [Test]
        public void CorpseRecord_FieldsStoredCorrectly()
        {
            var record = new CorpseRecord
            {
                Id = 42,
                CharacterId = 7,
                AccountUuid = "test-uuid",
                CharacterName = "Kayb",
                InventoryJson = "[{\"id\":5,\"count\":3}]",
                EquipmentJson = "{}",
                PosX = 100.5f,
                PosY = 25.0f,
                PosZ = -50.3f,
                ZoneId = 2,
                IsRecovered = false
            };

            Assert.AreEqual(42, record.Id);
            Assert.AreEqual("Kayb", record.CharacterName);
            Assert.AreEqual(100.5f, record.PosX);
            Assert.IsFalse(record.IsRecovered);
        }

        // ── Event Tests ──────────────────────────────────────────

        [Test]
        public void PlayerCorpseCreatedEvent_FieldsPreserved()
        {
            var evt = new PlayerCorpseCreatedEvent(10, 20, 1.5f, 2.5f, 3.5f);
            Assert.AreEqual(10u, evt.PlayerNetId);
            Assert.AreEqual(20u, evt.CorpseNetId);
            Assert.AreEqual(1.5f, evt.DeathPosX);
            Assert.AreEqual(2.5f, evt.DeathPosY);
            Assert.AreEqual(3.5f, evt.DeathPosZ);
        }

        [Test]
        public void CorpseRecoveredEvent_FieldsPreserved()
        {
            var evt = new CorpseRecoveredEvent(5, 15);
            Assert.AreEqual(5u, evt.PlayerNetId);
            Assert.AreEqual(15u, evt.CorpseNetId);
        }

        [Test]
        public void BindPointChangedEvent_FieldsPreserved()
        {
            var evt = new BindPointChangedEvent(3, 2, 100f, 50f, -200f);
            Assert.AreEqual(3u, evt.PlayerNetId);
            Assert.AreEqual(2, evt.ZoneId);
            Assert.AreEqual(100f, evt.PosX);
        }
    }
}
