namespace NeMeS_OS.Core.Events;

/// <summary>
/// Publish/subscribe event bus for inter-module communication.
/// </summary>
public interface IEventBus
{
    /// <summary>Publish an event to all subscribers.</summary>
    Task PublishAsync<TEvent>(TEvent evt, CancellationToken ct = default) where TEvent : EventBase;

    /// <summary>Subscribe to events of a specific type.</summary>
    IDisposable Subscribe<TEvent>(Func<TEvent, CancellationToken, Task> handler) where TEvent : EventBase;
}
