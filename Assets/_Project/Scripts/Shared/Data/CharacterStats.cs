using System;

namespace Empire2.Shared.Data
{
    [Serializable]
    public struct CharacterStats
    {
        public int strength;
        public int stamina;
        public int agility;
        public int dexterity;
        public int intelligence;
        public int wisdom;
        public int charisma;

        public int GetStat(StatType stat)
        {
            return stat switch
            {
                StatType.Strength => strength,
                StatType.Stamina => stamina,
                StatType.Agility => agility,
                StatType.Dexterity => dexterity,
                StatType.Intelligence => intelligence,
                StatType.Wisdom => wisdom,
                StatType.Charisma => charisma,
                _ => throw new ArgumentOutOfRangeException(nameof(stat), stat, "Unknown StatType")
            };
        }

        public void SetStat(StatType stat, int value)
        {
            switch (stat)
            {
                case StatType.Strength: strength = value; break;
                case StatType.Stamina: stamina = value; break;
                case StatType.Agility: agility = value; break;
                case StatType.Dexterity: dexterity = value; break;
                case StatType.Intelligence: intelligence = value; break;
                case StatType.Wisdom: wisdom = value; break;
                case StatType.Charisma: charisma = value; break;
            }
        }

        public int Total => strength + stamina + agility + dexterity + intelligence + wisdom + charisma;

        public static CharacterStats operator +(CharacterStats a, CharacterStats b)
        {
            return new CharacterStats
            {
                strength = a.strength + b.strength,
                stamina = a.stamina + b.stamina,
                agility = a.agility + b.agility,
                dexterity = a.dexterity + b.dexterity,
                intelligence = a.intelligence + b.intelligence,
                wisdom = a.wisdom + b.wisdom,
                charisma = a.charisma + b.charisma
            };
        }
    }
}
