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

            if (FuzzyMatcher.Resolve(Enum.GetNames<T>(), input, out suggestions) is string name)
            {
                value = Enum.Parse<T>(name);
                return true;
            }

            return false;
        }
    }
}
