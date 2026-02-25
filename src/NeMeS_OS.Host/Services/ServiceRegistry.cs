using System.Collections.Concurrent;
using NeMeS_OS.Core.Services;

namespace NeMeS_OS.Host.Services;

public sealed class ServiceRegistry : IServiceRegistry
{
    private readonly ConcurrentDictionary<Type, object> _services = new();

    public void Register<TService>(TService implementation) where TService : class
    {
        ArgumentNullException.ThrowIfNull(implementation);
        _services[typeof(TService)] = implementation;
    }

    public TService? Resolve<TService>() where TService : class =>
        _services.TryGetValue(typeof(TService), out var svc) ? (TService)svc : null;

    public TService ResolveRequired<TService>() where TService : class =>
        Resolve<TService>() ?? throw new InvalidOperationException(
            $"Service '{typeof(TService).Name}' is not registered.");

    public bool IsRegistered<TService>() where TService : class =>
        _services.ContainsKey(typeof(TService));
}
