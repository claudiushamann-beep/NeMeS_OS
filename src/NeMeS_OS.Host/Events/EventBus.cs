using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using NeMeS_OS.Core.Events;

namespace NeMeS_OS.Host.Events;

public sealed class EventBus : IEventBus
{
    private readonly ILogger<EventBus> _logger;
    private readonly ConcurrentDictionary<Type, List<Delegate>> _handlers = new();

    public EventBus(ILogger<EventBus> logger)
    {
        _logger = logger;
    }

    public async Task PublishAsync<TEvent>(TEvent evt, CancellationToken ct = default) where TEvent : EventBase
    {
        if (!_handlers.TryGetValue(typeof(TEvent), out var handlers)) return;

        _logger.LogDebug("Publishing {Event} to {Count} handler(s)", typeof(TEvent).Name, handlers.Count);

        List<Delegate> snapshot;
        lock (handlers) { snapshot = [.. handlers]; }

        foreach (var handler in snapshot)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                await ((Func<TEvent, CancellationToken, Task>)handler)(evt, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Event handler failed for {Event}", typeof(TEvent).Name);
            }
        }
    }

    public IDisposable Subscribe<TEvent>(Func<TEvent, CancellationToken, Task> handler) where TEvent : EventBase
    {
        var handlers = _handlers.GetOrAdd(typeof(TEvent), _ => []);
        lock (handlers) { handlers.Add(handler); }

        _logger.LogDebug("Subscribed to {Event}", typeof(TEvent).Name);
        return new Subscription(() =>
        {
            lock (handlers) { handlers.Remove(handler); }
        });
    }

    private sealed class Subscription(Action onDispose) : IDisposable
    {
        public void Dispose() => onDispose();
    }
}
