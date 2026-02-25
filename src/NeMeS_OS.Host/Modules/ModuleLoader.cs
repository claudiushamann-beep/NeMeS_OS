using System.Reflection;
using System.Runtime.Loader;
using Microsoft.Extensions.Logging;
using NeMeS_OS.Core.Modules;

namespace NeMeS_OS.Host.Modules;

public sealed class ModuleLoader : IModuleLoader
{
    private readonly ILogger<ModuleLoader> _logger;
    private readonly List<LoadedModule> _modules = [];

    public IReadOnlyList<ModuleInfo> Modules =>
        _modules.Select(m => m.Info).ToList();

    public ModuleLoader(ILogger<ModuleLoader> logger)
    {
        _logger = logger;
    }

    public Task DiscoverAsync(string modulesPath, CancellationToken ct = default)
    {
        if (!Directory.Exists(modulesPath))
        {
            _logger.LogWarning("Modules directory not found: {Path}", modulesPath);
            return Task.CompletedTask;
        }

        var dlls = Directory.GetFiles(modulesPath, "NeMeS_OS.Module.*.dll", SearchOption.AllDirectories);

        foreach (var dll in dlls)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                var context = new AssemblyLoadContext(Path.GetFileNameWithoutExtension(dll), isCollectible: true);
                var assembly = context.LoadFromAssemblyPath(Path.GetFullPath(dll));

                var moduleTypes = assembly.GetTypes()
                    .Where(t => t is { IsClass: true, IsAbstract: false } && t.IsAssignableTo(typeof(IModule)));

                foreach (var type in moduleTypes)
                {
                    if (Activator.CreateInstance(type) is not IModule instance) continue;

                    var info = new ModuleInfo(
                        instance.Id,
                        instance.Name,
                        instance.Version,
                        ModuleState.Discovered,
                        instance.Dependencies.ToList());

                    _modules.Add(new LoadedModule(instance, info, context));
                    _logger.LogInformation("Discovered module: {Name} v{Version} [{Id}]",
                        instance.Name, instance.Version, instance.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load module from {Dll}", dll);
            }
        }

        return Task.CompletedTask;
    }

    public async Task InitializeAllAsync(IServiceProvider services, CancellationToken ct = default)
    {
        var sorted = TopologicalSort(_modules);

        foreach (var mod in sorted)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                _logger.LogInformation("Initializing module: {Name}", mod.Instance.Name);
                await mod.Instance.InitializeAsync(services, ct);
                mod.Info = mod.Info with { State = ModuleState.Initialized };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Module {Name} failed to initialize", mod.Instance.Name);
                mod.Info = mod.Info with { State = ModuleState.Faulted };
            }
        }
    }

    public async Task StartAllAsync(CancellationToken ct = default)
    {
        foreach (var mod in _modules.Where(m => m.Info.State == ModuleState.Initialized))
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                _logger.LogInformation("Starting module: {Name}", mod.Instance.Name);
                await mod.Instance.StartAsync(ct);
                mod.Info = mod.Info with { State = ModuleState.Running };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Module {Name} failed to start", mod.Instance.Name);
                mod.Info = mod.Info with { State = ModuleState.Faulted };
            }
        }
    }

    public async Task StopAllAsync(CancellationToken ct = default)
    {
        foreach (var mod in _modules.Where(m => m.Info.State == ModuleState.Running).Reverse())
        {
            try
            {
                _logger.LogInformation("Stopping module: {Name}", mod.Instance.Name);
                await mod.Instance.StopAsync(ct);
                mod.Info = mod.Info with { State = ModuleState.Stopped };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Module {Name} failed to stop gracefully", mod.Instance.Name);
            }
        }
    }

    public IModule? GetModule(string moduleId) =>
        _modules.FirstOrDefault(m => m.Instance.Id == moduleId)?.Instance;

    private static List<LoadedModule> TopologicalSort(List<LoadedModule> modules)
    {
        var sorted = new List<LoadedModule>();
        var visited = new HashSet<string>();
        var visiting = new HashSet<string>();
        var lookup = modules.ToDictionary(m => m.Instance.Id);

        foreach (var mod in modules)
            Visit(mod, lookup, visited, visiting, sorted);

        return sorted;
    }

    private static void Visit(
        LoadedModule mod,
        Dictionary<string, LoadedModule> lookup,
        HashSet<string> visited,
        HashSet<string> visiting,
        List<LoadedModule> sorted)
    {
        if (visited.Contains(mod.Instance.Id)) return;
        if (visiting.Contains(mod.Instance.Id))
            throw new InvalidOperationException($"Circular dependency detected involving module '{mod.Instance.Id}'");

        visiting.Add(mod.Instance.Id);

        foreach (var depId in mod.Instance.Dependencies)
        {
            if (lookup.TryGetValue(depId, out var dep))
                Visit(dep, lookup, visited, visiting, sorted);
        }

        visiting.Remove(mod.Instance.Id);
        visited.Add(mod.Instance.Id);
        sorted.Add(mod);
    }

    private sealed class LoadedModule(IModule instance, ModuleInfo info, AssemblyLoadContext context)
    {
        public IModule Instance { get; } = instance;
        public ModuleInfo Info { get; set; } = info;
        public AssemblyLoadContext Context { get; } = context;
    }
}
