using SFDGameScriptInterface;

namespace SFD.Scripting.CommandsPlusPlus;

public partial class GameScript : GameScriptInterfaceExtended
{
    public sealed partial class PlayerModule
    {
        private static void ActionCommand(UserMessageCallbackArgs args)
        {
            string[] tokens = [.. ParseHelper.SplitArguments(args.CommandArguments)];
            int uid = args.User?.UserIdentifier ?? -1;

            if (tokens.Length != 2)
            {
                Game.ShowChatMessage("Usage: /action <player> <action>", Color.Red, uid);
                return;
            }

            if (!EnumHelper<PlayerCommandType>.TryResolve(tokens[1], out PlayerCommandType action, out string[] suggestions))
            {
                Game.ShowChatMessage($"Unknown action '{tokens[1]}'.", Color.Red, uid);

                if (suggestions.Length > 0)
                    Game.ShowChatMessage(EnumHelper<PlayerCommandType>.DidYouMean(suggestions), Color.Red, uid);

                return;
            }

            IPlayer[] players = [.. ParseHelper.ParsePlayers(tokens[0], args.User)];

            if (players.Length == 0)
            {
                Game.ShowChatMessage($"Player '{tokens[0]}' not found.", Color.Red, uid);
                return;
            }

            int affected = 0;
            int skipped = 0;

            foreach (IPlayer player in players)
            {
                if (player == null || player.IsRemoved) continue;

                if (player.IsInputEnabled)
                {
                    skipped++;
                    continue;
                }

                player.AddCommand(new PlayerCommand(action));
                affected++;
            }

            if (affected > 0)
            {
                Game.ShowChatMessage($"Queued {action} for {affected} player(s).", Color.Green, uid);
            }

            if (skipped > 0)
            {
                Game.ShowChatMessage($"{skipped} player(s) must have their input disabled.", Color.Yellow, uid);
            }
        }
    }
}
