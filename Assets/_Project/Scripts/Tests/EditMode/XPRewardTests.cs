using NUnit.Framework;
using Empire2.Shared.Utility;

namespace Empire2.Tests
{
    [TestFixture]
    public class XPRewardTests
    {
        [Test]
        public void EqualLevel_BaseXP()
        {
            // 50 + 10*10 + (10-10)*5 = 150
            int xp = XPReward.CalculateKillXP(10, 10);
            Assert.AreEqual(150, xp);
        }

        [Test]
        public void HigherVictim_BonusXP()
        {
            int equal = XPReward.CalculateKillXP(10, 10);
            int higher = XPReward.CalculateKillXP(10, 15);
            Assert.Greater(higher, equal);
        }

        [Test]
        public void LowerVictim_LessXP()
        {
            int equal = XPReward.CalculateKillXP(10, 10);
            int lower = XPReward.CalculateKillXP(10, 5);
            Assert.Less(lower, equal);
        }

        [Test]
        public void MinimumXP_IsTen()
        {
            // Level 50 kills level 1: 50 + 1*10 + (1-50)*5 = 50+10-245 = -185 → clamped to 10
            int xp = XPReward.CalculateKillXP(50, 1);
            Assert.AreEqual(10, xp);
        }

        [Test]
        public void Level1KillsLevel50_HighReward()
        {
            // 50 + 50*10 + (50-1)*5 = 50+500+245 = 795
            int xp = XPReward.CalculateKillXP(1, 50);
            Assert.AreEqual(795, xp);
        }

        [Test]
        public void Level1KillsLevel1_BaseReward()
        {
            // 50 + 1*10 + 0 = 60
            int xp = XPReward.CalculateKillXP(1, 1);
            Assert.AreEqual(60, xp);
        }

        [Test]
        public void VictimLevel_ScalesReward()
        {
            int low = XPReward.CalculateKillXP(10, 5);
            int high = XPReward.CalculateKillXP(10, 20);
            Assert.Greater(high, low);
        }

        // ── Death XP Loss ──────────────────────────────────────

        [Test]
        public void DeathLoss_Level1_NoPenalty()
        {
            int loss = XPReward.CalculateDeathXPLoss(50, 1);
            Assert.AreEqual(0, loss);
        }

        [Test]
        public void DeathLoss_AtLevelFloor_NoPenalty()
        {
            int floor = XPCurve.TotalXPForLevel(5);
            int loss = XPReward.CalculateDeathXPLoss(floor, 5);
            Assert.AreEqual(0, loss);
        }

        [Test]
        public void DeathLoss_MidLevel_FivePercent()
        {
            int floor = XPCurve.TotalXPForLevel(10);
            int xpIntoLevel = 1000;
            int loss = XPReward.CalculateDeathXPLoss(floor + xpIntoLevel, 10, 0.05f);
            Assert.AreEqual(50, loss); // 5% of 1000
        }

        [Test]
        public void DeathLoss_NeverBelowFloor()
        {
            int floor = XPCurve.TotalXPForLevel(10);
            int xpIntoLevel = 100;
            // Even at 100% loss, can't go below floor
            int loss = XPReward.CalculateDeathXPLoss(floor + xpIntoLevel, 10, 1.0f);
            Assert.AreEqual(100, loss); // All XP into level, but not more
        }

        [Test]
        public void DeathLoss_CustomPercent()
        {
            int floor = XPCurve.TotalXPForLevel(5);
            int xpIntoLevel = 2000;
            int loss = XPReward.CalculateDeathXPLoss(floor + xpIntoLevel, 5, 0.10f);
            Assert.AreEqual(200, loss); // 10% of 2000
        }
    }
}
