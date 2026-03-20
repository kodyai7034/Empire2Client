using Empire2.Shared.Data;

namespace Empire2.Shared.Utility
{
    public static class StatCalculator
    {
        public static int CalculateMaxHP(int baseHP, int level, float hpPerLevel, int stamina, int baseStamina)
        {
            return baseHP + (int)((level - 1) * hpPerLevel) + (stamina - baseStamina) * 2;
        }

        public static int CalculateMaxMana(int baseMana, int level, float manaPerLevel, int wisdom, int baseWisdom)
        {
            return baseMana + (int)((level - 1) * manaPerLevel) + (wisdom - baseWisdom) * 3;
        }

        public static int CalculateMaxEndurance(int baseEndurance, int level, float endurancePerLevel)
        {
            return baseEndurance + (int)((level - 1) * endurancePerLevel);
        }
    }
}
