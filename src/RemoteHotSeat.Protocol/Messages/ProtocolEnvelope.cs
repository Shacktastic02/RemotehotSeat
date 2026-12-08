namespace RemoteHotSeat.Protocol.Messages;

/// <summary>
/// Common envelope around messages sent between host and client.
/// Payload DTOs should be versioned as the protocol evolves.
/// </summary>
public sealed record ProtocolEnvelope(
    int ProtocolVersion,
    MessageType Type,
    Guid SessionId,
    string SenderId,
    long Sequence,
    DateTimeOffset SentAt,
    string PayloadJson);
