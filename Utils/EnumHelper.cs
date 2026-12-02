namespace SFD.Scripting.CommandsPlusPlus;

public partial class GameScript : GameScriptInterfaceExtended
{
    /// <summary>
    /// Helpers for resolving enum values by name, with fuzzy matching.
    /// Exact parsing (including numeric values) is tried first, so every
    /// previously accepted input keeps working.
    /// </summary>
    public static class EnumHelper<T> where T : struct, Enum
    {
        private const int MAX_SUGGESTIONS = 5;

        /// <summary>
        /// Resolves an enum value by exact, prefix or substring name match.
        /// Returns false when nothing matches unambiguously; suggestions
        /// holds close candidate names then.
        /// </summary>
        public static bool TryResolve(string input, out T value, out string[] suggestions)
        {
            suggestions = [];
            value = default;

            if (string.IsNullOrEmpty(input)) return false;

            if (Enum.TryParse(input, true, out T parsed) && Enum.IsDefined(parsed))
            {
                value = parsed;
                return true;
            }

            string[] names = Enum.GetNames<T>();

            string[] starts = [.. names.Where(n => n.StartsWith(input, StringComparison.OrdinalIgnoreCase))];

            if (starts.Length == 1)
            {
                value = Enum.Parse<T>(starts[0]);
                return true;
            }

            string[] matches = starts.Length > 1 ? starts
                : [.. names.Where(n => n.Contains(input, StringComparison.OrdinalIgnoreCase))];

            if (matches.Length == 1)
            {
                value = Enum.Parse<T>(matches[0]);
                return true;
            }

            suggestions = matches;
            return false;
        }

        /// <summary>
        /// Formats suggestions as a "Did you mean ...?" message.
        /// </summary>
        public static string DidYouMean(string[] suggestions) =>
            suggestions.Length <= MAX_SUGGESTIONS
                ? $"Did you mean {string.Join(", ", suggestions)}?"
                : $"Did you mean {string.Join(", ", suggestions.Take(MAX_SUGGESTIONS))} and {suggestions.Length - MAX_SUGGESTIONS} more?";
    }
}
