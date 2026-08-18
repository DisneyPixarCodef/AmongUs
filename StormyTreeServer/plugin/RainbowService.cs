using Impostor.Api.Games.Managers;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace StormyTree.Server;

/// <summary>
///     Drives the Rainbow mode: every few seconds everyone in a rainbow lobby gets a new colour.
/// </summary>
public sealed class RainbowService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(6);

    private readonly IGameManager _gameManager;
    private readonly ILogger<RainbowService> _logger;
    private readonly Random _random = new();

    public RainbowService(IGameManager gameManager, ILogger<RainbowService> logger)
    {
        _gameManager = gameManager;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                foreach (var game in _gameManager.Games)
                {
                    var session = GameSession.For(game);
                    if (session.Mode != GameModeId.Rainbow)
                    {
                        continue;
                    }

                    foreach (var player in game.Players.Where(p => p.Character != null))
                    {
                        await player.Character!.SetColorAsync(GameExtensions.RandomColor(_random));
                    }
                }
            }
            catch (Exception exception)
            {
                _logger.LogWarning(exception, "Rainbow tick failed.");
            }
        }
    }
}
