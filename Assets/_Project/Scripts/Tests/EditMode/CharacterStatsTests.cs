using NUnit.Framework;
using Empire2.Shared.Data;

namespace Empire2.Tests
{
    [TestFixture]
    public class CharacterStatsTests
    {
        // ── GetStat / SetStat roundtrip ───────────────────────────

        [Test]
        public void GetStat_ReturnsSetValue_AllStats()
        {
            var stats = new CharacterStats();

            stats.SetStat(StatType.Strength, 100);
            stats.SetStat(StatType.Stamina, 90);
            stats.SetStat(StatType.Agility, 80);
            stats.SetStat(StatType.Dexterity, 70);
            stats.SetStat(StatType.Intelligence, 60);
            stats.SetStat(StatType.Wisdom, 50);
            stats.SetStat(StatType.Charisma, 40);

            Assert.AreEqual(100, stats.GetStat(StatType.Strength));
            Assert.AreEqual(90, stats.GetStat(StatType.Stamina));
            Assert.AreEqual(80, stats.GetStat(StatType.Agility));
            Assert.AreEqual(70, stats.GetStat(StatType.Dexterity));
            Assert.AreEqual(60, stats.GetStat(StatType.Intelligence));
            Assert.AreEqual(50, stats.GetStat(StatType.Wisdom));
            Assert.AreEqual(40, stats.GetStat(StatType.Charisma));
        }

        // ── Total ─────────────────────────────────────────────────

        [Test]
        public void Total_SumsAllStats()
        {
            var stats = new CharacterStats
            {
                strength = 10, stamina = 20, agility = 30,
                dexterity = 40, intelligence = 50, wisdom = 60, charisma = 70
            };
            Assert.AreEqual(280, stats.Total);
        }

        [Test]
        public void Total_DefaultStats_IsZero()
        {
            var stats = new CharacterStats();
            Assert.AreEqual(0, stats.Total);
        }

        // ── Operator + ───────────────────────────────────────────

        [Test]
        public void Addition_CombinesAllFields()
        {
            var baseStats = new CharacterStats
            {
                strength = 75, stamina = 75, agility = 75,
                dexterity = 75, intelligence = 75, wisdom = 75, charisma = 75
            };
            var bonus = new CharacterStats
            {
                strength = 10, stamina = 5, agility = 0,
                dexterity = 3, intelligence = 7, wisdom = 5, charisma = 0
            };

            var result = baseStats + bonus;

            Assert.AreEqual(85, result.strength);
            Assert.AreEqual(80, result.stamina);
            Assert.AreEqual(75, result.agility);
            Assert.AreEqual(78, result.dexterity);
            Assert.AreEqual(82, result.intelligence);
            Assert.AreEqual(80, result.wisdom);
            Assert.AreEqual(75, result.charisma);
        }

        [Test]
        public void Addition_TotalEquals_SumOfTotals()
        {
            var a = new CharacterStats
            {
                strength = 10, stamina = 20, agility = 30,
                dexterity = 40, intelligence = 50, wisdom = 60, charisma = 70
            };
            var b = new CharacterStats
            {
                strength = 5, stamina = 5, agility = 5,
                dexterity = 5, intelligence = 5, wisdom = 5, charisma = 5
            };

            var result = a + b;
            Assert.AreEqual(a.Total + b.Total, result.Total);
        }

        // ── Edge cases ────────────────────────────────────────────

        [Test]
        public void GetStat_InvalidEnum_ReturnsZero()
        {
            var stats = new CharacterStats { strength = 99 };
            Assert.AreEqual(0, stats.GetStat((StatType)999));
        }
    }
}
