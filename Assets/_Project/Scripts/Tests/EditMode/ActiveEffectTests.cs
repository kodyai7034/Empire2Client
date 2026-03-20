using NUnit.Framework;
using Empire2.Shared.Data;

namespace Empire2.Tests
{
    [TestFixture]
    public class ActiveEffectTests
    {
        [Test]
        public void NewEffect_NotExpired()
        {
            var effect = new ActiveEffect
            {
                effectType = EffectType.DamageShield,
                remainingDuration = 60f,
                amount = 10
            };
            Assert.IsFalse(effect.IsExpired);
        }

        [Test]
        public void Tick_ReducesDuration()
        {
            var effect = new ActiveEffect { remainingDuration = 10f };
            effect.Tick(3f);
            Assert.AreEqual(7f, effect.remainingDuration, 0.01f);
        }

        [Test]
        public void Tick_Expired_WhenDurationZero()
        {
            var effect = new ActiveEffect { remainingDuration = 5f };
            effect.Tick(6f);
            Assert.IsTrue(effect.IsExpired);
        }

        [Test]
        public void DoT_TickInterval_ShouldTick()
        {
            var effect = new ActiveEffect
            {
                effectType = EffectType.DoT,
                remainingDuration = 30f,
                tickInterval = 3f,
                tickTimer = 3f,
                amount = 10
            };

            // First tick: 1 second passes, timer goes to 2
            effect.Tick(1f);
            Assert.IsFalse(effect.ShouldTick());

            // Tick 2 more seconds: timer goes to 0
            effect.Tick(2f);
            Assert.IsTrue(effect.ShouldTick());
        }

        [Test]
        public void NoTickInterval_NeverTicks()
        {
            var effect = new ActiveEffect
            {
                effectType = EffectType.DamageShield,
                remainingDuration = 60f,
                tickInterval = 0f
            };
            effect.Tick(5f);
            Assert.IsFalse(effect.ShouldTick());
        }

        [Test]
        public void ShouldTick_ResetsTimer()
        {
            var effect = new ActiveEffect
            {
                effectType = EffectType.DoT,
                remainingDuration = 30f,
                tickInterval = 3f,
                tickTimer = 0.5f
            };

            effect.Tick(1f); // timer goes to -0.5
            Assert.IsTrue(effect.ShouldTick()); // fires, timer resets to tickInterval - 0.5 = 2.5
            Assert.IsFalse(effect.ShouldTick()); // shouldn't tick again immediately
        }
    }
}
