using NUnit.Framework;
using Empire2.Shared.Data;
using Empire2.Shared.Utility;

namespace Empire2.Tests
{
    [TestFixture]
    public class ReputationCalculatorTests
    {
        [Test]
        public void GetLevel_Zero_IsIndifferent()
        {
            Assert.AreEqual(ReputationLevel.Indifferent, ReputationCalculator.GetLevel(0));
        }

        [Test]
        public void GetLevel_Negative800_IsKOS()
        {
            Assert.AreEqual(ReputationLevel.KillOnSight, ReputationCalculator.GetLevel(-800));
        }

        [Test]
        public void GetLevel_Positive750_IsAlly()
        {
            Assert.AreEqual(ReputationLevel.Ally, ReputationCalculator.GetLevel(750));
        }

        [Test]
        public void GetLevel_Boundary_Amiable()
        {
            Assert.AreEqual(ReputationLevel.Indifferent, ReputationCalculator.GetLevel(99));
            Assert.AreEqual(ReputationLevel.Amiable, ReputationCalculator.GetLevel(100));
        }

        [Test]
        public void ClampStanding_AboveMax_ClampedTo1000()
        {
            Assert.AreEqual(1000, ReputationCalculator.ClampStanding(1500));
        }

        [Test]
        public void ClampStanding_BelowMin_ClampedToNeg1000()
        {
            Assert.AreEqual(-1000, ReputationCalculator.ClampStanding(-1500));
        }

        [Test]
        public void MeetsRequirement_Amiable_WithIndifferent_Fails()
        {
            Assert.IsFalse(ReputationCalculator.MeetsRequirement(50, ReputationLevel.Amiable));
        }

        [Test]
        public void MeetsRequirement_Amiable_WithAmiable_Passes()
        {
            Assert.IsTrue(ReputationCalculator.MeetsRequirement(100, ReputationLevel.Amiable));
        }
    }
}
