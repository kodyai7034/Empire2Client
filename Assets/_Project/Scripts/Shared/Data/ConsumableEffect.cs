using System;

namespace Empire2.Shared.Data
{
    public enum ConsumableEffectType
    {
        None,
        HealHP,
        RestoreMana,
        RestoreEndurance
    }

    [Serializable]
    public struct ConsumableEffect
    {
        public ConsumableEffectType effectType;
        public int amount;
    }
}
