using System;

namespace Empire2.Shared.Utility
{
    /// <summary>
    /// Pure XP reward calculation. No Unity dependency. Fully testable.
    /// Rewards scale with victim level and incentivize fighting appropriately-leveled targets.
    /// </summary>
    public static class XPReward
    {
        /// <summary>
        /// Calculate XP awarded for a kill.
        /// Base XP from victim level, bonus/penalty for level difference.
        /// Returns minimum 10 (every kill is worth something).
        /// </summary>
        public static int CalculateKillXP(int killerLevel, int victimLevel)
        {
            int baseXP = 50 + victimLevel * 10;
            int levelBonus = (victimLevel - killerLevel) * 5;
            return Math.Max(10, baseXP + levelBonus);
        }

        /// <summary>
        /// Calculate XP lost on death. Returns a positive number to subtract.
        /// Loss is a percentage of XP within the current level (not total lifetime XP).
        /// Cannot reduce below the current level's floor (no de-leveling).
        /// </summary>
        /// <param name="currentXP">Player's total accumulated XP.</param>
        /// <param name="level">Player's current level.</param>
        /// <param name="lossPercent">Percentage of current-level XP to lose (0.0-1.0). Default 5%.</param>
        public static int CalculateDeathXPLoss(int currentXP, int level, float lossPercent = 0.05f)
        {
            if (level <= 1) return 0; // No penalty at level 1

            int levelFloor = XPCurve.TotalXPForLevel(level);
            int xpIntoLevel = currentXP - levelFloor;

            if (xpIntoLevel <= 0) return 0; // Already at level floor

            int loss = (int)(xpIntoLevel * lossPercent);
            return Math.Max(0, Math.Min(loss, xpIntoLevel)); // Never go below level floor
        }
    }
}
