using NUnit.Framework;
using Empire2.Shared.Events;

namespace Empire2.Tests
{
    [TestFixture]
    public class TargetingTests
    {
        [SetUp]
        public void SetUp() => EventBus.Clear();

        [TearDown]
        public void TearDown() => EventBus.Clear();

        [Test]
        public void EntityTargetedEvent_FieldsPreserved()
        {
            EntityTargetedEvent recv = default;
            EventBus.Subscribe<EntityTargetedEvent>(e => recv = e);

            EventBus.Publish(new EntityTargetedEvent(playerNetId: 1, targetNetId: 42));

            Assert.AreEqual(1u, recv.PlayerNetId);
            Assert.AreEqual(42u, recv.TargetNetId);
        }

        [Test]
        public void EntityTargetClearedEvent_FieldsPreserved()
        {
            EntityTargetClearedEvent recv = default;
            EventBus.Subscribe<EntityTargetClearedEvent>(e => recv = e);

            EventBus.Publish(new EntityTargetClearedEvent(playerNetId: 1));

            Assert.AreEqual(1u, recv.PlayerNetId);
        }

        [Test]
        public void TargetThenClear_BothEventsFire()
        {
            int targetedCount = 0;
            int clearedCount = 0;

            EventBus.Subscribe<EntityTargetedEvent>(e => targetedCount++);
            EventBus.Subscribe<EntityTargetClearedEvent>(e => clearedCount++);

            EventBus.Publish(new EntityTargetedEvent(1, 42));
            EventBus.Publish(new EntityTargetClearedEvent(1));

            Assert.AreEqual(1, targetedCount);
            Assert.AreEqual(1, clearedCount);
        }

        [Test]
        public void RetargetPublishesClearThenTarget()
        {
            // Simulates the SyncVar hook behavior: old target cleared, new target set
            var events = new System.Collections.Generic.List<string>();

            EventBus.Subscribe<EntityTargetClearedEvent>(e => events.Add("clear"));
            EventBus.Subscribe<EntityTargetedEvent>(e => events.Add("target"));

            // Simulate retarget: clear old, then target new
            EventBus.Publish(new EntityTargetClearedEvent(1));
            EventBus.Publish(new EntityTargetedEvent(1, 99));

            Assert.AreEqual(2, events.Count);
            Assert.AreEqual("clear", events[0]);
            Assert.AreEqual("target", events[1]);
        }

        [Test]
        public void TargetedEvent_ZeroSubscribers_NoError()
        {
            Assert.DoesNotThrow(() =>
                EventBus.Publish(new EntityTargetedEvent(1, 42)));
        }

        [Test]
        public void ClearedEvent_ZeroSubscribers_NoError()
        {
            Assert.DoesNotThrow(() =>
                EventBus.Publish(new EntityTargetClearedEvent(1)));
        }
    }
}
