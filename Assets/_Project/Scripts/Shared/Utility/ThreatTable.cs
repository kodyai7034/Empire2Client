using System.Collections.Generic;

namespace Empire2.Shared.Utility
{
    /// <summary>
    /// Pure C# threat tracking for a single mob. No Unity dependency. Fully testable.
    /// Tracks threat per player, supports hysteresis to prevent target flickering,
    /// and provides sorted target selection.
    /// </summary>
    public class ThreatTable
    {
        private readonly Dictionary<uint, float> entries = new();

        /// <summary>Number of players on the threat table.</summary>
        public int Count => entries.Count;

        /// <summary>Add threat to a player. Creates entry if new.</summary>
        public void AddThreat(uint playerNetId, float amount)
        {
            if (entries.ContainsKey(playerNetId))
                entries[playerNetId] += amount;
            else
                entries[playerNetId] = amount;
        }

        /// <summary>Set absolute threat value (used by Taunt).</summary>
        public void SetThreat(uint playerNetId, float amount)
        {
            entries[playerNetId] = amount;
        }

        /// <summary>Get current threat for a player. Returns 0 if not on table.</summary>
        public float GetThreat(uint playerNetId)
        {
            return entries.TryGetValue(playerNetId, out var threat) ? threat : 0f;
        }

        /// <summary>
        /// Returns the netId and threat of the highest threat player.
        /// Returns (0, 0) if table is empty.
        /// </summary>
        public (uint netId, float threat) GetTopThreat()
        {
            uint topId = 0;
            float topThreat = 0f;

            foreach (var kvp in entries)
            {
                if (kvp.Value > topThreat)
                {
                    topThreat = kvp.Value;
                    topId = kvp.Key;
                }
            }

            return (topId, topThreat);
        }

        /// <summary>
        /// Returns the netId that should be the current target.
        /// Only switches from currentTarget if another player exceeds
        /// the current target's threat by the hysteresis margin (default 10%).
        /// This prevents rapid target flickering when two players are close in threat.
        /// </summary>
        public uint GetTopTarget(uint currentTargetNetId, float hysteresisPercent = 0.1f)
        {
            if (entries.Count == 0) return 0;

            float currentThreat = GetThreat(currentTargetNetId);
            float switchThreshold = currentThreat * (1f + hysteresisPercent);

            uint topId = currentTargetNetId;
            float topThreat = currentThreat;

            foreach (var kvp in entries)
            {
                if (kvp.Key == currentTargetNetId) continue;

                // Only switch if exceeds threshold (hysteresis)
                if (kvp.Value > switchThreshold && kvp.Value > topThreat)
                {
                    topThreat = kvp.Value;
                    topId = kvp.Key;
                }
            }

            // If current target has 0 threat (removed or never set), pick absolute top
            if (currentThreat <= 0f)
            {
                var (absoluteTopId, _) = GetTopThreat();
                return absoluteTopId;
            }

            return topId;
        }

        /// <summary>Remove a player from the threat table.</summary>
        public void RemovePlayer(uint playerNetId)
        {
            entries.Remove(playerNetId);
        }

        /// <summary>Check if a player is on the threat table.</summary>
        public bool HasPlayer(uint playerNetId)
        {
            return entries.ContainsKey(playerNetId);
        }

        /// <summary>Clear all threat entries.</summary>
        public void Clear()
        {
            entries.Clear();
        }

        /// <summary>Get all player netIds on the threat table.</summary>
        public List<uint> GetAllPlayers()
        {
            return new List<uint>(entries.Keys);
        }
    }
}
