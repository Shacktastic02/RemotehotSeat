namespace RemoteHotSeat.Core.Session;

/// <summary>
/// High-level lifecycle state for a shared gaming session.
/// </summary>
public enum SessionStatus
{
    Created,
    Connecting,
    Connected,
    Streaming,
    Ending,
    Ended,
    Faulted
}
