namespace Empire2.Shared.Data
{
    /// <summary>
    /// EQ-standard reputation tiers. Ordered from most hostile to most friendly.
    /// Thresholds: KOS < -750, Threatening < -500, Dubious < -200,
    /// Apprehensive < -100, Indifferent < 100, Amiable < 200,
    /// Kindly < 500, Warmly < 750, Ally >= 750
    /// </summary>
    public enum ReputationLevel
    {
        KillOnSight,    // < -750
        Threatening,    // -750 to -501
        Dubious,        // -500 to -201
        Apprehensive,   // -200 to -101
        Indifferent,    // -100 to 99
        Amiable,        // 100 to 199
        Kindly,         // 200 to 499
        Warmly,         // 500 to 749
        Ally            // >= 750
    }
}
