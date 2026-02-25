namespace NeMeS_OS.Core.Modules;

/// <summary>
/// Contract that every NeMeS_OS module must implement.
/// </summary>
public interface IModule
{
    /// <summary>Unique identifier for this module.</summary>
    string Id { get; }

    /// <summary>Human-readable name.</summary>
    string Name { get; }

    /// <summary>Semantic version string.</summary>
    string Version { get; }

    /// <summary>IDs of modules this module depends on (loaded first).</summary>
    IReadOnlyList<string> Dependencies => [];

    /// <summary>Called once when the module is loaded. Register services here.</summary>
    Task InitializeAsync(IServiceProvider services, CancellationToken ct = default);

    /// <summary>Called when the host is starting. Begin background work here.</summary>
    Task StartAsync(CancellationToken ct = default);

    /// <summary>Called when the host is shutting down. Clean up resources.</summary>
    Task StopAsync(CancellationToken ct = default);
}
