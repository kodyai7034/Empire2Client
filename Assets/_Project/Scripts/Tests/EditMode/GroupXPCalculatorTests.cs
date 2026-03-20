using NUnit.Framework;
using Empire2.Shared.Utility;

namespace Empire2.Tests.EditMode
{
    public class GroupXPCalculatorTests
    {
        [Test]
        public void SoloPlayer_GetsFullXP()
        {
            var xp = GroupXPCalculator.CalculateGroupXP(
                100,
                new[] { 10 },
                new[] { true },
                new[] { true });

            Assert.AreEqual(1, xp.Length);
            Assert.AreEqual(100, xp[0]);
        }

        [Test]
        public void TwoEqualLevel_SplitWithBonus()
        {
            // 2 members: 110% bonus, split 50/50
            // 100 * 1.10 = 110, each gets 55
            var xp = GroupXPCalculator.CalculateGroupXP(
                100,
                new[] { 10, 10 },
                new[] { true, true },
                new[] { true, true });

            Assert.AreEqual(55, xp[0]);
            Assert.AreEqual(55, xp[1]);
        }

        [Test]
        public void ThreePlayers_LevelProportionalSplit()
        {
            // 3 members (5, 5, 10): 120% bonus
            // 100 * 1.20 = 120, levelSum = 20
            // Level 5: 120 * 5/20 = 30 each
            // Level 10: 120 * 10/20 = 60
            var xp = GroupXPCalculator.CalculateGroupXP(
                100,
                new[] { 5, 5, 10 },
                new[] { true, true, true },
                new[] { true, true, true });

            Assert.AreEqual(30, xp[0]);
            Assert.AreEqual(30, xp[1]);
            Assert.AreEqual(60, xp[2]);
        }

        [Test]
        public void OutOfRange_ExcludedFromSplitAndBonus()
        {
            // 3 members but one out of range
            // Only 2 eligible: 110% bonus, split between 2
            var xp = GroupXPCalculator.CalculateGroupXP(
                100,
                new[] { 10, 10, 10 },
                new[] { true, true, false },
                new[] { true, true, true });

            Assert.AreEqual(0, xp[2], "Out-of-range member should get 0");
            Assert.Greater(xp[0], 0);
            Assert.Greater(xp[1], 0);
            Assert.AreEqual(xp[0], xp[1], "Equal-level in-range members should get equal XP");
        }

        [Test]
        public void DeadMember_GetsZero()
        {
            var xp = GroupXPCalculator.CalculateGroupXP(
                100,
                new[] { 10, 10 },
                new[] { true, true },
                new[] { true, false });

            Assert.AreEqual(100, xp[0], "Solo eligible gets full XP");
            Assert.AreEqual(0, xp[1], "Dead member gets 0");
        }

        [Test]
        public void FullGroup_Gets50PercentBonus()
        {
            // 6 members: 1 + 0.10 * 5 = 1.50 (50% max bonus)
            float bonus = GroupXPCalculator.CalculateGroupBonus(6);
            Assert.AreEqual(1.50f, bonus, 0.001f);
        }

        [Test]
        public void GroupBonusCapsAt50Percent()
        {
            // Even with more than 6 (hypothetical), cap at 50%
            float bonus = GroupXPCalculator.CalculateGroupBonus(10);
            Assert.AreEqual(1.50f, bonus, 0.001f);
        }

        [Test]
        public void SingleEligible_NoBonus()
        {
            float bonus = GroupXPCalculator.CalculateGroupBonus(1);
            Assert.AreEqual(1.0f, bonus, 0.001f);
        }

        [Test]
        public void MinimumOneXP_PerEligibleMember()
        {
            // Very low base XP with many members
            var xp = GroupXPCalculator.CalculateGroupXP(
                2,
                new[] { 1, 1, 1, 1, 1, 50 },
                new[] { true, true, true, true, true, true },
                new[] { true, true, true, true, true, true });

            for (int i = 0; i < 5; i++)
                Assert.GreaterOrEqual(xp[i], 1, $"Member {i} should get at least 1 XP");
        }

        [Test]
        public void NoEligibleMembers_AllGetZero()
        {
            var xp = GroupXPCalculator.CalculateGroupXP(
                100,
                new[] { 10, 10 },
                new[] { false, false },
                new[] { true, true });

            Assert.AreEqual(0, xp[0]);
            Assert.AreEqual(0, xp[1]);
        }
    }
}
