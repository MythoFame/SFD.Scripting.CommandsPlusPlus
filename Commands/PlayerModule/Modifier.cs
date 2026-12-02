using SFDGameScriptInterface;

namespace SFD.Scripting.CommandsPlusPlus;

public partial class GameScript : GameScriptInterfaceExtended
{
    public sealed partial class PlayerModule
    {
        private static void Modifier(UserMessageCallbackArgs args)
        {
            string[] tokens = [.. ParseHelper.SplitArguments(args.CommandArguments)];
            int uid = args.User?.UserIdentifier ?? -1;

            if (tokens.Length != 3)
            {
                Game.ShowChatMessage("Usage: /modifier <player> <modifier> <value>", Color.Red, uid);
                return;
            }

            string modifierName = ModifierHelper.ResolveModifier(tokens[1], out string[] suggestions);

            if (modifierName == null)
            {
                Game.ShowChatMessage($"Unknown modifier '{tokens[1]}'.", Color.Red, uid);

                if (suggestions.Length > 0)
                    Game.ShowChatMessage(ModifierHelper.DidYouMean(suggestions), Color.Red, uid);

                return;
            }

            var field = typeof(PlayerModifiers).GetField(modifierName);

            object value;

            if (field.FieldType == typeof(int))
            {
                if (!int.TryParse(tokens[2], out int intValue))
                {
                    Game.ShowChatMessage($"Invalid value '{tokens[2]}'.", Color.Red, uid);
                    return;
                }

                value = intValue;
            }
            else if (field.FieldType == typeof(float))
            {
                if (!float.TryParse(tokens[2], out float floatValue))
                {
                    Game.ShowChatMessage($"Invalid value '{tokens[2]}'.", Color.Red, uid);
                    return;
                }

                value = floatValue;
            }
            else
            {
                Game.ShowChatMessage($"Modifier '{field.Name}' has unsupported type '{field.FieldType.Name}'.", Color.Red, uid);
                return;
            }

            IPlayer[] players = [.. ParseHelper.ParsePlayers(tokens[0], args.User)];

            if (players.Length == 0)
            {
                Game.ShowChatMessage($"Player '{tokens[0]}' not found.", Color.Red, uid);
                return;
            }

            int affected = 0;

            foreach (IPlayer player in players)
            {
                if (player == null || player.IsRemoved) continue;

                PlayerModifiers modifiers = player.GetModifiers();
                field.SetValue(modifiers, value);
                player.SetModifiers(modifiers);
                affected++;
            }

            if (affected == 0) return;

            Game.ShowChatMessage($"Set {field.Name} to {tokens[2]} for {affected} player(s).", Color.Green, uid);
        }
    }
}
