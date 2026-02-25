using Xunit;
using NeMeS_OS.Host.Services;

namespace NeMeS_OS.Core.Tests;

public class ServiceRegistryTests
{
    [Fact]
    public void Register_and_resolve_returns_instance()
    {
        var registry = new ServiceRegistry();
        var service = new TestService();

        registry.Register<ITestService>(service);
        var resolved = registry.Resolve<ITestService>();

        Assert.Same(service, resolved);
    }

    [Fact]
    public void Resolve_unregistered_returns_null()
    {
        var registry = new ServiceRegistry();
        Assert.Null(registry.Resolve<ITestService>());
    }

    [Fact]
    public void ResolveRequired_unregistered_throws()
    {
        var registry = new ServiceRegistry();
        Assert.Throws<InvalidOperationException>(() => registry.ResolveRequired<ITestService>());
    }

    [Fact]
    public void IsRegistered_reflects_state()
    {
        var registry = new ServiceRegistry();
        Assert.False(registry.IsRegistered<ITestService>());

        registry.Register<ITestService>(new TestService());
        Assert.True(registry.IsRegistered<ITestService>());
    }

    private interface ITestService;
    private sealed class TestService : ITestService;
}
