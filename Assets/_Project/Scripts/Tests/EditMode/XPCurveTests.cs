using NUnit.Framework;
using Empire2.Shared.Utility;

namespace Empire2.Tests
{
    [TestFixture]
    public class XPCurveTests
    {
        [Test]
        public void XPRequired_Level1_Returns100()
        {
            // 100 * 1^2.1 = 100
            int xp = XPCurve.XPRequiredForLevel(1);
            Assert.AreEqual(100, xp);
        }

        [Test]
        public void XPRequired_Level2_GreaterThanLevel1()
        {
            int xp1 = XPCurve.XPRequiredForLevel(1);
            int xp2 = XPCurve.XPRequiredForLevel(2);
            Assert.Greater(xp2, xp1);
        }

        [Test]
        public void XPRequired_ScalesExponentially()
        {
            // Verify the curve accelerates — gap between levels increases
            int gap1to2 = XPCurve.XPRequiredForLevel(2) - XPCurve.XPRequiredForLevel(1);
            int gap9to10 = XPCurve.XPRequiredForLevel(10) - XPCurve.XPRequiredForLevel(9);
            Assert.Greater(gap9to10, gap1to2);
        }

        [Test]
        public void XPRequired_CustomExponent_ChangesResult()
        {
            int normal = XPCurve.XPRequiredForLevel(10, 2.1f);
            int steeper = XPCurve.XPRequiredForLevel(10, 3.0f);
            Assert.Greater(steeper, normal);
        }

        [Test]
        public void TotalXP_Level1_ReturnsZero()
        {
            // No XP needed to reach level 1
            int total = XPCurve.TotalXPForLevel(1);
            Assert.AreEqual(0, total);
        }

        [Test]
        public void TotalXP_Level2_EqualsLevel1Requirement()
        {
            int total = XPCurve.TotalXPForLevel(2);
            int required = XPCurve.XPRequiredForLevel(1);
            Assert.AreEqual(required, total);
        }

        [Test]
        public void TotalXP_Level3_SumsLevels1And2()
        {
            int total = XPCurve.TotalXPForLevel(3);
            int expected = XPCurve.XPRequiredForLevel(1) + XPCurve.XPRequiredForLevel(2);
            Assert.AreEqual(expected, total);
        }

        [Test]
        public void TotalXP_MonotonicallyIncreasing()
        {
            for (int level = 2; level <= 50; level++)
            {
                Assert.Greater(
                    XPCurve.TotalXPForLevel(level),
                    XPCurve.TotalXPForLevel(level - 1),
                    $"TotalXP should increase from level {level - 1} to {level}");
            }
        }
    }
}
