using System.Collections.ObjectModel;

namespace StormyTree.Server;

public enum GameModeId
{
    Classic,
    Sheriff,
    Jester,
    Lovers,
    TaskRace,
    Anonymous,
    Rainbow,
}

public sealed record GameModeInfo(GameModeId Id, string Key, string Name, string Description);

public static class GameModes
{
    public static readonly ReadOnlyCollection<GameModeInfo> All = new(new List<GameModeInfo>
    {
        new(GameModeId.Classic, "classic", "Classic", "Vanilla Among Us, no extra rules."),
        new(GameModeId.Sheriff, "sheriff", "Sheriff", "One crewmate gets a gun. In a meeting type /shoot <name>: impostor dies, crewmate misfire kills the sheriff."),
        new(GameModeId.Jester, "jester", "Jester", "One player secretly wins if they get voted out."),
        new(GameModeId.Lovers, "lovers", "Lovers", "Two players are linked; if one dies the other dies too."),
        new(GameModeId.TaskRace, "taskrace", "Task Race", "First crewmate to finish all tasks wins the round for the crew."),
        new(GameModeId.Anonymous, "anonymous", "Anonymous", "Everyone is renamed and recoloured at game start - nobody knows who is who."),
        new(GameModeId.Rainbow, "rainbow", "Rainbow", "Everyone's colour reshuffles every few seconds."),
    });

    public static GameModeInfo? Find(string key)
    {
        return All.FirstOrDefault(m => string.Equals(m.Key, key, StringComparison.OrdinalIgnoreCase));
    }

    public static GameModeInfo Get(GameModeId id) => All.First(m => m.Id == id);
}
