using RemoteHotSeat.Input;

namespace RemoteHotSeat.Protocol.Messages;

/// <summary>
/// Notification that the host has changed the authorized input owner.
/// This is informational on the client; the host remains authoritative.
/// </summary>
public sealed record OwnershipChangedMessage(
    InputOwner NewOwner,
    long OwnershipEpoch);
