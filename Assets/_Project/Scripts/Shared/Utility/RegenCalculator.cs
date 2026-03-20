using System;

namespace Empire2.Shared.Utility
{
    /// <summary>
    /// Pure regen calculation. No Unity dependency. Fully testable.
    /// Returns the amount to regenerate for a single tick.
    /// </summary>
    public static class RegenCalculator
    {
        /// <summary>
        /// Calculate regen amount for a single tick.
        /// Returns 0 if already at max or if base rate is 0.
        /// </summary>
        /// <param name="baseRate">Regen per tick for this stance.</param>
        /// <param name="current">Current resource value.</param>
        /// <param name="max">Maximum resource value.</param>
        public static int GetRegenAmount(int baseRate, int current, int max)
        {
            if (baseRate <= 0) return 0;
            if (current >= max) return 0;
            if (max <= 0) return 0;

            // Don't overshoot max
            return Math.Min(baseRate, max - current);
        }
    }
}
