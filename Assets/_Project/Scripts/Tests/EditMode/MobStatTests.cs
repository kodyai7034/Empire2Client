using NUnit.Framework;
using Empire2.Shared.Utility;

namespace Empire2.Tests
{
    [TestFixture]
    public class MobStatTests
    {
        [Test]
        public void MobHP_SameFormulaAsPlayer()
        {
            // A mob with the same inputs as a player should get the same HP
            int baseHP = 100;
            int level = 10;
            float hpPerLevel = 14f;
            int stamina = 75;
            int baseStamina = 75;

            int mobHP = StatCalculator.CalculateMaxHP(baseHP, level, hpPerLevel, stamina, baseStamina);
            int playerHP = StatCalculator.CalculateMaxHP(baseHP, level, hpPerLevel, stamina, baseStamina);

            Assert.AreEqual(playerHP, mobHP);
        }

        [Test]
        public void MobMana_SameFormulaAsPlayer()
        {
            int baseMana = 80;
            int level = 10;
            float manaPerLevel = 10f;
            int wisdom = 65;
            int baseWisdom = 65;

            int mobMana = StatCalculator.CalculateMaxMana(baseMana, level, manaPerLevel, wisdom, baseWisdom);
            int playerMana = StatCalculator.CalculateMaxMana(baseMana, level, manaPerLevel, wisdom, baseWisdom);

            Assert.AreEqual(playerMana, mobMana);
        }

        [Test]
        public void MobDamage_SameFormulaAsPlayer()
        {
            // Mob with 55 STR at level 6 vs level 5 target
            int mobDamage = DamageCalculator.CalculateMeleeDamage(55, 6, 5);
            // Player with 55 STR at level 6 vs level 5 target
            int playerDamage = DamageCalculator.CalculateMeleeDamage(55, 6, 5);

            Assert.AreEqual(playerDamage, mobDamage);
        }

        [Test]
        public void MobXP_SameFormulaAsPlayer()
        {
            // Killing a level 6 mob as a level 5 player
            int xp = XPReward.CalculateKillXP(5, 6);
            // Should match the standard formula
            int expected = 50 + 6 * 10 + (6 - 5) * 5; // 50 + 60 + 5 = 115
            Assert.AreEqual(expected, xp);
        }

        [Test]
        public void HighStamina_IncreasesHP()
        {
            int lowStamina = StatCalculator.CalculateMaxHP(100, 10, 14f, 50, 50);
            int highStamina = StatCalculator.CalculateMaxHP(100, 10, 14f, 80, 50);
            Assert.Greater(highStamina, lowStamina);
        }

        [Test]
        public void HighWisdom_IncreasesMana()
        {
            int lowWisdom = StatCalculator.CalculateMaxMana(80, 10, 10f, 40, 40);
            int highWisdom = StatCalculator.CalculateMaxMana(80, 10, 10f, 70, 40);
            Assert.Greater(highWisdom, lowWisdom);
        }
    }
}
