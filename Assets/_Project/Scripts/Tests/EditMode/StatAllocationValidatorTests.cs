using NUnit.Framework;
using Empire2.Shared.Data;
using Empire2.Shared.Utility;

namespace Empire2.Tests
{
    [TestFixture]
    public class StatAllocationValidatorTests
    {
        private CharacterStats baseStats;

        [SetUp]
        public void SetUp()
        {
            // Typical human base stats
            baseStats = new CharacterStats();
            baseStats.SetStat(StatType.Strength, 75);
            baseStats.SetStat(StatType.Stamina, 75);
            baseStats.SetStat(StatType.Agility, 75);
            baseStats.SetStat(StatType.Dexterity, 75);
            baseStats.SetStat(StatType.Intelligence, 75);
            baseStats.SetStat(StatType.Wisdom, 75);
            baseStats.SetStat(StatType.Charisma, 75);
        }

        [Test]
        public void ValidAllocation_ExactlyMaxBonusPoints_Passes()
        {
            var allocated = baseStats;
            allocated.SetStat(StatType.Strength, 85);  // +10
            allocated.SetStat(StatType.Stamina, 85);   // +10
            allocated.SetStat(StatType.Agility, 85);   // +10

            bool result = StatAllocationValidator.Validate(baseStats, allocated, out string error);

            Assert.IsTrue(result);
            Assert.IsNull(error);
        }

        [Test]
        public void ValidAllocation_MaxInOneStatRemainderInAnother_Passes()
        {
            var allocated = baseStats;
            allocated.SetStat(StatType.Strength, 95); // +20 (at per-stat cap)
            allocated.SetStat(StatType.Stamina, 85);  // +10

            bool result = StatAllocationValidator.Validate(baseStats, allocated, out string error);

            Assert.IsTrue(result);
            Assert.IsNull(error);
        }

        [Test]
        public void InvalidAllocation_AllPointsInOneStat_ExceedsCap()
        {
            var allocated = baseStats;
            allocated.SetStat(StatType.Strength, 105); // +30 exceeds per-stat cap of 20

            bool result = StatAllocationValidator.Validate(baseStats, allocated, out string error);

            Assert.IsFalse(result);
            Assert.That(error, Does.Contain("exceeds maximum bonus"));
        }

        [Test]
        public void InvalidAllocation_TooManyPoints_Fails()
        {
            var allocated = baseStats;
            allocated.SetStat(StatType.Strength, 86);  // +11
            allocated.SetStat(StatType.Stamina, 85);   // +10
            allocated.SetStat(StatType.Agility, 85);   // +10 = 31

            bool result = StatAllocationValidator.Validate(baseStats, allocated, out string error);

            Assert.IsFalse(result);
            Assert.That(error, Does.Contain("Must allocate exactly"));
        }

        [Test]
        public void InvalidAllocation_TooFewPoints_Fails()
        {
            var allocated = baseStats;
            allocated.SetStat(StatType.Strength, 85);  // +10
            allocated.SetStat(StatType.Stamina, 85);   // +10 = 20

            bool result = StatAllocationValidator.Validate(baseStats, allocated, out string error);

            Assert.IsFalse(result);
            Assert.That(error, Does.Contain("Must allocate exactly"));
        }

        [Test]
        public void InvalidAllocation_ZeroPoints_Fails()
        {
            bool result = StatAllocationValidator.Validate(baseStats, baseStats, out string error);

            Assert.IsFalse(result);
            Assert.That(error, Does.Contain("Must allocate exactly 30 bonus points (got 0)"));
        }

        [Test]
        public void InvalidAllocation_StatBelowBase_Fails()
        {
            var allocated = baseStats;
            allocated.SetStat(StatType.Strength, 70); // -5 below base

            bool result = StatAllocationValidator.Validate(baseStats, allocated, out string error);

            Assert.IsFalse(result);
            Assert.That(error, Does.Contain("cannot be lower than base"));
        }

        [Test]
        public void InvalidAllocation_SingleStatExceedsMax_Fails()
        {
            var allocated = baseStats;
            allocated.SetStat(StatType.Strength, 96); // +21 (cap is 20)
            allocated.SetStat(StatType.Stamina, 84);  // +9

            bool result = StatAllocationValidator.Validate(baseStats, allocated, out string error);

            Assert.IsFalse(result);
            Assert.That(error, Does.Contain("exceeds maximum bonus"));
        }

        [Test]
        public void ValidAllocation_MaxPerStatExactly_Passes()
        {
            var allocated = baseStats;
            allocated.SetStat(StatType.Strength, 95); // +20 exactly at cap
            allocated.SetStat(StatType.Stamina, 85);  // +10

            bool result = StatAllocationValidator.Validate(baseStats, allocated, out string error);

            Assert.IsTrue(result);
            Assert.IsNull(error);
        }

        [Test]
        public void ValidAllocation_SpreadAcrossAllStats_Passes()
        {
            var allocated = baseStats;
            // +5 to each of 6 stats = 30
            allocated.SetStat(StatType.Strength, 80);
            allocated.SetStat(StatType.Stamina, 80);
            allocated.SetStat(StatType.Agility, 80);
            allocated.SetStat(StatType.Dexterity, 80);
            allocated.SetStat(StatType.Intelligence, 80);
            allocated.SetStat(StatType.Wisdom, 80);

            bool result = StatAllocationValidator.Validate(baseStats, allocated, out string error);

            Assert.IsTrue(result);
            Assert.IsNull(error);
        }

        [Test]
        public void StatCount_MatchesStatTypeEnum()
        {
            int enumCount = System.Enum.GetValues(typeof(StatType)).Length;
            Assert.AreEqual(enumCount, StatAllocationValidator.StatCount,
                "StatCount must match StatType enum count — update validator if new stats are added");
        }

        [Test]
        public void Constants_AreCorrect()
        {
            Assert.AreEqual(30, StatAllocationValidator.MaxBonusPoints);
            Assert.AreEqual(20, StatAllocationValidator.MaxPointsPerStat);
        }
    }
}
