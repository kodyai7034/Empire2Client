using System;

namespace Empire2.Shared.Utility
{
    /// <summary>
    /// Pure damage calculation. No Unity dependency. Fully testable.
    /// Formulas are intentionally simple and tunable — complexity added as needed via playtesting.
    /// </summary>
    public static class DamageCalculator
    {
        [ThreadStatic] private static Random _rng;
        private static Random Rng => _rng ??= new Random();

        /// <summary>
        /// Calculate melee auto-attack damage.
        /// Base damage from Strength, modified by attacker/defender level difference.
        /// Returns minimum 1 (every hit does something).
        /// </summary>
        public static int CalculateMeleeDamage(int attackerStrength, int attackerLevel, int defenderLevel)
        {
            float baseDamage = attackerStrength / 10f;
            float levelModifier = 1f + (attackerLevel - defenderLevel) * 0.05f;
            int finalDamage = (int)Math.Floor(baseDamage * levelModifier);
            return Math.Max(1, finalDamage);
        }

        /// <summary>
        /// Calculate spell/ability damage.
        /// Scales from base damage + scaling stat (Intelligence, Wisdom, Strength, etc.).
        /// Level difference modifies final result.
        /// </summary>
        public static int CalculateSpellDamage(int baseDamage, int scalingStat, float scalingRatio, int casterLevel, int targetLevel)
        {
            float statBonus = 1f + scalingStat * scalingRatio / 100f;
            float levelModifier = 1f + (casterLevel - targetLevel) * 0.03f;
            int finalDamage = (int)Math.Floor(baseDamage * statBonus * levelModifier);
            return Math.Max(1, finalDamage);
        }

        /// <summary>
        /// Calculate resist outcome. Returns a float multiplier:
        /// 0.0 = full resist (no damage), 1.0 = no resist (full damage).
        /// Values between represent partial resist.
        /// </summary>
        /// <param name="targetResist">Target's resist value for this damage type.</param>
        /// <param name="casterLevel">Caster's level (higher level = harder to resist).</param>
        /// <param name="roll">Random roll 0.0-1.0 for deterministic testing.</param>
        public static float CalculateResist(int targetResist, int casterLevel, float roll)
        {
            if (targetResist <= 0) return 1f;

            float resistChance = targetResist / (float)(targetResist + casterLevel * 5);
            resistChance = Math.Min(resistChance, 0.75f); // Cap at 75% resist chance

            // Full resist: if roll is above 0.85 threshold AND resist chance is significant
            if (roll > 0.85f && resistChance > 0.1f)
                return 0f;

            // Partial resist: reduce damage proportional to resist chance
            if (roll < resistChance)
            {
                float reduction = resistChance * 0.75f; // Max 56.25% reduction from partial
                return 1f - reduction;
            }

            return 1f; // No resist
        }

        /// <summary>
        /// Convenience overload that generates its own random roll.
        /// </summary>
        public static float CalculateResist(int targetResist, int casterLevel)
        {
            return CalculateResist(targetResist, casterLevel, (float)Rng.NextDouble());
        }

        /// <summary>
        /// Calculate healing amount. Same formula as spell damage but without resist.
        /// </summary>
        public static int CalculateHealAmount(int baseAmount, int scalingStat, float scalingRatio, int casterLevel)
        {
            float statBonus = 1f + scalingStat * scalingRatio / 100f;
            float levelBonus = 1f + casterLevel * 0.01f;
            int finalHeal = (int)Math.Floor(baseAmount * statBonus * levelBonus);
            return Math.Max(1, finalHeal);
        }
    }
}
