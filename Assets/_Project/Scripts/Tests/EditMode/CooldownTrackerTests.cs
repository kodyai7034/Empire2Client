using NUnit.Framework;
using Empire2.Shared.Utility;

namespace Empire2.Tests
{
    [TestFixture]
    public class CooldownTrackerTests
    {
        [Test]
        public void NewTracker_NoCooldowns()
        {
            var tracker = new CooldownTracker();
            Assert.IsFalse(tracker.IsOnCooldown(0));
            Assert.AreEqual(0f, tracker.GetRemaining(0));
        }

        [Test]
        public void StartCooldown_IsOnCooldown()
        {
            var tracker = new CooldownTracker();
            tracker.StartCooldown(0, 10f);
            Assert.IsTrue(tracker.IsOnCooldown(0));
            Assert.AreEqual(10f, tracker.GetRemaining(0));
        }

        [Test]
        public void Tick_ReducesRemaining()
        {
            var tracker = new CooldownTracker();
            tracker.StartCooldown(0, 10f);
            tracker.Tick(3f);
            Assert.AreEqual(7f, tracker.GetRemaining(0), 0.01f);
            Assert.IsTrue(tracker.IsOnCooldown(0));
        }

        [Test]
        public void Tick_Expired_NotOnCooldown()
        {
            var tracker = new CooldownTracker();
            tracker.StartCooldown(0, 5f);
            tracker.Tick(6f);
            Assert.IsFalse(tracker.IsOnCooldown(0));
            Assert.AreEqual(0f, tracker.GetRemaining(0));
        }

        [Test]
        public void MultipleCooldowns_Independent()
        {
            var tracker = new CooldownTracker();
            tracker.StartCooldown(0, 5f);
            tracker.StartCooldown(1, 15f);
            tracker.Tick(6f);
            Assert.IsFalse(tracker.IsOnCooldown(0));
            Assert.IsTrue(tracker.IsOnCooldown(1));
            Assert.AreEqual(9f, tracker.GetRemaining(1), 0.01f);
        }

        [Test]
        public void Reset_ClearsAll()
        {
            var tracker = new CooldownTracker();
            tracker.StartCooldown(0, 10f);
            tracker.StartCooldown(1, 20f);
            tracker.Reset();
            Assert.IsFalse(tracker.IsOnCooldown(0));
            Assert.IsFalse(tracker.IsOnCooldown(1));
        }

        [Test]
        public void OverwriteCooldown_UsesNewDuration()
        {
            var tracker = new CooldownTracker();
            tracker.StartCooldown(0, 10f);
            tracker.StartCooldown(0, 20f);
            Assert.AreEqual(20f, tracker.GetRemaining(0));
        }
    }
}
