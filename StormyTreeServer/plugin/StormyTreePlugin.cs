using Impostor.Api.Events.Managers;
using Impostor.Api.Plugins;
using Microsoft.Extensions.Logging;
using StormyTree.Server.Handlers;

namespace StormyTree.Server;

[ImpostorPlugin(
    id: "gg.stormytree.server",
    name: "Stormy & Tree",
    author: "DisneyPixarCodef",
    version: "1.0.0")]
public class StormyTreePlugin : PluginBase
{
    private readonly ILogger<StormyTreePlugin> _logger;
    private readonly IEventManager _eventManager;
    private readonly GameHandler _gameHandler;
    private readonly ChatCommandHandler _chatHandler;
    private readonly List<IDisposable> _registrations = new();

    public StormyTreePlugin(
        ILogger<StormyTreePlugin> logger,
        IEventManager eventManager,
        GameHandler gameHandler,
        ChatCommandHandler chatHandler)
    {
        _logger = logger;
        _eventManager = eventManager;
        _gameHandler = gameHandler;
        _chatHandler = chatHandler;
    }

    public override ValueTask EnableAsync()
    {
        _registrations.Add(_eventManager.RegisterListener(_gameHandler));
        _registrations.Add(_eventManager.RegisterListener(_chatHandler));
        _logger.LogInformation("Stormy & Tree enabled: {Count} game modes, host commands, custom lobby name.", GameModes.All.Count);
        return default;
    }

    public override ValueTask DisableAsync()
    {
        foreach (var registration in _registrations)
        {
            registration.Dispose();
        }

        _registrations.Clear();
        _logger.LogInformation("Stormy & Tree disabled.");
        return default;
    }
}
