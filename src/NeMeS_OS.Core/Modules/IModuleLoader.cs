namespace NeMeS_OS.Core.Modules;

/// <summary>
/// Discovers and manages the lifecycle of modules.
/// </summary>
public interface IModuleLoader
{
    /// <summary>All currently known modules.</summary>
    IReadOnlyList<ModuleInfo> Modules { get; }

    /// <summary>Load modules from the given directory.</summary>
    Task DiscoverAsync(string modulesPath, CancellationToken ct = default);

    /// <summary>Initialize all discovered modules in dependency order.</summary>
    Task InitializeAllAsync(IServiceProvider services, CancellationToken ct = default);

    /// <summary>Start all initialized modules.</summary>
    Task StartAllAsync(CancellationToken ct = default);

    /// <summary>Stop all running modules in reverse order.</summary>
    Task StopAllAsync(CancellationToken ct = default);

    /// <summary>Get a loaded module by its ID.</summary>
    IModule? GetModule(string moduleId);
}
