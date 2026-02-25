using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NeMeS_OS.Core.Modules;

namespace NeMeS_OS.Host.Modules;

/// <summary>
/// Background service that manages the module lifecycle within the .NET Host.
/// </summary>
public sealed class ModuleHostService : IHostedService
{
    private readonly IModuleLoader _loader;
    private readonly IServiceProvider _services;
    private readonly ILogger<ModuleHostService> _logger;

    public ModuleHostService(IModuleLoader loader, IServiceProvider services, ILogger<ModuleHostService> logger)
    {
        _loader = loader;
        _services = services;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken ct)
    {
        var modulesPath = Path.Combine(AppContext.BaseDirectory, "modules");
        _logger.LogInformation("Discovering modules in: {Path}", modulesPath);

        await _loader.DiscoverAsync(modulesPath, ct);
        await _loader.InitializeAllAsync(_services, ct);
        await _loader.StartAllAsync(ct);

        _logger.LogInformation("{Count} module(s) running", _loader.Modules.Count(m => m.State == ModuleState.Running));
    }

    public async Task StopAsync(CancellationToken ct)
    {
        _logger.LogInformation("Stopping all modules...");
        await _loader.StopAllAsync(ct);
    }
}
