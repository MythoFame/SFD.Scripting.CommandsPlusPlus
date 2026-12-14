using SFDGameScriptInterface;

namespace SFD.Scripting.CommandsPlusPlus;

public partial class GameScript : GameScriptInterfaceExtended
{
    /// <summary>
    /// Helpers for resolving sound names against the
    /// <c>SoundsDatabase</c> catalog, with fuzzy matching.
    /// </summary>
    public static class SoundHelper
    {
        private static readonly string[] _soundNames = [.. typeof(SoundsDatabase)
            .GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
            .Where(f => f.IsLiteral && !f.IsInitOnly && f.FieldType == typeof(string))
            .Select(f => (string)f.GetRawConstantValue())
            .Where(v => !string.IsNullOrEmpty(v))];

        /// <summary>
        /// All known sound names from the sound catalog.
        /// </summary>
        public static string[] GetSoundNames() => _soundNames;

        /// <summary>
        /// Fuzzy-matches a sound name. Returns null when nothing matches
        /// unambiguously; suggestions holds close candidates then.
        /// </summary>
        public static string ResolveSoundName(string input, out string[] suggestions) =>
            FuzzyMatcher.Resolve(_soundNames, input, out suggestions);
    }
}
