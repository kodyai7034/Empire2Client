using NUnit.Framework;
using Empire2.Shared.Utility;

namespace Empire2.Tests
{
    [TestFixture]
    public class ResistCalculatorTests
    {
        [Test]
        public void ZeroResist_FullDamage()
        {
            float mult = DamageCalculator.CalculateResist(0, 10, 0.5f);
            Assert.AreEqual(1f, mult);
        }

        [Test]
        public void HighResist_ReducedDamage()
        {
            // Roll below resist chance → partial resist
            float mult = DamageCalculator.CalculateResist(100, 10, 0.3f);
            Assert.Less(mult, 1f);
            Assert.Greater(mult, 0f);
        }

        [Test]
        public void FullResist_ZeroDamage()
        {
            // High resist + roll above 0.85 threshold
            float mult = DamageCalculator.CalculateResist(100, 10, 0.9f);
            Assert.AreEqual(0f, mult);
        }

        [Test]
        public void LowResist_HighRoll_NoFullResist()
        {
            // Very low resist: resistChance < 0.1, so no full resist even with high roll
            float mult = DamageCalculator.CalculateResist(1, 50, 0.95f);
            Assert.AreEqual(1f, mult);
        }

        [Test]
        public void PartialResist_NeverExceedsCap()
        {
            // Even very high resist, partial reduction caps at 75% * 75% = 56.25%
            float mult = DamageCalculator.CalculateResist(1000, 1, 0.1f);
            Assert.GreaterOrEqual(mult, 0.4f); // At least ~43.75% damage gets through
        }

        [Test]
        public void HigherCasterLevel_LessResist()
        {
            // Same resist value, higher caster level = lower resist chance
            float lowLevel = DamageCalculator.CalculateResist(50, 5, 0.3f);
            float highLevel = DamageCalculator.CalculateResist(50, 50, 0.3f);
            Assert.GreaterOrEqual(highLevel, lowLevel);
        }

        [Test]
        public void NegativeResist_FullDamage()
        {
            float mult = DamageCalculator.CalculateResist(-10, 10, 0.5f);
            Assert.AreEqual(1f, mult);
        }
    }
}
