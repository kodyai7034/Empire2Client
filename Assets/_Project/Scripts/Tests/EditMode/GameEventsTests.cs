using NUnit.Framework;
using Empire2.Shared.Data;
using Empire2.Shared.Events;

namespace Empire2.Tests
{
    [TestFixture]
    public class GameEventsTests
    {
        [SetUp]
        public void SetUp() => EventBus.Clear();

        [TearDown]
        public void TearDown() => EventBus.Clear();

        // ── EntityDamagedEvent ──────────────────────────────────

        [Test]
        public void EntityDamaged_TwoSubscribers_BothReceiveCorrectData()
        {
            EntityDamagedEvent recv1 = default, recv2 = default;
            EventBus.Subscribe<EntityDamagedEvent>(e => recv1 = e);
            EventBus.Subscribe<EntityDamagedEvent>(e => recv2 = e);

            var evt = new EntityDamagedEvent(attackerNetId: 1, targetNetId: 2, amount: 50, damageType: ResistType.Fire);
            EventBus.Publish(evt);

            Assert.AreEqual(1u, recv1.AttackerNetId);
            Assert.AreEqual(2u, recv1.TargetNetId);
            Assert.AreEqual(50, recv1.Amount);
            Assert.AreEqual(ResistType.Fire, recv1.DamageType);

            Assert.AreEqual(1u, recv2.AttackerNetId);
            Assert.AreEqual(50, recv2.Amount);
        }

        // ── EntityDiedEvent ─────────────────────────────────────

        [Test]
        public void EntityDied_FieldsPreserved()
        {
            EntityDiedEvent recv = default;
            EventBus.Subscribe<EntityDiedEvent>(e => recv = e);

            EventBus.Publish(new EntityDiedEvent(entityNetId: 5, killerNetId: 3));

            Assert.AreEqual(5u, recv.EntityNetId);
            Assert.AreEqual(3u, recv.KillerNetId);
        }

        // ── ResourceChangedEvent ────────────────────────────────

        [Test]
        public void ResourceChanged_OldNewMaxPreserved()
        {
            ResourceChangedEvent recv = default;
            EventBus.Subscribe<ResourceChangedEvent>(e => recv = e);

            EventBus.Publish(new ResourceChangedEvent(
                entityNetId: 10, resourceType: ResourceType.Mana,
                oldValue: 80, newValue: 60, maxValue: 100));

            Assert.AreEqual(10u, recv.EntityNetId);
            Assert.AreEqual(ResourceType.Mana, recv.ResourceType);
            Assert.AreEqual(80, recv.OldValue);
            Assert.AreEqual(60, recv.NewValue);
            Assert.AreEqual(100, recv.MaxValue);
        }

        // ── LevelUpEvent ────────────────────────────────────────

        [Test]
        public void LevelUp_OldAndNewLevel()
        {
            LevelUpEvent recv = default;
            EventBus.Subscribe<LevelUpEvent>(e => recv = e);

            EventBus.Publish(new LevelUpEvent(entityNetId: 7, oldLevel: 4, newLevel: 5));

            Assert.AreEqual(7u, recv.EntityNetId);
            Assert.AreEqual(4, recv.OldLevel);
            Assert.AreEqual(5, recv.NewLevel);
        }

        // ── EntityTargetedEvent ─────────────────────────────────

        [Test]
        public void EntityTargeted_CorrectPlayerAndTarget()
        {
            EntityTargetedEvent recv = default;
            EventBus.Subscribe<EntityTargetedEvent>(e => recv = e);

            EventBus.Publish(new EntityTargetedEvent(playerNetId: 1, targetNetId: 99));

            Assert.AreEqual(1u, recv.PlayerNetId);
            Assert.AreEqual(99u, recv.TargetNetId);
        }

        // ── EntityTargetClearedEvent ────────────────────────────

        [Test]
        public void EntityTargetCleared_ZeroSubscribers_NoError()
        {
            Assert.DoesNotThrow(() =>
                EventBus.Publish(new EntityTargetClearedEvent(playerNetId: 1)));
        }

        [Test]
        public void EntityTargetCleared_FieldPreserved()
        {
            EntityTargetClearedEvent recv = default;
            EventBus.Subscribe<EntityTargetClearedEvent>(e => recv = e);

            EventBus.Publish(new EntityTargetClearedEvent(playerNetId: 42));

            Assert.AreEqual(42u, recv.PlayerNetId);
        }

        // ── SystemMessageEvent ──────────────────────────────────

        [Test]
        public void SystemMessage_TextAndChannelPreserved()
        {
            SystemMessageEvent recv = default;
            EventBus.Subscribe<SystemMessageEvent>(e => recv = e);

            EventBus.Publish(new SystemMessageEvent("Welcome!", ChatChannel.GameMessages));

            Assert.AreEqual("Welcome!", recv.Text);
            Assert.AreEqual(ChatChannel.GameMessages, recv.Channel);
        }

        [Test]
        public void SystemMessage_DefaultChannel_IsSystem()
        {
            SystemMessageEvent recv = default;
            EventBus.Subscribe<SystemMessageEvent>(e => recv = e);

            EventBus.Publish(new SystemMessageEvent("Server restart in 5 minutes"));

            Assert.AreEqual(ChatChannel.System, recv.Channel);
        }

        // ── Cross-event isolation ───────────────────────────────

        [Test]
        public void DifferentEventTypes_DoNotCrossDeliver()
        {
            int damageCount = 0;
            int targetCount = 0;

            EventBus.Subscribe<EntityDamagedEvent>(e => damageCount++);
            EventBus.Subscribe<EntityTargetedEvent>(e => targetCount++);

            EventBus.Publish(new EntityDamagedEvent(1, 2, 10, ResistType.Magic));

            Assert.AreEqual(1, damageCount);
            Assert.AreEqual(0, targetCount);
        }
    }
}
