using Impostor.Api.Games;
using Impostor.Api.Innersloth;
using Impostor.Api.Innersloth.Customization;
using Impostor.Api.Net;
using Impostor.Api.Net.Inner.Objects;

namespace StormyTree.Server;

/// <summary>
///     Per-lobby state. Stored inside <see cref="IGame.Items" /> so it dies with the lobby.
/// </summary>
public sealed class GameSession
{
    private const string ItemKey = "stormytree.session";

    public GameModeId Mode { get; set; } = GameModeId.Classic;

    public bool Themed { get; set; } = true;

    public string LobbyText { get; set; } = "Stormy and Tree Forever";

    public byte? Sheriff { get; set; }

    public bool SheriffUsedShot { get; set; }

    public byte? Jester { get; set; }

    public byte[] Lovers { get; set; } = Array.Empty<byte>();

    public bool RoundActive { get; set; }

    public DateTimeOffset NextRainbow { get; set; }

    public Dictionary<byte, string> OriginalNames { get; } = new();

    public static GameSession For(IGame game)
    {
        if (game.Items.TryGetValue(ItemKey, out var existing) && existing is GameSession session)
        {
            return session;
        }

        var created = new GameSession();
        game.Items[ItemKey] = created;
        return created;
    }

    public void ResetRound()
    {
        Sheriff = null;
        SheriffUsedShot = false;
        Jester = null;
        Lovers = Array.Empty<byte>();
        RoundActive = false;
        OriginalNames.Clear();
    }
}

public static class GameExtensions
{
    private static readonly ColorType[] Colors = Enum.GetValues<ColorType>();

    public static ColorType RandomColor(Random random) => Colors[random.Next(Colors.Length)];

    public static ColorType? ParseColor(string value)
    {
        return Enum.TryParse<ColorType>(value, ignoreCase: true, out var color) ? color : null;
    }

    public static string ColorNames() => string.Join(", ", Colors.Select(c => c.ToString().ToLowerInvariant()));

    public static IEnumerable<IClientPlayer> Alive(this IGame game)
    {
        return game.Players.Where(p => p.Character?.PlayerInfo is { IsDead: false });
    }

    /// <summary>
    ///     Resolves a player from a command argument: either the number from /players or a (partial) name.
    /// </summary>
    public static IClientPlayer? Resolve(this IGame game, string argument)
    {
        var players = game.Players.Where(p => p.Character != null).ToList();

        if (int.TryParse(argument, out var index) && index >= 1 && index <= players.Count)
        {
            return players[index - 1];
        }

        return players.FirstOrDefault(p => Name(p).Equals(argument, StringComparison.OrdinalIgnoreCase))
               ?? players.FirstOrDefault(p => Name(p).StartsWith(argument, StringComparison.OrdinalIgnoreCase));
    }

    public static string Name(this IClientPlayer player)
    {
        return player.Character?.PlayerInfo.PlayerName ?? player.Client.Name;
    }

    public static IInnerPlayerControl? Announcer(this IGame game)
    {
        return game.Host?.Character ?? game.Players.FirstOrDefault(p => p.Character != null)?.Character;
    }

    public static async ValueTask AnnounceAsync(this IGame game, string message)
    {
        var announcer = game.Announcer();
        if (announcer != null)
        {
            await announcer.SendChatAsync(message);
        }
    }

    public static async ValueTask ReplyAsync(this IGame game, IClientPlayer to, string message)
    {
        var announcer = game.Announcer();
        if (announcer != null && to.Character != null)
        {
            await announcer.SendChatToPlayerAsync(message, to.Character);
        }
    }
}
