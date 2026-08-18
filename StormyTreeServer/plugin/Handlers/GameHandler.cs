using Impostor.Api.Events;
using Impostor.Api.Events.Player;
using Impostor.Api.Games;
using Impostor.Api.Innersloth;
using Impostor.Api.Innersloth.Customization;
using Impostor.Api.Net;
using Microsoft.Extensions.Logging;

namespace StormyTree.Server.Handlers;

public sealed class GameHandler : IEventListener
{
    private readonly ILogger<GameHandler> _logger;
    private readonly Random _random = new();

    public GameHandler(ILogger<GameHandler> logger)
    {
        _logger = logger;
    }

    [EventListener]
    public void OnGameCreated(IGameCreatedEvent e)
    {
        var session = GameSession.For(e.Game);
        ApplyLobbyName(e.Game, session);
    }

    [EventListener]
    public async ValueTask OnPlayerJoined(IGamePlayerJoinedEvent e)
    {
        var session = GameSession.For(e.Game);
        ApplyLobbyName(e.Game, session);

        // The lobby greeting is chat, so it only shows once the joiner can read chat.
        await Task.Delay(TimeSpan.FromSeconds(3));

        if (!e.Game.Players.Contains(e.Player))
        {
            return;
        }

        var mode = GameModes.Get(session.Mode);
        var greeting = session.Themed
            ? $"<3 {session.LobbyText} <3 | mode: {mode.Name} | /help for commands"
            : $"Mode: {mode.Name} | /help for commands";

        await e.Game.ReplyAsync(e.Player, greeting);
    }

    [EventListener]
    public async ValueTask OnGameStarted(IGameStartedEvent e)
    {
        var session = GameSession.For(e.Game);
        session.ResetRound();
        session.RoundActive = true;
        session.NextRainbow = DateTimeOffset.UtcNow;

        var alive = e.Game.Alive().Where(p => p.Character != null).ToList();
        var crew = alive.Where(p => p.Character!.PlayerInfo.IsImpostor == false).ToList();

        switch (session.Mode)
        {
            case GameModeId.Sheriff when crew.Count > 0:
            {
                var sheriff = crew[_random.Next(crew.Count)];
                session.Sheriff = sheriff.Character!.PlayerId;
                await e.Game.ReplyAsync(sheriff, "You are the SHERIFF. In a meeting type /shoot <name>. Wrong target = you die.");
                break;
            }

            case GameModeId.Jester when alive.Count > 0:
            {
                var jester = alive[_random.Next(alive.Count)];
                session.Jester = jester.Character!.PlayerId;
                await e.Game.ReplyAsync(jester, "You are the JESTER. You win if the crew votes you out.");
                break;
            }

            case GameModeId.Lovers when alive.Count >= 2:
            {
                var shuffled = alive.OrderBy(_ => _random.Next()).Take(2).ToList();
                session.Lovers = shuffled.Select(p => p.Character!.PlayerId).ToArray();
                foreach (var lover in shuffled)
                {
                    var other = shuffled.First(p => p != lover);
                    await e.Game.ReplyAsync(lover, $"You are in LOVE with {other.Name()}. If one of you dies, so does the other.");
                }

                break;
            }

            case GameModeId.Anonymous:
            {
                var index = 1;
                foreach (var player in alive)
                {
                    session.OriginalNames[player.Character!.PlayerId] = player.Name();
                    await player.Character.SetNameAsync($"Player {index++}");
                    await player.Character.SetColorAsync(GameExtensions.RandomColor(_random));
                }

                break;
            }
        }

        _logger.LogInformation("Game {Code} started in mode {Mode}.", e.Game.Code.Code, session.Mode);
    }

    [EventListener]
    public async ValueTask OnGameEnded(IGameEndedEvent e)
    {
        var session = GameSession.For(e.Game);

        foreach (var (playerId, name) in session.OriginalNames)
        {
            var player = e.Game.Players.FirstOrDefault(p => p.Character?.PlayerId == playerId);
            if (player?.Character != null)
            {
                await player.Character.SetNameAsync(name);
            }
        }

        session.ResetRound();
    }

    [EventListener]
    public async ValueTask OnMurder(IPlayerMurderEvent e)
    {
        var session = GameSession.For(e.Game);
        await KillLoverAsync(e.Game, session, e.Victim.PlayerId);
    }

    [EventListener]
    public async ValueTask OnExile(IPlayerExileEvent e)
    {
        var session = GameSession.For(e.Game);
        var exiledId = e.PlayerControl.PlayerId;

        if (session.Jester == exiledId)
        {
            await e.Game.AnnounceAsync($"The JESTER {e.ClientPlayer.Name()} was voted out and WINS!");
            session.Jester = null;
        }

        await KillLoverAsync(e.Game, session, exiledId);
    }

    [EventListener]
    public async ValueTask OnTaskCompleted(IPlayerCompletedTaskEvent e)
    {
        var session = GameSession.For(e.Game);
        if (session.Mode != GameModeId.TaskRace || !session.RoundActive)
        {
            return;
        }

        var info = e.PlayerControl.PlayerInfo;
        if (info.Tasks.Any(t => !t.Complete))
        {
            return;
        }

        session.RoundActive = false;
        await e.Game.AnnounceAsync($"{e.ClientPlayer.Name()} finished every task first and wins the TASK RACE!");

        foreach (var impostor in e.Game.Alive().Where(p => p.Character?.PlayerInfo.IsImpostor == true))
        {
            await impostor.Character!.ForceExileAsync();
        }
    }

    private static async ValueTask KillLoverAsync(IGame game, GameSession session, byte deadPlayerId)
    {
        if (session.Mode != GameModeId.Lovers || !session.Lovers.Contains(deadPlayerId))
        {
            return;
        }

        var partnerId = session.Lovers.First(id => id != deadPlayerId);
        var partner = game.Players.FirstOrDefault(p => p.Character?.PlayerId == partnerId);
        if (partner?.Character == null || partner.Character.PlayerInfo.IsDead)
        {
            return;
        }

        await partner.Character.ForceExileAsync();
        await game.AnnounceAsync($"{partner.Name()} died of a broken heart <3");
        session.Lovers = Array.Empty<byte>();
    }

    private static void ApplyLobbyName(IGame game, GameSession session)
    {
        game.DisplayName = session.Themed
            ? $"<3 {session.LobbyText} <3"
            : null;
    }
}
