using Impostor.Api.Events;
using Impostor.Api.Events.Player;
using Impostor.Api.Games;
using Impostor.Api.Innersloth;
using Impostor.Api.Innersloth.Customization;
using Impostor.Api.Net;
using Microsoft.Extensions.Logging;

namespace StormyTree.Server.Handlers;

public sealed class ChatCommandHandler : IEventListener
{
    private readonly ILogger<ChatCommandHandler> _logger;
    private readonly Random _random = new();

    public ChatCommandHandler(ILogger<ChatCommandHandler> logger)
    {
        _logger = logger;
    }

    [EventListener]
    public async ValueTask OnChat(IPlayerChatEvent e)
    {
        var message = e.Message.Trim();
        if (!message.StartsWith('/'))
        {
            return;
        }

        // Commands are swallowed so the lobby does not see them.
        e.SendToAllPlayers = false;

        var parts = message[1..].Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
        {
            return;
        }

        var command = parts[0].ToLowerInvariant();
        var args = parts.Skip(1).ToArray();
        var game = e.Game;
        var session = GameSession.For(game);
        var isHost = e.ClientPlayer.IsHost;

        switch (command)
        {
            case "help":
                await SendHelpAsync(game, e.ClientPlayer, isHost);
                return;

            case "modes":
                foreach (var mode in GameModes.All)
                {
                    await game.ReplyAsync(e.ClientPlayer, $"/{mode.Key} - {mode.Name}: {mode.Description}");
                }

                return;

            case "players":
            {
                var index = 1;
                foreach (var player in game.Players.Where(p => p.Character != null))
                {
                    await game.ReplyAsync(e.ClientPlayer, $"{index++}. {player.Name()} ({player.Character!.PlayerInfo.CurrentOutfit.Color})");
                }

                return;
            }

            case "shoot":
                await ShootAsync(game, session, e.ClientPlayer, args);
                return;
        }

        if (!isHost)
        {
            await game.ReplyAsync(e.ClientPlayer, "Only the host can use that command.");
            return;
        }

        switch (command)
        {
            case "mode":
            {
                var mode = args.Length > 0 ? GameModes.Find(args[0]) : null;
                if (mode == null)
                {
                    await game.ReplyAsync(e.ClientPlayer, "Usage: /mode <" + string.Join('|', GameModes.All.Select(m => m.Key)) + ">");
                    return;
                }

                session.Mode = mode.Id;
                await game.AnnounceAsync($"Mode set to {mode.Name}: {mode.Description}");
                _logger.LogInformation("Game {Code} switched to mode {Mode}.", game.Code.Code, mode.Id);
                return;
            }

            case "color":
            {
                if (args.Length < 2)
                {
                    await game.ReplyAsync(e.ClientPlayer, "Usage: /color <player|number> <colour>. Colours: " + GameExtensions.ColorNames());
                    return;
                }

                var target = game.Resolve(args[0]);
                var color = GameExtensions.ParseColor(args[1]);
                if (target?.Character == null || color == null)
                {
                    await game.ReplyAsync(e.ClientPlayer, "Unknown player or colour.");
                    return;
                }

                await target.Character.SetColorAsync(color.Value);
                return;
            }

            case "colorall":
            {
                var color = args.Length > 0 ? GameExtensions.ParseColor(args[0]) : null;
                if (color == null)
                {
                    await game.ReplyAsync(e.ClientPlayer, "Usage: /colorall <colour>. Colours: " + GameExtensions.ColorNames());
                    return;
                }

                foreach (var player in game.Players.Where(p => p.Character != null))
                {
                    await player.Character!.SetColorAsync(color.Value);
                }

                return;
            }

            case "shuffle":
            {
                foreach (var player in game.Players.Where(p => p.Character != null))
                {
                    await player.Character!.SetColorAsync(GameExtensions.RandomColor(_random));
                }

                return;
            }

            case "kick":
            case "ban":
            {
                if (args.Length == 0)
                {
                    await game.ReplyAsync(e.ClientPlayer, $"Usage: /{command} <player|number>");
                    return;
                }

                var target = game.Resolve(args[0]);
                if (target == null || target.IsHost)
                {
                    await game.ReplyAsync(e.ClientPlayer, "Unknown player (and the host cannot be kicked).");
                    return;
                }

                var name = target.Name();
                if (command == "ban")
                {
                    await target.BanAsync();
                }
                else
                {
                    await target.KickAsync();
                }

                await game.AnnounceAsync($"{name} was {command}ned by the host.");
                return;
            }

            case "theme":
            {
                session.Themed = args.Length == 0 || !args[0].Equals("off", StringComparison.OrdinalIgnoreCase);
                game.DisplayName = session.Themed ? $"<3 {session.LobbyText} <3" : null;
                await game.AnnounceAsync(session.Themed
                    ? $"<3 {session.LobbyText} <3"
                    : "Lobby theme off - plain lobby.");
                return;
            }

            case "lobby":
            {
                if (args.Length == 0)
                {
                    await game.ReplyAsync(e.ClientPlayer, "Usage: /lobby <text shown in the lobby list>");
                    return;
                }

                session.LobbyText = string.Join(' ', args);
                session.Themed = true;
                game.DisplayName = $"<3 {session.LobbyText} <3";
                await game.AnnounceAsync($"<3 {session.LobbyText} <3");
                return;
            }

            case "hearts":
            {
                await game.AnnounceAsync(string.Concat(Enumerable.Repeat("<3 ", 10)).Trim());
                return;
            }

            default:
                await game.ReplyAsync(e.ClientPlayer, $"Unknown command /{command}. Try /help.");
                return;
        }
    }

    private async ValueTask ShootAsync(IGame game, GameSession session, IClientPlayer shooter, string[] args)
    {
        if (session.Mode != GameModeId.Sheriff || shooter.Character == null || session.Sheriff != shooter.Character.PlayerId)
        {
            await game.ReplyAsync(shooter, "You do not have a gun.");
            return;
        }

        if (session.SheriffUsedShot)
        {
            await game.ReplyAsync(shooter, "Your gun is empty.");
            return;
        }

        var target = args.Length > 0 ? game.Resolve(args[0]) : null;
        if (target?.Character == null || target.Character.PlayerInfo.IsDead)
        {
            await game.ReplyAsync(shooter, "Usage: /shoot <player|number> (must be alive).");
            return;
        }

        session.SheriffUsedShot = true;

        if (target.Character.PlayerInfo.IsImpostor)
        {
            await target.Character.ForceExileAsync();
            await game.AnnounceAsync($"The sheriff shot {target.Name()} - impostor down!");
        }
        else
        {
            await shooter.Character.ForceExileAsync();
            await game.AnnounceAsync($"The sheriff missed and died. {target.Name()} was innocent.");
        }
    }

    private static async ValueTask SendHelpAsync(IGame game, IClientPlayer player, bool isHost)
    {
        await game.ReplyAsync(player, "/modes /players /shoot <player> - everyone");
        if (isHost)
        {
            await game.ReplyAsync(player, "/mode <name> /color <player> <colour> /colorall <colour> /shuffle");
            await game.ReplyAsync(player, "/kick <player> /ban <player> /theme [off] /lobby <text> /hearts");
        }
    }
}
