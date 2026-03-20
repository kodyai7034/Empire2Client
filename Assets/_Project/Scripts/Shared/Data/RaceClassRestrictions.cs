using System.Collections.Generic;

namespace Empire2.Shared.Data
{
    public static class RaceClassRestrictions
    {
        private static readonly Dictionary<RaceType, HashSet<ClassType>> AllowedClasses = new()
        {
            [RaceType.Human] = new HashSet<ClassType>
            {
                ClassType.Warrior, ClassType.Cleric, ClassType.Paladin, ClassType.Ranger,
                ClassType.ShadowKnight, ClassType.Druid, ClassType.Monk, ClassType.Bard,
                ClassType.Rogue, ClassType.Necromancer, ClassType.Wizard, ClassType.Magician,
                ClassType.Enchanter
            },
            [RaceType.HighElf] = new HashSet<ClassType>
            {
                ClassType.Cleric, ClassType.Paladin, ClassType.Wizard, ClassType.Magician,
                ClassType.Enchanter
            },
            [RaceType.DarkElf] = new HashSet<ClassType>
            {
                ClassType.Warrior, ClassType.Cleric, ClassType.ShadowKnight, ClassType.Rogue,
                ClassType.Necromancer, ClassType.Wizard, ClassType.Magician, ClassType.Enchanter
            },
            [RaceType.WoodElf] = new HashSet<ClassType>
            {
                ClassType.Warrior, ClassType.Ranger, ClassType.Druid, ClassType.Bard,
                ClassType.Rogue, ClassType.Beastlord
            },
            [RaceType.HalfElf] = new HashSet<ClassType>
            {
                ClassType.Warrior, ClassType.Paladin, ClassType.Ranger, ClassType.Druid,
                ClassType.Bard, ClassType.Rogue
            },
            [RaceType.Dwarf] = new HashSet<ClassType>
            {
                ClassType.Warrior, ClassType.Cleric, ClassType.Paladin, ClassType.Rogue,
                ClassType.Berserker
            },
            [RaceType.Gnome] = new HashSet<ClassType>
            {
                ClassType.Warrior, ClassType.Cleric, ClassType.Paladin, ClassType.ShadowKnight,
                ClassType.Rogue, ClassType.Necromancer, ClassType.Wizard, ClassType.Magician,
                ClassType.Enchanter
            },
            [RaceType.Halfling] = new HashSet<ClassType>
            {
                ClassType.Warrior, ClassType.Cleric, ClassType.Paladin, ClassType.Ranger,
                ClassType.Druid, ClassType.Rogue
            },
            [RaceType.Barbarian] = new HashSet<ClassType>
            {
                ClassType.Warrior, ClassType.Rogue, ClassType.Shaman, ClassType.Beastlord,
                ClassType.Berserker
            },
            [RaceType.Ogre] = new HashSet<ClassType>
            {
                ClassType.Warrior, ClassType.ShadowKnight, ClassType.Shaman, ClassType.Beastlord,
                ClassType.Berserker
            },
            [RaceType.Troll] = new HashSet<ClassType>
            {
                ClassType.Warrior, ClassType.ShadowKnight, ClassType.Shaman, ClassType.Beastlord,
                ClassType.Berserker
            },
            [RaceType.Erudite] = new HashSet<ClassType>
            {
                ClassType.Cleric, ClassType.Paladin, ClassType.ShadowKnight, ClassType.Necromancer,
                ClassType.Wizard, ClassType.Magician, ClassType.Enchanter
            },
            [RaceType.Iksar] = new HashSet<ClassType>
            {
                ClassType.Warrior, ClassType.ShadowKnight, ClassType.Monk, ClassType.Shaman,
                ClassType.Necromancer, ClassType.Beastlord
            },
            [RaceType.VahShir] = new HashSet<ClassType>
            {
                ClassType.Warrior, ClassType.Bard, ClassType.Rogue, ClassType.Shaman,
                ClassType.Beastlord, ClassType.Berserker
            }
        };

        public static bool IsAllowed(RaceType race, ClassType classType)
        {
            return AllowedClasses.TryGetValue(race, out var classes) && classes.Contains(classType);
        }

        public static IReadOnlyCollection<ClassType> GetAllowedClasses(RaceType race)
        {
            return AllowedClasses.TryGetValue(race, out var classes)
                ? classes
                : new HashSet<ClassType>();
        }
    }
}
