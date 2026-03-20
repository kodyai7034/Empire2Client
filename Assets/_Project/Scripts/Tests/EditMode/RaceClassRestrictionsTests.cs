using NUnit.Framework;
using Empire2.Shared.Data;
using System;
using System.Linq;

namespace Empire2.Tests
{
    [TestFixture]
    public class RaceClassRestrictionsTests
    {
        // ── Every race has at least one class ──────────────────────

        [Test]
        public void AllRaces_HaveAtLeastOneClass()
        {
            foreach (RaceType race in Enum.GetValues(typeof(RaceType)))
            {
                var classes = RaceClassRestrictions.GetAllowedClasses(race);
                Assert.IsTrue(classes.Count > 0,
                    $"{race} has no allowed classes");
            }
        }

        // ── Every class is available to at least one race ─────────

        [Test]
        public void AllClasses_AvailableToAtLeastOneRace()
        {
            foreach (ClassType cls in Enum.GetValues(typeof(ClassType)))
            {
                bool found = false;
                foreach (RaceType race in Enum.GetValues(typeof(RaceType)))
                {
                    if (RaceClassRestrictions.IsAllowed(race, cls))
                    {
                        found = true;
                        break;
                    }
                }
                Assert.IsTrue(found,
                    $"{cls} is not available to any race");
            }
        }

        // ── Warrior is universally available ──────────────────────

        [Test]
        public void Warrior_AvailableToMostRaces()
        {
            // Warrior should be widely available (classic MMO design)
            int raceCount = 0;
            foreach (RaceType race in Enum.GetValues(typeof(RaceType)))
            {
                if (RaceClassRestrictions.IsAllowed(race, ClassType.Warrior))
                    raceCount++;
            }
            // Warrior should be available to at least half the races
            int totalRaces = Enum.GetValues(typeof(RaceType)).Length;
            Assert.GreaterOrEqual(raceCount, totalRaces / 2,
                "Warrior should be available to at least half of all races");
        }

        // ── Known restrictions (EQ-accurate) ─────────────────────

        [Test]
        public void DarkElf_CannotBeDruid()
        {
            Assert.IsFalse(RaceClassRestrictions.IsAllowed(RaceType.DarkElf, ClassType.Druid));
        }

        [Test]
        public void DarkElf_CanBeNecromancer()
        {
            Assert.IsTrue(RaceClassRestrictions.IsAllowed(RaceType.DarkElf, ClassType.Necromancer));
        }

        [Test]
        public void Ogre_CannotBePaladin()
        {
            Assert.IsFalse(RaceClassRestrictions.IsAllowed(RaceType.Ogre, ClassType.Paladin));
        }

        [Test]
        public void HighElf_CanBePaladin()
        {
            Assert.IsTrue(RaceClassRestrictions.IsAllowed(RaceType.HighElf, ClassType.Paladin));
        }

        [Test]
        public void Iksar_CanBeShadowKnight()
        {
            Assert.IsTrue(RaceClassRestrictions.IsAllowed(RaceType.Iksar, ClassType.ShadowKnight));
        }

        [Test]
        public void Halfling_CannotBeNecromancer()
        {
            Assert.IsFalse(RaceClassRestrictions.IsAllowed(RaceType.Halfling, ClassType.Necromancer));
        }

        // ── IsAllowed and GetAllowedClasses are consistent ────────

        [Test]
        public void IsAllowed_ConsistentWith_GetAllowedClasses()
        {
            foreach (RaceType race in Enum.GetValues(typeof(RaceType)))
            {
                var allowed = RaceClassRestrictions.GetAllowedClasses(race);
                foreach (ClassType cls in Enum.GetValues(typeof(ClassType)))
                {
                    bool isAllowed = RaceClassRestrictions.IsAllowed(race, cls);
                    bool inSet = allowed.Contains(cls);
                    Assert.AreEqual(isAllowed, inSet,
                        $"Mismatch for {race}/{cls}: IsAllowed={isAllowed}, InSet={inSet}");
                }
            }
        }
    }
}
