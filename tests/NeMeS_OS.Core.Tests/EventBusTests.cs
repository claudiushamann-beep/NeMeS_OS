using Xunit;
using Microsoft.Extensions.Logging.Abstractions;
using NeMeS_OS.Core.Events;
using NeMeS_OS.Host.Events;

namespace NeMeS_OS.Core.Tests;

public class EventBusTests
{
    [Fact]
    public async Task Publish_delivers_to_subscriber()
    {
        var bus = new EventBus(NullLogger<EventBus>.Instance);
        string? received = null;

        bus.Subscribe<TestEvent>(async (evt, ct) =>
        {
            received = evt.Message;
            await Task.CompletedTask;
        });

        await bus.PublishAsync(new TestEvent("hello"));

        Assert.Equal("hello", received);
    }

    [Fact]
    public async Task Unsubscribe_stops_delivery()
    {
        var bus = new EventBus(NullLogger<EventBus>.Instance);
        var count = 0;

        var sub = bus.Subscribe<TestEvent>(async (evt, ct) =>
        {
            count++;
            await Task.CompletedTask;
        });

        await bus.PublishAsync(new TestEvent("first"));
        sub.Dispose();
        await bus.PublishAsync(new TestEvent("second"));

        Assert.Equal(1, count);
    }

    [Fact]
    public async Task Publish_without_subscribers_does_not_throw()
    {
        var bus = new EventBus(NullLogger<EventBus>.Instance);
        await bus.PublishAsync(new TestEvent("nobody listens"));
    }

    private sealed record TestEvent(string Message) : EventBase;
}
