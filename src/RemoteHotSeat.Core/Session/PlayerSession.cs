namespace RemoteHotSeat.Core.Session;

/// <summary>
/// Describes a participant known to the session.
/// This is application state, not an authenticated identity by itself.
/// Authentication must be handled by the networking/session layer.
/// </summary>
public sealed record PlayerSession(
    string PlayerId,
    string DisplayName,
    PlayerRole Role,
    bool IsConnected);
