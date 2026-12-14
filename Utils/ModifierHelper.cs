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
            FuzzyMatcher.Resolve(_fieldNames, input, out suggestions);
    }
}
