using SFDGameScriptInterface;

namespace SFD.Scripting.CommandsPlusPlus;

public partial class GameScript : GameScriptInterfaceExtended
{
    public sealed partial class FunModule
    {
        private static readonly string[] _botSecondaryColors =
        [
            "ClothingLightGray",
            "ClothingLightPink",
            "ClothingLightRed",
            "ClothingLightOrange",
            "ClothingLightYellow",
            "ClothingLightGreen",
            "ClothingLightCyan",
            "ClothingLightBlue",
            "ClothingLightPurple",
            "ClothingLightBrown",
        ];

        private static void Bot(UserMessageCallbackArgs args)
        {
            string[] tokens = [.. ParseHelper.SplitArguments(args.CommandArguments)];
            int uid = args.User?.UserIdentifier ?? -1;

            if (tokens.Length > 3)
            {
                Game.ShowChatMessage("Usage: /bot [team] [ai] [name]", Color.Red, uid);
                return;
            }

            PlayerTeam team = PlayerTeam.Independent;

            if (tokens.Length >= 1)
            {
                if (!Enum.TryParse(tokens[0], true, out team) || !Enum.IsDefined(team))
                {
                    Game.ShowChatMessage("Invalid team. Use independent (or 0) or team 1-8.", Color.Red, uid);
                    return;
                }
            }

            PredefinedAIType ai = PredefinedAIType.BotA;

            if (tokens.Length >= 2)
            {
                if (!EnumHelper<PredefinedAIType>.TryResolve(tokens[1], out ai, out string[] suggestions))
                {
                    Game.ShowChatMessage($"Unknown AI type '{tokens[1]}'.", Color.Red, uid);

                    if (suggestions.Length > 0)
                        Game.ShowChatMessage(EnumHelper<PredefinedAIType>.DidYouMean(suggestions), Color.Red, uid);

                    return;
                }
            }

            string name = tokens.Length >= 3 ? tokens[2] : $"ROBOT-{_random.Next(1000, 10000)}K";

            IPlayer bot = Game.CreatePlayer(PathGridHelper.GetRandomSpawnPosition(_random));

            bot.SetBotBehavior(new(true, ai));
            bot.SetTeam(team);
            bot.SetProfile(new()
            {
                Skin = new IProfileClothingItem("MechSkin", "ClothingLightGray",
                    _botSecondaryColors[_random.Next(_botSecondaryColors.Length)]),
            });

            bot.SetBotName(name);
            bot.SetHitEffect(PlayerHitEffect.Metal);

            EffectsWrapper.PlayTraceSpawner(bot, EffectName.Electric, 1);

            Game.ShowChatMessage($"Spawned bot '{name}' (team {team}, AI {ai}).", Color.Green, uid);
        }
    }
}
