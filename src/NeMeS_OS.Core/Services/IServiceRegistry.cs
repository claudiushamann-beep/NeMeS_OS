namespace NeMeS_OS.Core.Services;

/// <summary>
/// Allows modules to register and resolve shared services at runtime.
/// </summary>
public interface IServiceRegistry
{
    /// <summary>Register a service implementation for a contract type.</summary>
    void Register<TService>(TService implementation) where TService : class;

    /// <summary>Resolve a registered service. Returns null if not found.</summary>
    TService? Resolve<TService>() where TService : class;

    /// <summary>Resolve a registered service. Throws if not found.</summary>
    TService ResolveRequired<TService>() where TService : class;

    /// <summary>Check if a service is registered.</summary>
    bool IsRegistered<TService>() where TService : class;
}
