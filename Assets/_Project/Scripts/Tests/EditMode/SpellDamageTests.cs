using NUnit.Framework;
using Empire2.Shared.Utility;

namespace Empire2.Tests
{
    [TestFixture]
    public class SpellDamageTests
    {
        [Test]
        public void BaseDamage_NoScaling_EqualLevel()
        {
            // baseDamage=50, stat=0, ratio=1, equal level
            int damage = DamageCalculator.CalculateSpellDamage(50, 0, 1f, 10, 10);
            Assert.AreEqual(50, damage);
        }

        [Test]
        public void HighIntelligence_IncreasedDamage()
        {
            int low = DamageCalculator.CalculateSpellDamage(50, 50, 1f, 10, 10);
            int high = DamageCalculator.CalculateSpellDamage(50, 100, 1f, 10, 10);
            Assert.Greater(high, low);
        }

        [Test]
        public void LevelAdvantage_MoreDamage()
        {
            int equal = DamageCalculator.CalculateSpellDamage(50, 80, 1f, 10, 10);
            int higher = DamageCalculator.CalculateSpellDamage(50, 80, 1f, 15, 10);
            Assert.Greater(higher, equal);
        }

        [Test]
        public void LevelDisadvantage_LessDamage()
        {
            int equal = DamageCalculator.CalculateSpellDamage(50, 80, 1f, 10, 10);
            int lower = DamageCalculator.CalculateSpellDamage(50, 80, 1f, 5, 10);
            Assert.Less(lower, equal);
        }

        [Test]
        public void MinimumDamage_IsOne()
        {
            int damage = DamageCalculator.CalculateSpellDamage(1, 0, 0f, 1, 50);
            Assert.AreEqual(1, damage);
        }

        [Test]
        public void ScalingRatio_AffectsDamage()
        {
            int lowRatio = DamageCalculator.CalculateSpellDamage(50, 100, 0.5f, 10, 10);
            int highRatio = DamageCalculator.CalculateSpellDamage(50, 100, 2f, 10, 10);
            Assert.Greater(highRatio, lowRatio);
        }

        [Test]
        public void HealAmount_ScalesWithStat()
        {
            int lowWis = DamageCalculator.CalculateHealAmount(40, 50, 1f, 10);
            int highWis = DamageCalculator.CalculateHealAmount(40, 100, 1f, 10);
            Assert.Greater(highWis, lowWis);
        }

        [Test]
        public void HealAmount_MinimumOne()
        {
            int heal = DamageCalculator.CalculateHealAmount(1, 0, 0f, 1);
            Assert.AreEqual(1, heal);
        }

        [Test]
        public void HealAmount_ScalesWithLevel()
        {
            int lowLevel = DamageCalculator.CalculateHealAmount(40, 80, 1f, 1);
            int highLevel = DamageCalculator.CalculateHealAmount(40, 80, 1f, 50);
            Assert.Greater(highLevel, lowLevel);
        }
    }
}
