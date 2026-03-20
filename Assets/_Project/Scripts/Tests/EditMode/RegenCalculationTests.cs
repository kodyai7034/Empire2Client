using NUnit.Framework;
using Empire2.Shared.Utility;

namespace Empire2.Tests
{
    [TestFixture]
    public class RegenCalculationTests
    {
        [Test]
        public void BaseRate_ReturnsCorrectAmount()
        {
            int regen = RegenCalculator.GetRegenAmount(5, 50, 200);
            Assert.AreEqual(5, regen);
        }

        [Test]
        public void AtMax_ReturnsZero()
        {
            int regen = RegenCalculator.GetRegenAmount(5, 200, 200);
            Assert.AreEqual(0, regen);
        }

        [Test]
        public void NearMax_ClampsToRemaining()
        {
            // 198/200, rate 5 → should only regen 2
            int regen = RegenCalculator.GetRegenAmount(5, 198, 200);
            Assert.AreEqual(2, regen);
        }

        [Test]
        public void ZeroRate_ReturnsZero()
        {
            int regen = RegenCalculator.GetRegenAmount(0, 50, 200);
            Assert.AreEqual(0, regen);
        }

        [Test]
        public void ZeroMax_ReturnsZero()
        {
            int regen = RegenCalculator.GetRegenAmount(5, 0, 0);
            Assert.AreEqual(0, regen);
        }

        [Test]
        public void NegativeRate_ReturnsZero()
        {
            int regen = RegenCalculator.GetRegenAmount(-3, 50, 200);
            Assert.AreEqual(0, regen);
        }

        [Test]
        public void SittingRate_HigherThanStanding()
        {
            int standing = RegenCalculator.GetRegenAmount(3, 50, 200);
            int sitting = RegenCalculator.GetRegenAmount(10, 50, 200);
            Assert.Greater(sitting, standing);
        }

        [Test]
        public void CombatRate_LowerThanStanding()
        {
            int standing = RegenCalculator.GetRegenAmount(3, 50, 200);
            int combat = RegenCalculator.GetRegenAmount(1, 50, 200);
            Assert.Less(combat, standing);
        }
    }
}
