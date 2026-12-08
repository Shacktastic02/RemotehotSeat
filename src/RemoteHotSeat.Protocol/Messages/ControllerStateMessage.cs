using RemoteHotSeat.Input;

namespace RemoteHotSeat.Protocol.Messages;

/// <summary>
/// Complete controller snapshot sent from a participant to the host.
/// The host must validate sender identity and ownership epoch before applying it.
/// </summary>
public sealed record ControllerStateMessage(
    string PlayerId,
    long OwnershipEpoch,
    long InputSequence,
    ControllerState State);
