using Impostor.Api.Plugins;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StormyTree.Server.Handlers;

namespace StormyTree.Server;

public class StormyTreeStartup : IPluginStartup
{
    public void ConfigureHost(IHostBuilder host)
    {
    }

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton<GameHandler>();
        services.AddSingleton<ChatCommandHandler>();
        services.AddHostedService<RainbowService>();
    }
}
