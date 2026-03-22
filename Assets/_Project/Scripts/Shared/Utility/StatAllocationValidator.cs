using Empire2.Shared.Data;

namespace Empire2.Shared.Utility
{
    /// <summary>
    /// Pure validation logic for character creation stat allocation.
    /// No Unity dependency — fully testable.
    /// </summary>
    public static class StatAllocationValidator
    {
        public const int MaxBonusPoints = 30;
        public const int MaxPointsPerStat = 20;
        public static readonly int StatCount = System.Enum.GetValues(typeof(StatType)).Length;

        /// <summary>
        /// Validates that allocated stats equal base stats + exactly MaxBonusPoints bonus,
        /// with no individual stat exceeding MaxPointsPerStat above its base.
        /// </summary>
        public static bool Validate(CharacterStats baseStats, CharacterStats allocated, out string error)
        {
            error = null;
            int totalBonus = 0;

            for (int i = 0; i < StatCount; i++)
            {
                var statType = (StatType)i;
                int allocatedVal = allocated.GetStat(statType);
                int baseVal = baseStats.GetStat(statType);
                int bonus = allocatedVal - baseVal;

                if (bonus < 0)
                {
                    error = $"Stat {statType} cannot be lower than base value.";
                    return false;
                }
                if (bonus > MaxPointsPerStat)
                {
                    error = $"Stat {statType} exceeds maximum bonus of {MaxPointsPerStat}.";
                    return false;
                }
                totalBonus += bonus;
            }

            if (totalBonus != MaxBonusPoints)
            {
                error = $"Must allocate exactly {MaxBonusPoints} bonus points (got {totalBonus}).";
                return false;
            }

            return true;
        }
    }
}
