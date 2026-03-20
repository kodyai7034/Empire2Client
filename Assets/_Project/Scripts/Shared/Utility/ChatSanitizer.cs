using System.Text.RegularExpressions;

namespace Empire2.Shared.Utility
{
    /// <summary>
    /// Sanitizes chat messages. Pure C#, no Unity dependency, fully testable.
    /// Strips rich text tags and enforces length limits.
    /// </summary>
    public static class ChatSanitizer
    {
        public const int MaxMessageLength = 512;

        private static readonly Regex RichTextRegex = new Regex(
            @"<\/?[a-zA-Z][^>]*>",
            RegexOptions.Compiled);

        /// <summary>
        /// Sanitize a chat message: strip rich text tags, trim whitespace, enforce max length.
        /// Returns null if the message is empty after sanitization.
        /// </summary>
        public static string Sanitize(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return null;

            // Strip Unity rich text tags (<color>, <size>, <b>, etc.)
            string clean = RichTextRegex.Replace(message, string.Empty);

            // Trim and enforce length
            clean = clean.Trim();
            if (clean.Length > MaxMessageLength)
                clean = clean.Substring(0, MaxMessageLength);

            return clean.Length == 0 ? null : clean;
        }
    }
}
