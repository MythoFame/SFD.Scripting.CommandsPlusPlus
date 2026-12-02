using SFDGameScriptInterface;

namespace SFD.Scripting.CommandsPlusPlus;

public partial class GameScript : GameScriptInterfaceExtended
{
    /// <summary>
    /// Helpers for resolving player modifier names against the
    /// <c>PlayerModifiers</c> fields, with fuzzy matching.
    /// </summary>
    public static class ModifierHelper
    {
        private const int MAX_SUGGESTIONS = 5;

        private static readonly string[] _fieldNames = [.. typeof(PlayerModifiers)
            .GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)
            .Select(f => f.Name)];

        /// <summary>
        /// All known modifier field names.
        /// </summary>
        public static string[] GetModifierNames() => _fieldNames;

        /// <summary>
        /// Fuzzy-matches a modifier field name. Returns null when nothing
        /// matches unambiguously; suggestions holds close candidates then.
        /// </summary>
        public static string ResolveModifier(string input, out string[] suggestions) =>
            Resolve(_fieldNames, input, out suggestions);

        private static string Resolve(string[] candidates, string input, out string[] suggestions)
        {
            suggestions = [];

            if (candidates == null || candidates.Length == 0 || string.IsNullOrEmpty(input))
                return null;

            string exact = candidates.FirstOrDefault(c => string.Equals(c, input, StringComparison.OrdinalIgnoreCase));

            if (exact != null) return exact;

            string[] starts = [.. candidates.Where(c => c.StartsWith(input, StringComparison.OrdinalIgnoreCase))];

            if (starts.Length == 1) return starts[0];

            string[] matches = starts.Length > 1 ? starts
                : [.. candidates.Where(c => c.Contains(input, StringComparison.OrdinalIgnoreCase))];

            if (matches.Length == 1) return matches[0];

            suggestions = matches;
            return null;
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
