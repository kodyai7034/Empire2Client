using NUnit.Framework;
using Empire2.Shared.Utility;

namespace Empire2.Tests
{
    [TestFixture]
    public class StatCalculatorTests
    {
        // ── MaxHP ──────────────────────────────────────────────────

        [Test]
        public void MaxHP_Level1_BaseStamina_ReturnsBaseHP()
        {
            // Level 1, stamina equals base → just baseHP
            int result = StatCalculator.CalculateMaxHP(
                baseHP: 30, level: 1, hpPerLevel: 14f, stamina: 75, baseStamina: 75);
            Assert.AreEqual(30, result);
        }

        [Test]
        public void MaxHP_HigherLevel_AddsPerLevelGain()
        {
            // Level 10, no stamina bonus
            int result = StatCalculator.CalculateMaxHP(
                baseHP: 30, level: 10, hpPerLevel: 14f, stamina: 75, baseStamina: 75);
            // 30 + (9 * 14) + 0 = 156
            Assert.AreEqual(156, result);
        }

        [Test]
        public void MaxHP_BonusStamina_AddsPerPointBonus()
        {
            // Level 1, 10 extra stamina → +20 HP
            int result = StatCalculator.CalculateMaxHP(
                baseHP: 30, level: 1, hpPerLevel: 14f, stamina: 85, baseStamina: 75);
            Assert.AreEqual(50, result);
        }

        [Test]
        public void MaxHP_LowerStamina_ReducesHP()
        {
            // Stamina below base reduces HP
            int result = StatCalculator.CalculateMaxHP(
                baseHP: 30, level: 1, hpPerLevel: 14f, stamina: 70, baseStamina: 75);
            Assert.AreEqual(20, result);
        }

        // ── MaxMana ────────────────────────────────────────────────

        [Test]
        public void MaxMana_Level1_BaseWisdom_ReturnsBaseMana()
        {
            int result = StatCalculator.CalculateMaxMana(
                baseMana: 50, level: 1, manaPerLevel: 10f, wisdom: 80, baseWisdom: 80);
            Assert.AreEqual(50, result);
        }

        [Test]
        public void MaxMana_HigherLevel_AddsPerLevelGain()
        {
            int result = StatCalculator.CalculateMaxMana(
                baseMana: 50, level: 5, manaPerLevel: 10f, wisdom: 80, baseWisdom: 80);
            // 50 + (4 * 10) + 0 = 90
            Assert.AreEqual(90, result);
        }

        [Test]
        public void MaxMana_BonusWisdom_Adds3PerPoint()
        {
            int result = StatCalculator.CalculateMaxMana(
                baseMana: 50, level: 1, manaPerLevel: 10f, wisdom: 90, baseWisdom: 80);
            // 50 + 0 + 30 = 80
            Assert.AreEqual(80, result);
        }

        // ── MaxEndurance ───────────────────────────────────────────

        [Test]
        public void MaxEndurance_Level1_ReturnsBase()
        {
            int result = StatCalculator.CalculateMaxEndurance(
                baseEndurance: 100, level: 1, endurancePerLevel: 5f);
            Assert.AreEqual(100, result);
        }

        [Test]
        public void MaxEndurance_Level20_AddsPerLevelGain()
        {
            int result = StatCalculator.CalculateMaxEndurance(
                baseEndurance: 100, level: 20, endurancePerLevel: 5f);
            // 100 + (19 * 5) = 195
            Assert.AreEqual(195, result);
        }
    }
}
