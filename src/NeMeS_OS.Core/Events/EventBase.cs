namespace NeMeS_OS.Core.Events;

/// <summary>
/// Base class for all events in the system.
/// </summary>
public abstract record EventBase
{
    /// <summary>Unique event ID.</summary>
    public string EventId { get; init; } = Guid.NewGuid().ToString("N");

    /// <summary>UTC timestamp when the event was created.</summary>
    public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.UtcNow;

    /// <summary>ID of the module that published this event.</summary>
    public string? SourceModuleId { get; init; }
}
