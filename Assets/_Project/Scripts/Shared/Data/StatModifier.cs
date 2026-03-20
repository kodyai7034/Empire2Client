using System;

namespace Empire2.Shared.Data
{
    /// <summary>
    /// A flat stat bonus applied by a buff or debuff ability.
    /// Positive values for buffs, negative for debuffs.
    /// Default (flatBonus=0) means no modification.
    /// </summary>
    [Serializable]
    public struct StatModifier
    {
        public StatType stat;
        public int flatBonus;
    }
}
