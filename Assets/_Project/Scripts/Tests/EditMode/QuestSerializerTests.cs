using System.Collections.Generic;
using NUnit.Framework;
using Empire2.Shared.Data;
using Empire2.Shared.Utility;

namespace Empire2.Tests
{
    [TestFixture]
    public class QuestSerializerTests
    {
        [Test]
        public void EmptyState_RoundTrips()
        {
            string data = QuestSerializer.Serialize(new List<ActiveQuestState>(), new HashSet<int>());
            QuestSerializer.Deserialize(data, out var active, out var completed);
            Assert.AreEqual(0, active.Count);
            Assert.AreEqual(0, completed.Count);
        }

        [Test]
        public void SingleQuest_RoundTrips()
        {
            var quests = new List<ActiveQuestState>
            {
                new ActiveQuestState { questId = 5, objectiveProgress = new[] { 3, 0, 1 } }
            };
            var done = new HashSet<int> { 1, 2 };

            string data = QuestSerializer.Serialize(quests, done);
            QuestSerializer.Deserialize(data, out var active, out var completed);

            Assert.AreEqual(1, active.Count);
            Assert.AreEqual(5, active[0].questId);
            Assert.AreEqual(3, active[0].objectiveProgress[0]);
            Assert.AreEqual(0, active[0].objectiveProgress[1]);
            Assert.AreEqual(1, active[0].objectiveProgress[2]);
            Assert.IsTrue(completed.Contains(1));
            Assert.IsTrue(completed.Contains(2));
        }

        [Test]
        public void MultipleQuests_RoundTrips()
        {
            var quests = new List<ActiveQuestState>
            {
                new ActiveQuestState { questId = 1, objectiveProgress = new[] { 5 } },
                new ActiveQuestState { questId = 7, objectiveProgress = new[] { 2, 3 } },
                new ActiveQuestState { questId = 12, objectiveProgress = new[] { 0, 0, 0, 1 } }
            };
            var done = new HashSet<int> { 3, 8, 15 };

            string data = QuestSerializer.Serialize(quests, done);
            QuestSerializer.Deserialize(data, out var active, out var completed);

            Assert.AreEqual(3, active.Count);
            Assert.AreEqual(7, active[1].questId);
            Assert.AreEqual(3, active[1].objectiveProgress[1]);
            Assert.AreEqual(3, completed.Count);
        }

        [Test]
        public void NullInput_ReturnsEmpty()
        {
            QuestSerializer.Deserialize(null, out var active, out var completed);
            Assert.AreEqual(0, active.Count);
            Assert.AreEqual(0, completed.Count);
        }

        [Test]
        public void EmptyBraces_ReturnsEmpty()
        {
            QuestSerializer.Deserialize("{}", out var active, out var completed);
            Assert.AreEqual(0, active.Count);
            Assert.AreEqual(0, completed.Count);
        }
    }
}
