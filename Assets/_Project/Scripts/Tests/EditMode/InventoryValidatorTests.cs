using NUnit.Framework;
using Empire2.Shared.Data;
using Empire2.Shared.Utility;

namespace Empire2.Tests.EditMode
{
    public class InventoryValidatorTests
    {
        [Test]
        public void LevelRestriction_BlocksUnderleveled()
        {
            var result = InventoryValidator.CanEquip(
                playerLevel: 5, playerRace: RaceType.Human, playerClass: ClassType.Warrior,
                requiredLevel: 10, allowedRaces: null, allowedClasses: null,
                equipSlot: EquipSlot.Primary);

            Assert.IsNotNull(result);
            StringAssert.Contains("level", result.ToLower());
        }

        [Test]
        public void LevelRestriction_AllowsMetLevel()
        {
            var result = InventoryValidator.CanEquip(
                playerLevel: 10, playerRace: RaceType.Human, playerClass: ClassType.Warrior,
                requiredLevel: 10, allowedRaces: null, allowedClasses: null,
                equipSlot: EquipSlot.Primary);

            Assert.IsNull(result);
        }

        [Test]
        public void RaceRestriction_BlocksWrongRace()
        {
            var result = InventoryValidator.CanEquip(
                playerLevel: 50, playerRace: RaceType.Human, playerClass: ClassType.Warrior,
                requiredLevel: 0, allowedRaces: new[] { RaceType.HighElf, RaceType.DarkElf }, allowedClasses: null,
                equipSlot: EquipSlot.Chest);

            Assert.IsNotNull(result);
            StringAssert.Contains("race", result.ToLower());
        }

        [Test]
        public void ClassRestriction_BlocksWrongClass()
        {
            var result = InventoryValidator.CanEquip(
                playerLevel: 50, playerRace: RaceType.Human, playerClass: ClassType.Wizard,
                requiredLevel: 0, allowedRaces: null, allowedClasses: new[] { ClassType.Warrior, ClassType.Paladin },
                equipSlot: EquipSlot.Chest);

            Assert.IsNotNull(result);
            StringAssert.Contains("class", result.ToLower());
        }

        [Test]
        public void EmptyRestrictions_AllowAll()
        {
            var result = InventoryValidator.CanEquip(
                playerLevel: 1, playerRace: RaceType.Troll, playerClass: ClassType.Shaman,
                requiredLevel: 0, allowedRaces: null, allowedClasses: null,
                equipSlot: EquipSlot.Primary);

            Assert.IsNull(result);

            // Also test empty arrays (not null)
            result = InventoryValidator.CanEquip(
                playerLevel: 1, playerRace: RaceType.Troll, playerClass: ClassType.Shaman,
                requiredLevel: 0, allowedRaces: new RaceType[0], allowedClasses: new ClassType[0],
                equipSlot: EquipSlot.Primary);

            Assert.IsNull(result);
        }

        [Test]
        public void NonEquippableSlot_Rejected()
        {
            var result = InventoryValidator.CanEquip(
                playerLevel: 50, playerRace: RaceType.Human, playerClass: ClassType.Warrior,
                requiredLevel: 0, allowedRaces: null, allowedClasses: null,
                equipSlot: EquipSlot.None);

            Assert.IsNotNull(result);
        }

        [Test]
        public void PairedSlot_PicksEmptySlotFirst()
        {
            var equipment = new int[22];
            for (int i = 0; i < 22; i++) equipment[i] = -1;

            // Both empty — pick Ring1
            var slot = InventoryValidator.FindBestSlot(EquipSlot.Ring1, equipment);
            Assert.AreEqual(EquipSlot.Ring1, slot);

            // Ring1 occupied — pick Ring2
            equipment[(int)EquipSlot.Ring1] = 5;
            slot = InventoryValidator.FindBestSlot(EquipSlot.Ring1, equipment);
            Assert.AreEqual(EquipSlot.Ring2, slot);

            // Both occupied — default to Ring1 (swap)
            equipment[(int)EquipSlot.Ring2] = 6;
            slot = InventoryValidator.FindBestSlot(EquipSlot.Ring1, equipment);
            Assert.AreEqual(EquipSlot.Ring1, slot);
        }

        [Test]
        public void NonPairedSlot_ReturnsSelf()
        {
            var equipment = new int[22];
            for (int i = 0; i < 22; i++) equipment[i] = -1;

            var slot = InventoryValidator.FindBestSlot(EquipSlot.Chest, equipment);
            Assert.AreEqual(EquipSlot.Chest, slot);
        }
    }
}
