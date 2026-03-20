using System.Collections.Generic;

namespace Empire2.Shared.Utility
{
    /// <summary>
    /// Pure C# cooldown tracker. No Unity dependency. Fully testable.
    /// Tracks per-ability cooldowns by index.
    /// </summary>
    public class CooldownTracker
    {
        private readonly Dictionary<int, float> cooldowns = new();

        // Reusable lists to avoid per-tick allocations
        private readonly List<int> tickKeys = new();
        private readonly List<int> tickExpired = new();

        public void StartCooldown(int abilityIndex, float duration)
        {
            cooldowns[abilityIndex] = duration;
        }

        public void Tick(float deltaTime)
        {
            if (cooldowns.Count == 0) return;

            tickKeys.Clear();
            tickKeys.AddRange(cooldowns.Keys);
            tickExpired.Clear();

            foreach (var key in tickKeys)
            {
                cooldowns[key] -= deltaTime;
                if (cooldowns[key] <= 0f)
                    tickExpired.Add(key);
            }
            foreach (var key in tickExpired)
                cooldowns.Remove(key);
        }

        public bool IsOnCooldown(int abilityIndex)
        {
            return cooldowns.ContainsKey(abilityIndex) && cooldowns[abilityIndex] > 0f;
        }

        public float GetRemaining(int abilityIndex)
        {
            return cooldowns.TryGetValue(abilityIndex, out var remaining) ? remaining : 0f;
        }

        public void Reset()
        {
            cooldowns.Clear();
        }
    }
}
