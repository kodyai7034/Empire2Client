using NUnit.Framework;
using Empire2.Shared.Utility;

namespace Empire2.Tests
{
    [TestFixture]
    public class ThreatTableTests
    {
        [Test]
        public void Empty_CountZero()
        {
            var table = new ThreatTable();
            Assert.AreEqual(0, table.Count);
        }

        [Test]
        public void Empty_TopThreatReturnsZero()
        {
            var table = new ThreatTable();
            var (netId, threat) = table.GetTopThreat();
            Assert.AreEqual(0u, netId);
            Assert.AreEqual(0f, threat);
        }

        [Test]
        public void AddThreat_CreatesEntry()
        {
            var table = new ThreatTable();
            table.AddThreat(1, 100f);
            Assert.AreEqual(1, table.Count);
            Assert.AreEqual(100f, table.GetThreat(1));
        }

        [Test]
        public void AddThreat_Accumulates()
        {
            var table = new ThreatTable();
            table.AddThreat(1, 50f);
            table.AddThreat(1, 30f);
            Assert.AreEqual(80f, table.GetThreat(1));
        }

        [Test]
        public void GetTopThreat_ReturnsHighest()
        {
            var table = new ThreatTable();
            table.AddThreat(1, 50f);
            table.AddThreat(2, 150f);
            table.AddThreat(3, 75f);
            var (topId, topThreat) = table.GetTopThreat();
            Assert.AreEqual(2u, topId);
            Assert.AreEqual(150f, topThreat);
        }

        [Test]
        public void SetThreat_OverwritesExisting()
        {
            var table = new ThreatTable();
            table.AddThreat(1, 100f);
            table.SetThreat(1, 500f);
            Assert.AreEqual(500f, table.GetThreat(1));
        }

        [Test]
        public void RemovePlayer_RemovesFromTable()
        {
            var table = new ThreatTable();
            table.AddThreat(1, 100f);
            table.AddThreat(2, 200f);
            table.RemovePlayer(1);
            Assert.AreEqual(1, table.Count);
            Assert.IsFalse(table.HasPlayer(1));
            Assert.IsTrue(table.HasPlayer(2));
        }

        [Test]
        public void Clear_EmptiesTable()
        {
            var table = new ThreatTable();
            table.AddThreat(1, 100f);
            table.AddThreat(2, 200f);
            table.Clear();
            Assert.AreEqual(0, table.Count);
        }

        [Test]
        public void GetThreat_UnknownPlayer_ReturnsZero()
        {
            var table = new ThreatTable();
            Assert.AreEqual(0f, table.GetThreat(99));
        }

        [Test]
        public void Hysteresis_DoesNotSwitchWhenClose()
        {
            var table = new ThreatTable();
            table.AddThreat(1, 100f); // current target
            table.AddThreat(2, 105f); // 5% more — below 10% hysteresis

            uint target = table.GetTopTarget(1, 0.1f);
            Assert.AreEqual(1u, target); // stays on current
        }

        [Test]
        public void Hysteresis_SwitchesWhenExceeded()
        {
            var table = new ThreatTable();
            table.AddThreat(1, 100f); // current target
            table.AddThreat(2, 120f); // 20% more — exceeds 10% hysteresis

            uint target = table.GetTopTarget(1, 0.1f);
            Assert.AreEqual(2u, target); // switches
        }

        [Test]
        public void Hysteresis_CurrentTargetRemoved_PicksAbsoluteTop()
        {
            var table = new ThreatTable();
            table.AddThreat(1, 50f);
            table.AddThreat(2, 150f);

            // Current target (3) not on table — should pick absolute top
            uint target = table.GetTopTarget(3, 0.1f);
            Assert.AreEqual(2u, target);
        }

        [Test]
        public void HasPlayer_ReturnsFalseForUnknown()
        {
            var table = new ThreatTable();
            Assert.IsFalse(table.HasPlayer(99));
        }

        [Test]
        public void GetAllPlayers_ReturnsAllNetIds()
        {
            var table = new ThreatTable();
            table.AddThreat(1, 10f);
            table.AddThreat(2, 20f);
            table.AddThreat(3, 30f);
            var players = table.GetAllPlayers();
            Assert.AreEqual(3, players.Count);
            Assert.Contains(1u, players);
            Assert.Contains(2u, players);
            Assert.Contains(3u, players);
        }
    }
}
