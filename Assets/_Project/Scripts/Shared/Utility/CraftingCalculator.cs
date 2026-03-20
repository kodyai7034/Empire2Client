using System;

namespace Empire2.Shared.Utility
{
    /// <summary>
    /// Pure crafting math. No Unity dependency. Fully testable.
    /// </summary>
    public static class CraftingCalculator
    {
        public const int MaxSkillLevel = 300;

        /// <summary>
        /// Calculate success chance for a craft attempt.
        /// Base 50% at minimum skill, scaling to 95% at skill = minSkill + 50.
        /// </summary>
        public static float CalculateSuccessChance(int playerSkill, int recipeMinSkill)
        {
            if (playerSkill < recipeMinSkill) return 0f;
            int skillAboveMin = playerSkill - recipeMinSkill;
            float chance = 0.5f + skillAboveMin * 0.009f; // +0.9% per skill point above min
            return Math.Min(0.95f, Math.Max(0.05f, chance)); // 5% floor, 95% cap
        }

        /// <summary>
        /// Calculate chance to gain a skill point from a successful craft.
        /// Higher chance when skill is close to recipe difficulty, lower as skill grows.
        /// </summary>
        public static float CalculateSkillGainChance(int playerSkill, int recipeMinSkill)
        {
            if (playerSkill >= MaxSkillLevel) return 0f;
            int skillAboveMin = playerSkill - recipeMinSkill;
            if (skillAboveMin > 50) return 0f; // Too easy — no skill gain
            float chance = 0.4f - skillAboveMin * 0.008f; // 40% at min, 0% at +50
            return Math.Max(0f, chance);
        }

        /// <summary>
        /// Determine if a craft attempt succeeds given a random roll.
        /// </summary>
        public static bool AttemptCraft(int playerSkill, int recipeMinSkill, float roll)
        {
            return roll < CalculateSuccessChance(playerSkill, recipeMinSkill);
        }

        /// <summary>
        /// Determine if a skill gain occurs given a random roll.
        /// </summary>
        public static bool AttemptSkillGain(int playerSkill, int recipeMinSkill, float roll)
        {
            return roll < CalculateSkillGainChance(playerSkill, recipeMinSkill);
        }
    }
}
