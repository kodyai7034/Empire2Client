using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Empire2.Shared.Events;

namespace Empire2.Tests
{
    // Test event structs (local to tests)
    public struct TestEventA { public int Value; }
    public struct TestEventB { public string Text; }

    [TestFixture]
    public class EventBusTests
    {
        [SetUp]
        public void SetUp()
        {
            EventBus.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            EventBus.Clear();
        }

        // ── Basic subscribe/publish ─────────────────────────────

        [Test]
        public void Subscribe_ReceivesPublishedEvent()
        {
            int received = 0;
            EventBus.Subscribe<TestEventA>(e => received = e.Value);

            EventBus.Publish(new TestEventA { Value = 42 });

            Assert.AreEqual(42, received);
        }

        [Test]
        public void MultipleSubscribers_AllReceiveEvent()
        {
            int count = 0;
            EventBus.Subscribe<TestEventA>(e => count++);
            EventBus.Subscribe<TestEventA>(e => count++);
            EventBus.Subscribe<TestEventA>(e => count++);

            EventBus.Publish(new TestEventA { Value = 1 });

            Assert.AreEqual(3, count);
        }

        [Test]
        public void DifferentEventTypes_RoutedCorrectly()
        {
            int aReceived = 0;
            string bReceived = null;

            EventBus.Subscribe<TestEventA>(e => aReceived = e.Value);
            EventBus.Subscribe<TestEventB>(e => bReceived = e.Text);

            EventBus.Publish(new TestEventA { Value = 10 });
            EventBus.Publish(new TestEventB { Text = "hello" });

            Assert.AreEqual(10, aReceived);
            Assert.AreEqual("hello", bReceived);
        }

        // ── Unsubscribe ─────────────────────────────────────────

        [Test]
        public void Unsubscribe_StopsReceiving()
        {
            int count = 0;
            void Handler(TestEventA e) => count++;

            EventBus.Subscribe<TestEventA>(Handler);
            EventBus.Publish(new TestEventA());
            Assert.AreEqual(1, count);

            EventBus.Unsubscribe<TestEventA>(Handler);
            EventBus.Publish(new TestEventA());
            Assert.AreEqual(1, count); // Not incremented
        }

        // ── Zero subscribers ────────────────────────────────────

        [Test]
        public void Publish_ZeroSubscribers_NoError()
        {
            Assert.DoesNotThrow(() => EventBus.Publish(new TestEventA { Value = 99 }));
        }

        // ── Exception handling ──────────────────────────────────

        [Test]
        public void SubscriberException_DoesNotBreakOtherSubscribers()
        {
            int received = 0;

            EventBus.Subscribe<TestEventA>(e => throw new System.Exception("bad subscriber"));
            EventBus.Subscribe<TestEventA>(e => received = e.Value);

            // Expect the logged exception so Unity test runner doesn't fail on it
            LogAssert.Expect(LogType.Exception, "Exception: bad subscriber");

            // Should not throw — exception is caught and logged
            Assert.DoesNotThrow(() => EventBus.Publish(new TestEventA { Value = 7 }));
            Assert.AreEqual(7, received);
        }

        // ── Deferred subscribe during dispatch ──────────────────

        [Test]
        public void SubscribeDuringDispatch_DeferredToAfter()
        {
            int lateCount = 0;

            EventBus.Subscribe<TestEventA>(e =>
            {
                // Subscribe a new handler during dispatch
                EventBus.Subscribe<TestEventA>(e2 => lateCount++);
            });

            // First publish: the late subscriber shouldn't fire (it was deferred)
            EventBus.Publish(new TestEventA());
            Assert.AreEqual(0, lateCount);

            // Second publish: now the late subscriber should be active
            EventBus.Publish(new TestEventA());
            Assert.AreEqual(1, lateCount);
        }

        // ── Deferred unsubscribe during dispatch ────────────────

        [Test]
        public void UnsubscribeDuringDispatch_DeferredToAfter()
        {
            int count = 0;
            void Target(TestEventA e) => count++;

            EventBus.Subscribe<TestEventA>(e =>
            {
                // Unsubscribe another handler during dispatch
                EventBus.Unsubscribe<TestEventA>(Target);
            });
            EventBus.Subscribe<TestEventA>(Target);

            // First publish: Target still fires (unsubscribe is deferred)
            EventBus.Publish(new TestEventA());
            Assert.AreEqual(1, count);

            // Second publish: Target is now unsubscribed
            EventBus.Publish(new TestEventA());
            Assert.AreEqual(1, count);
        }

        // ── Nested publish (publish during dispatch) ────────────

        [Test]
        public void PublishDuringDispatch_QueuedNotRecursive()
        {
            int orderCounter = 0;
            int firstOrder = 0;
            int nestedOrder = 0;

            EventBus.Subscribe<TestEventA>(e =>
            {
                firstOrder = ++orderCounter;
                // Publish another event during dispatch
                EventBus.Publish(new TestEventB { Text = "nested" });
            });

            EventBus.Subscribe<TestEventB>(e =>
            {
                nestedOrder = ++orderCounter;
            });

            EventBus.Publish(new TestEventA());

            // First handler runs first, nested runs after current dispatch completes
            Assert.AreEqual(1, firstOrder);
            Assert.AreEqual(2, nestedOrder);
        }

        // ── Clear ───────────────────────────────────────────────

        [Test]
        public void Clear_RemovesAllSubscribers()
        {
            int count = 0;
            EventBus.Subscribe<TestEventA>(e => count++);
            EventBus.Subscribe<TestEventB>(e => count++);

            EventBus.Clear();

            EventBus.Publish(new TestEventA());
            EventBus.Publish(new TestEventB { Text = "test" });
            Assert.AreEqual(0, count);
        }

        // ── Event data integrity ────────────────────────────────

        [Test]
        public void EventData_PreservedAcrossSubscribers()
        {
            int val1 = 0, val2 = 0;
            EventBus.Subscribe<TestEventA>(e => val1 = e.Value);
            EventBus.Subscribe<TestEventA>(e => val2 = e.Value);

            EventBus.Publish(new TestEventA { Value = 123 });

            Assert.AreEqual(123, val1);
            Assert.AreEqual(123, val2);
        }
    }
}
