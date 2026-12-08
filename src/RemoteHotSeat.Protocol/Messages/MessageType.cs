namespace RemoteHotSeat.Protocol.Messages;

/// <summary>
/// Message discriminator for the initial JSON-based protocol.
/// A production protocol should also include version negotiation and strict
/// payload-size/rate limits.
/// </summary>
public enum MessageType
{
    JoinRequest,
    JoinAccepted,
    JoinRejected,
    Heartbeat,
    ControllerState,
    OwnershipChanged,
    HandoffRequest,
    SessionEnded
}
