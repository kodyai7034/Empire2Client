using NUnit.Framework;
using Empire2.Shared.Utility;

namespace Empire2.Tests
{
    [TestFixture]
    public class DamageCalculatorTests
    {
        [Test]
        public void EqualLevel_BaseDamageFromStrength()
        {
            // 100 strength / 10 = 10 base, level mod = 1.0
            int damage = DamageCalculator.CalculateMeleeDamage(100, 10, 10);
            Assert.AreEqual(10, damage);
        }

        [Test]
        public void HigherAttacker_MoreDamage()
        {
            int equal = DamageCalculator.CalculateMeleeDamage(100, 10, 10);
            int higher = DamageCalculator.CalculateMeleeDamage(100, 15, 10);
            Assert.Greater(higher, equal);
        }

        [Test]
        public void LowerAttacker_LessDamage()
        {
            int equal = DamageCalculator.CalculateMeleeDamage(100, 10, 10);
            int lower = DamageCalculator.CalculateMeleeDamage(100, 5, 10);
            Assert.Less(lower, equal);
        }

        [Test]
        public void MinimumDamage_IsOne()
        {
            // Very low strength, much lower level
            int damage = DamageCalculator.CalculateMeleeDamage(1, 1, 50);
            Assert.AreEqual(1, damage);
        }

        [Test]
        public void ZeroStrength_MinimumOne()
        {
            int damage = DamageCalculator.CalculateMeleeDamage(0, 10, 10);
            Assert.AreEqual(1, damage);
        }

        [Test]
        public void LargeLevelGap_StillPositive()
        {
            // Level 1 attacking level 50: modifier = 1 + (1-50)*0.05 = 1 - 2.45 = -1.45
            // 100/10 * -1.45 = -14.5 → clamped to 1
            int damage = DamageCalculator.CalculateMeleeDamage(100, 1, 50);
            Assert.AreEqual(1, damage);
        }

        [Test]
        public void HighStrength_ScalesLinearly()
        {
            int low = DamageCalculator.CalculateMeleeDamage(50, 10, 10);   // 5
            int high = DamageCalculator.CalculateMeleeDamage(100, 10, 10); // 10
            Assert.AreEqual(low * 2, high);
        }

        [Test]
        public void FiveLevelAdvantage_25PercentMore()
        {
            // 100 str, +5 levels: 10 * 1.25 = 12
            int damage = DamageCalculator.CalculateMeleeDamage(100, 15, 10);
            Assert.AreEqual(12, damage);
        }
    }
}
