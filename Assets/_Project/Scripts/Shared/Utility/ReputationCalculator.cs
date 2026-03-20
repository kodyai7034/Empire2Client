using Empire2.Shared.Data;

namespace Empire2.Shared.Utility
{
    /// <summary>
    /// Pure reputation math. No Unity dependency. Fully testable.
    /// </summary>
    public static class ReputationCalculator
    {
        public const int MinStanding = -1000;
        public const int MaxStanding = 1000;

        public static ReputationLevel GetLevel(int standing)
        {
            if (standing < -750) return ReputationLevel.KillOnSight;
            if (standing < -500) return ReputationLevel.Threatening;
            if (standing < -200) return ReputationLevel.Dubious;
            if (standing < -100) return ReputationLevel.Apprehensive;
            if (standing < 100) return ReputationLevel.Indifferent;
            if (standing < 200) return ReputationLevel.Amiable;
            if (standing < 500) return ReputationLevel.Kindly;
            if (standing < 750) return ReputationLevel.Warmly;
            return ReputationLevel.Ally;
        }

        public static int ClampStanding(int standing)
        {
            if (standing < MinStanding) return MinStanding;
            if (standing > MaxStanding) return MaxStanding;
            return standing;
        }

        /// <summary>Whether the standing meets or exceeds the required level.</summary>
        public static bool MeetsRequirement(int standing, ReputationLevel required)
        {
            return GetLevel(standing) >= required;
        }
    }
}
