using System;

namespace Empire2.Shared.Utility
{
    /// <summary>
    /// Pure group XP split calculation. No Unity dependency. Fully testable.
    /// EQ-style: group bonus + level-proportional split.
    /// </summary>
    public static class GroupXPCalculator
    {
        // Default tuning values — can be overridden via method parameters
        public const float DefaultBonusPerMember = 0.10f;
        public const float DefaultMaxBonus = 0.50f;

        /// <summary>
        /// Calculate the group bonus multiplier.
        /// Default: 10% per additional eligible member, max 50%.
        /// </summary>
        public static float CalculateGroupBonus(int eligibleCount,
            float bonusPerMember = DefaultBonusPerMember, float maxBonus = DefaultMaxBonus)
        {
            if (eligibleCount <= 1) return 1.0f;
            float bonus = bonusPerMember * (eligibleCount - 1);
            return 1.0f + Math.Min(bonus, maxBonus);
        }

        /// <summary>
        /// Calculate XP distribution for a group kill.
        /// Returns an array of XP per member (same length as memberLevels).
        /// Members who are dead or out of range get 0.
        /// </summary>
        public static int[] CalculateGroupXP(int baseXP, int[] memberLevels, bool[] inRange, bool[] alive)
        {
            int count = memberLevels.Length;
            var result = new int[count];

            // Count eligible members and sum their levels
            int eligibleCount = 0;
            int levelSum = 0;
            for (int i = 0; i < count; i++)
            {
                if (inRange[i] && alive[i])
                {
                    eligibleCount++;
                    levelSum += memberLevels[i];
                }
            }

            // No eligible members — no XP
            if (eligibleCount == 0 || levelSum == 0)
                return result;

            // Solo — full XP, no bonus
            if (eligibleCount == 1)
            {
                for (int i = 0; i < count; i++)
                {
                    if (inRange[i] && alive[i])
                    {
                        result[i] = baseXP;
                        break;
                    }
                }
                return result;
            }

            // Group: apply bonus, then split by level ratio
            float totalXP = baseXP * CalculateGroupBonus(eligibleCount);

            int distributed = 0;
            int lastEligible = -1;

            for (int i = 0; i < count; i++)
            {
                if (!inRange[i] || !alive[i])
                {
                    result[i] = 0;
                    continue;
                }

                lastEligible = i;
                float share = totalXP * memberLevels[i] / levelSum;
                result[i] = Math.Max(1, (int)Math.Round(share));
                distributed += result[i];
            }

            // Adjust rounding error on last eligible member
            if (lastEligible >= 0)
            {
                int expectedTotal = (int)Math.Round(totalXP);
                int diff = expectedTotal - distributed;
                result[lastEligible] = Math.Max(1, result[lastEligible] + diff);
            }

            return result;
        }
    }
}
