namespace RemoteHotSeat.Core.Session;

/// <summary>
/// Shared metadata for a gaming session.
/// Keep this independent of WPF and transport-specific classes.
/// </summary>
public sealed record SessionInfo(
    Guid SessionId,
    SessionStatus Status,
    DateTimeOffset CreatedAt,
    string? GameName);
