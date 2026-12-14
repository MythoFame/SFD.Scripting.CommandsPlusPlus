using SFDGameScriptInterface;

namespace SFD.Scripting.CommandsPlusPlus;

public partial class GameScript : GameScriptInterfaceExtended
{
    /// <summary>
    /// Helpers for resolving clothing item names and color packages against
    /// the game's catalogs, with fuzzy matching.
    /// </summary>
    public static class ClothingHelper
    {
        /// <summary>
        /// Valid item names for a profile slot and gender.
        /// </summary>
        public static string[] GetSlotItemNames(string slot, Gender gender) => slot switch
        {
            "Skin" => Game.GetClothingItemNamesSkin(gender),
            "ChestUnder" => Game.GetClothingItemNamesChestUnder(gender),
            "Legs" => Game.GetClothingItemNamesLegs(gender),
            "Waist" => Game.GetClothingItemNamesWaist(gender),
            "Feet" => Game.GetClothingItemNamesFeet(gender),
            "ChestOver" => Game.GetClothingItemNamesChestOver(gender),
            "Accessory" => Game.GetClothingItemNamesAccessory(gender),
            "Hands" => Game.GetClothingItemNamesHands(gender),
            "Head" => Game.GetClothingItemNamesHead(gender),
            _ => [],
        };

        /// <summary>
        /// Fuzzy-matches an item name for a slot and gender. Returns null when
        /// nothing matches unambiguously; suggestions holds close candidates then.
        /// </summary>
        public static string ResolveItemName(string slot, Gender gender, string input, out string[] suggestions) =>
            FuzzyMatcher.Resolve(GetSlotItemNames(slot, gender), input, out suggestions);

        /// <summary>
        /// Color packages for an item's palette channel. Secondary selects the
        /// secondary list, otherwise the primary list.
        /// </summary>
        public static string[] GetColorPackages(string itemName, bool secondary)
        {
            string paletteName = Game.GetClothingItemColorPaletteName(itemName);

            if (string.IsNullOrEmpty(paletteName)) return [];

            ColorPalette palette = Game.GetColorPalette(paletteName);

            if (palette == null) return [];

            string[] packages = secondary ? palette.SecondaryColorPackages : palette.PrimaryColorPackages;

            return packages ?? [];
        }

        /// <summary>
        /// Fuzzy-matches a color package name. Returns null when nothing matches
        /// unambiguously; suggestions holds close candidates then.
        /// </summary>
        public static string ResolveColorPackage(string[] packages, string input, out string[] suggestions) =>
            FuzzyMatcher.Resolve(packages, input, out suggestions);
    }
}
