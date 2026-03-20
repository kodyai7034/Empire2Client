using System.Collections.Generic;
using NUnit.Framework;
using Empire2.Shared.Data;

namespace Empire2.Tests
{
    [TestFixture]
    public class StatModifierTests
    {
        // Helper: simulate GetStatModifierTotal logic (same as EntityEffects implementation)
        private static int GetStatModifierTotal(List<ActiveEffect> effects, StatType stat)
        {
            int total = 0;
            for (int i = 0; i < effects.Count; i++)
            {
                var effect = effects[i];
                if ((effect.effectType == EffectType.Buff || effect.effectType == EffectType.Debuff)
                    && effect.statModifier.stat == stat && effect.statModifier.flatBonus != 0)
                {
                    total += effect.statModifier.flatBonus;
                }
            }
            return total;
        }

        // Helper: compute effective stat with clamping (same as PlayerAbilities logic)
        private static int GetEffectiveStat(CharacterStats baseStats, List<ActiveEffect> effects, StatType stat)
        {
            int baseStat = baseStats.GetStat(stat);
            int modifier = GetStatModifierTotal(effects, stat);
            int effective = baseStat + modifier;
            return effective < 1 ? 1 : effective;
        }

        // ── US1: Real Stats ─────────────────────────────────────────

        [Test]
        public void GetScalingStat_ReturnsBaseStatValue()
        {
            var stats = new CharacterStats();
            stats.SetStat(StatType.Intelligence, 85);

            Assert.AreEqual(85, stats.GetStat(StatType.Intelligence));
        }

        [Test]
        public void EffectiveStatWithNoModifiers_EqualsBaseStat()
        {
            var stats = new CharacterStats();
            stats.SetStat(StatType.Wisdom, 75);
            var effects = new List<ActiveEffect>();

            int effective = GetEffectiveStat(stats, effects, StatType.Wisdom);

            Assert.AreEqual(75, effective);
        }

        // ── US2: Buffs ──────────────────────────────────────────────

        [Test]
        public void SingleBuffIncreasesEffectiveStat()
        {
            var effects = new List<ActiveEffect>
            {
                new ActiveEffect
                {
                    effectType = EffectType.Buff,
                    sourceAbilityName = "Clarity of Thought",
                    statModifier = new StatModifier { stat = StatType.Intelligence, flatBonus = 20 },
                    remainingDuration = 300f
                }
            };

            int total = GetStatModifierTotal(effects, StatType.Intelligence);

            Assert.AreEqual(20, total);
        }

        [Test]
        public void BuffExpiry_ModifierRemoved()
        {
            var effects = new List<ActiveEffect>
            {
                new ActiveEffect
                {
                    effectType = EffectType.Buff,
                    sourceAbilityName = "Blood Frenzy",
                    statModifier = new StatModifier { stat = StatType.Strength, flatBonus = 20 },
                    remainingDuration = 60f
                }
            };

            Assert.AreEqual(20, GetStatModifierTotal(effects, StatType.Strength));

            // Simulate expiry — remove the effect
            effects.Clear();

            Assert.AreEqual(0, GetStatModifierTotal(effects, StatType.Strength));
        }

        [Test]
        public void ZeroFlatBonus_NoEffect()
        {
            var effects = new List<ActiveEffect>
            {
                new ActiveEffect
                {
                    effectType = EffectType.DoT,
                    sourceAbilityName = "Fireball",
                    statModifier = new StatModifier { stat = StatType.Strength, flatBonus = 0 },
                    remainingDuration = 30f
                }
            };

            int total = GetStatModifierTotal(effects, StatType.Strength);

            Assert.AreEqual(0, total);
        }

        // ── US3: Debuffs ────────────────────────────────────────────

        [Test]
        public void DebuffReducesEffectiveStat()
        {
            var effects = new List<ActiveEffect>
            {
                new ActiveEffect
                {
                    effectType = EffectType.Debuff,
                    sourceAbilityName = "Turgur's Lament",
                    statModifier = new StatModifier { stat = StatType.Agility, flatBonus = -15 },
                    remainingDuration = 60f
                }
            };

            int total = GetStatModifierTotal(effects, StatType.Agility);

            Assert.AreEqual(-15, total);
        }

        [Test]
        public void EffectiveStatClampedToMinimumOne()
        {
            var stats = new CharacterStats();
            stats.SetStat(StatType.Agility, 10);

            var effects = new List<ActiveEffect>
            {
                new ActiveEffect
                {
                    effectType = EffectType.Debuff,
                    sourceAbilityName = "Turgur's Lament",
                    statModifier = new StatModifier { stat = StatType.Agility, flatBonus = -20 },
                    remainingDuration = 60f
                }
            };

            int effective = GetEffectiveStat(stats, effects, StatType.Agility);

            Assert.AreEqual(1, effective, "Effective stat should be clamped to minimum 1");
        }

        // ── US4: Multiple Buff Stacking ─────────────────────────────

        [Test]
        public void MultipleDifferentBuffsStackAdditively()
        {
            var effects = new List<ActiveEffect>
            {
                new ActiveEffect
                {
                    effectType = EffectType.Buff,
                    sourceAbilityName = "Verse of Courage",
                    statModifier = new StatModifier { stat = StatType.Strength, flatBonus = 10 },
                    remainingDuration = 120f
                },
                new ActiveEffect
                {
                    effectType = EffectType.Buff,
                    sourceAbilityName = "Blood Frenzy",
                    statModifier = new StatModifier { stat = StatType.Strength, flatBonus = 20 },
                    remainingDuration = 60f
                }
            };

            int total = GetStatModifierTotal(effects, StatType.Strength);

            Assert.AreEqual(30, total);
        }

        [Test]
        public void BuffAndDebuffOnSameStatCancelPartially()
        {
            var effects = new List<ActiveEffect>
            {
                new ActiveEffect
                {
                    effectType = EffectType.Buff,
                    sourceAbilityName = "Clarity of Thought",
                    statModifier = new StatModifier { stat = StatType.Intelligence, flatBonus = 20 },
                    remainingDuration = 300f
                },
                new ActiveEffect
                {
                    effectType = EffectType.Debuff,
                    sourceAbilityName = "Captivation",
                    statModifier = new StatModifier { stat = StatType.Intelligence, flatBonus = -15 },
                    remainingDuration = 24f
                }
            };

            int total = GetStatModifierTotal(effects, StatType.Intelligence);

            Assert.AreEqual(5, total);
        }

        [Test]
        public void MultipleStatsModifiedIndependently()
        {
            var effects = new List<ActiveEffect>
            {
                new ActiveEffect
                {
                    effectType = EffectType.Buff,
                    sourceAbilityName = "Blood Frenzy",
                    statModifier = new StatModifier { stat = StatType.Strength, flatBonus = 20 },
                    remainingDuration = 60f
                },
                new ActiveEffect
                {
                    effectType = EffectType.Buff,
                    sourceAbilityName = "Kelin's Lucid Refrain",
                    statModifier = new StatModifier { stat = StatType.Wisdom, flatBonus = 15 },
                    remainingDuration = 120f
                }
            };

            Assert.AreEqual(20, GetStatModifierTotal(effects, StatType.Strength));
            Assert.AreEqual(15, GetStatModifierTotal(effects, StatType.Wisdom));
            Assert.AreEqual(0, GetStatModifierTotal(effects, StatType.Intelligence));
        }

        [Test]
        public void RemoveOneBuffLeavesOtherIntact()
        {
            var effects = new List<ActiveEffect>
            {
                new ActiveEffect
                {
                    effectType = EffectType.Buff,
                    sourceAbilityName = "Verse of Courage",
                    statModifier = new StatModifier { stat = StatType.Strength, flatBonus = 10 },
                    remainingDuration = 120f
                },
                new ActiveEffect
                {
                    effectType = EffectType.Buff,
                    sourceAbilityName = "Blood Frenzy",
                    statModifier = new StatModifier { stat = StatType.Strength, flatBonus = 20 },
                    remainingDuration = 60f
                }
            };

            Assert.AreEqual(30, GetStatModifierTotal(effects, StatType.Strength));

            // Remove first buff (simulates expiry)
            effects.RemoveAt(0);

            Assert.AreEqual(20, GetStatModifierTotal(effects, StatType.Strength));
        }
    }
}
