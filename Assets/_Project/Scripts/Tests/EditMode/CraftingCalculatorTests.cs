using NUnit.Framework;
using Empire2.Shared.Utility;

namespace Empire2.Tests
{
    [TestFixture]
    public class CraftingCalculatorTests
    {
        [Test]
        public void SuccessChance_AtMinSkill_Is50Percent()
        {
            float chance = CraftingCalculator.CalculateSuccessChance(100, 100);
            Assert.AreEqual(0.5f, chance, 0.01f);
        }

        [Test]
        public void SuccessChance_BelowMinSkill_IsZero()
        {
            Assert.AreEqual(0f, CraftingCalculator.CalculateSuccessChance(50, 100));
        }

        [Test]
        public void SuccessChance_WellAboveMin_CapsAt95()
        {
            float chance = CraftingCalculator.CalculateSuccessChance(200, 100);
            Assert.AreEqual(0.95f, chance, 0.01f);
        }

        [Test]
        public void SkillGain_AtMinSkill_Is40Percent()
        {
            float chance = CraftingCalculator.CalculateSkillGainChance(100, 100);
            Assert.AreEqual(0.4f, chance, 0.01f);
        }

        [Test]
        public void SkillGain_50AboveMin_IsZero()
        {
            Assert.AreEqual(0f, CraftingCalculator.CalculateSkillGainChance(150, 100));
        }

        [Test]
        public void SkillGain_AtMaxLevel_IsZero()
        {
            Assert.AreEqual(0f, CraftingCalculator.CalculateSkillGainChance(300, 100));
        }

        [Test]
        public void AttemptCraft_LowRoll_Succeeds()
        {
            Assert.IsTrue(CraftingCalculator.AttemptCraft(100, 100, 0.3f));
        }

        [Test]
        public void AttemptCraft_HighRoll_Fails()
        {
            Assert.IsFalse(CraftingCalculator.AttemptCraft(100, 100, 0.8f));
        }
    }
}
