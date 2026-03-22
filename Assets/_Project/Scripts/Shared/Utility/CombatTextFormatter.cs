namespace Empire2.Shared.Utility
{
    /// <summary>
    /// Pure C# static class for formatting combat text strings.
    /// Used by server-side combat code to generate ChatMessage text.
    /// No Unity dependency — lives in Shared assembly.
    /// Constitution XIV: Server owns all game text.
    /// </summary>
    public static class CombatTextFormatter
    {
        public static string FormatDamageDealt(string targetName, int amount)
            => $"You hit {targetName} for {amount} damage.";

        public static string FormatDamageTaken(string attackerName, int amount)
            => $"{attackerName} hits YOU for {amount} damage.";

        public static string FormatOtherDamage(string attackerName, string targetName, int amount)
            => $"{attackerName} hits {targetName} for {amount} damage.";

        public static string FormatKill(string targetName)
            => $"{targetName} has been slain!";

        public static string FormatDeath(string entityName, string killerName)
            => $"{entityName} has been slain by {killerName}.";

        public static string FormatMiss(string targetName)
            => $"You try to hit {targetName}, but miss!";

        public static string FormatMissedBy(string attackerName)
            => $"{attackerName} tries to hit YOU, but misses!";
    }
}
