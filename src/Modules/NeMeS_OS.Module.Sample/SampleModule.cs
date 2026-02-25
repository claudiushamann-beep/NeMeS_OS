using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NeMeS_OS.Core.Events;
using NeMeS_OS.Core.Modules;

namespace NeMeS_OS.Module.Sample;

public sealed class SampleModule : IModule
{
    public string Id => "sample";
    public string Name => "Sample Module";
    public string Version => "1.0.0";

    private ILogger? _logger;
    private IDisposable? _subscription;

    public Task InitializeAsync(IServiceProvider services, CancellationToken ct = default)
    {
        _logger = services.GetRequiredService<ILoggerFactory>().CreateLogger<SampleModule>();
        var eventBus = services.GetRequiredService<IEventBus>();

        _subscription = eventBus.Subscribe<SampleEvent>(async (evt, c) =>
        {
            _logger.LogInformation("Received SampleEvent: {Message}", evt.Message);
            await Task.CompletedTask;
        });

        _logger.LogInformation("SampleModule initialized");
        return Task.CompletedTask;
    }

    public async Task StartAsync(CancellationToken ct = default)
    {
        _logger?.LogInformation("SampleModule started");

        // Publish a test event
        // In a real module, events would be published in response to actual work
        await Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken ct = default)
    {
        _subscription?.Dispose();
        _logger?.LogInformation("SampleModule stopped");
        return Task.CompletedTask;
    }
}

public sealed record SampleEvent(string Message) : EventBase;
