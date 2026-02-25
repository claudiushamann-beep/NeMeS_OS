namespace NeMeS_OS.Core.Modules;

/// <summary>
/// Metadata describing a loaded module.
/// </summary>
public sealed record ModuleInfo(
    string Id,
    string Name,
    string Version,
    ModuleState State,
    IReadOnlyList<string> Dependencies);

public enum ModuleState
{
    Discovered,
    Initialized,
    Running,
    Stopped,
    Faulted
}
