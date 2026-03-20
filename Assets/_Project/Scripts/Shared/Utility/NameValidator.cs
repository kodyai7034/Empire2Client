using System.Text.RegularExpressions;

namespace Empire2.Shared.Utility
{
    /// <summary>
    /// Validates character names. Pure C#, no Unity dependency, fully testable.
    /// Restricts to alphabetic characters only (EQ-standard).
    /// </summary>
    public static class NameValidator
    {
        public const int MinLength = 3;
        public const int MaxLength = 20;

        private static readonly Regex ValidNameRegex = new Regex(
            @"^[a-zA-Z]+$",
            RegexOptions.Compiled);

        /// <summary>
        /// Validate a character name. Returns null if valid, or an error message if invalid.
        /// </summary>
        public static string Validate(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "Name is required.";

            name = name.Trim();

            if (name.Length < MinLength || name.Length > MaxLength)
                return $"Name must be {MinLength}-{MaxLength} characters.";

            if (!ValidNameRegex.IsMatch(name))
                return "Name must contain only letters (A-Z).";

            return null;
        }

        /// <summary>
        /// Format a name: capitalize first letter, lowercase rest.
        /// </summary>
        public static string Format(string name)
        {
            if (string.IsNullOrEmpty(name) || name.Length < 1) return name;
            return char.ToUpper(name[0]) + name.Substring(1).ToLower();
        }
    }
}
