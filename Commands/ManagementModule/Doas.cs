using SFDGameScriptInterface;

namespace SFD.Scripting.CommandsPlusPlus;

public partial class GameScript : GameScriptInterfaceExtended
{
    public sealed partial class ManagementModule
    {
        private static void Doas(UserMessageCallbackArgs args)
        {
            string[] tokens = [.. ParseHelper.SplitArguments(args.CommandArguments)];
            int uid = args.User?.UserIdentifier ?? -1;

            if (tokens.Length < 2)
            {
                Game.ShowChatMessage("Usage: /doas <user> <command...>", Color.Red, uid);
                return;
            }

            IUser[] users = [.. ParseHelper.ParseUsers(tokens[0], args.User)];

            if (users.Length == 0)
            {
                Game.ShowChatMessage($"User '{tokens[0]}' not found.", Color.Red, uid);
                return;
            }

            if (users.Length > 1)
            {
                Game.ShowChatMessage("Target a single user.", Color.Red, uid);
                return;
            }

            string command = StripFirstArgument(args.CommandArguments);

            if (!command.StartsWith('/'))
                command = "/" + command;

            CommandHandler.Dispatch(new UserMessageCallbackArgs(users[0], command));
        }

        /// <summary>
        /// Removes the first argument from a raw argument string, preserving any
        /// quotes in the remainder.
        /// </summary>
        private static string StripFirstArgument(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;

            int i = 0;

            while (i < input.Length && char.IsWhiteSpace(input[i])) i++;

            bool inQuotes = false;

            while (i < input.Length)
            {
                char c = input[i];

                if (c == '"')
                {
                    inQuotes = !inQuotes;
                    i++;
                }
                else if (!inQuotes && char.IsWhiteSpace(c))
                {
                    while (i < input.Length && char.IsWhiteSpace(input[i])) i++;

                    return input[i..];
                }
                else
                {
                    i++;
                }
            }

            return string.Empty;
        }
    }
}
