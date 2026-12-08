namespace RemoteHotSeat.Input;

/// <summary>
/// Host-authoritative gate between player input and the virtual controller.
///
/// This class deliberately has no dependency on SDL, WebRTC, WPF, or a
/// specific virtual-gamepad driver. Those systems should call into this
/// small component through adapters.
///
/// Threading note: methods are synchronized because network input and local
/// hotkeys may arrive on different threads.
/// </summary>
public sealed class InputArbitrator
{
    private readonly object _sync = new();
    private InputOwner _owner = InputOwner.Host;
    private long _ownershipEpoch = 1;
    private long _lastHostSequence = -1;
    private long _lastRemoteSequence = -1;
    private ControllerState _currentState = ControllerState.Neutral;

    /// <summary>Raised when the accepted virtual controller state changes.</summary>
    public event Action<ControllerState>? OutputStateChanged;

    /// <summary>Raised after ownership changes. Consumers can update the UI.</summary>
    public event Action<InputOwner, long>? OwnershipChanged;

    public InputOwner Owner
    {
        get { lock (_sync) return _owner; }
    }

    /// <summary>
    /// Epoch increases on every ownership change. Packets created under an
    /// earlier epoch are rejected, preventing delayed packets from a former
    /// owner from affecting the new owner's controls.
    /// </summary>
    public long OwnershipEpoch
    {
        get { lock (_sync) return _ownershipEpoch; }
    }

    public ControllerState CurrentState
    {
        get { lock (_sync) return _currentState; }
    }

    /// <summary>
    /// Atomically transfers ownership. The output is neutralized before the
    /// new owner is announced, avoiding stuck buttons across the handoff.
    /// </summary>
    public void TransferOwnership(InputOwner newOwner)
    {
        if (!Enum.IsDefined(newOwner))
            throw new ArgumentOutOfRangeException(nameof(newOwner));

        ControllerState neutral;
        long epoch;

        lock (_sync)
        {
            if (_owner == newOwner)
                return;

            _owner = newOwner;
            _ownershipEpoch++;
            _lastHostSequence = -1;
            _lastRemoteSequence = -1;
            _currentState = ControllerState.Neutral;
            neutral = _currentState;
            epoch = _ownershipEpoch;
        }

        // Invoke events outside the lock to avoid deadlocks if a subscriber
        // calls back into this class.
        OutputStateChanged?.Invoke(neutral);
        OwnershipChanged?.Invoke(newOwner, epoch);
    }

    /// <summary>
    /// Attempts to apply a full controller snapshot.
    /// Returns false if sender, epoch, or sequence is not authorized/current.
    /// A real host should additionally verify that the sender is authenticated.
    /// </summary>
    public bool TryApplyInput(
        InputOwner sender,
        long ownershipEpoch,
        long sequence,
        ControllerState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        ControllerState sanitized;
        lock (_sync)
        {
            if (sender == InputOwner.None || sender != _owner)
                return false;

            if (ownershipEpoch != _ownershipEpoch)
                return false;

            ref long lastSequence = ref GetSequenceReference(sender);
            if (sequence <= lastSequence)
                return false;

            lastSequence = sequence;
            _currentState = state.Sanitized();
            sanitized = _currentState;
        }

        OutputStateChanged?.Invoke(sanitized);
        return true;
    }

    /// <summary>
    /// Called when the current owner disconnects or its input watchdog expires.
    /// The default recovery policy gives control back to the host.
    /// </summary>
    public void HandleOwnerDisconnected(InputOwner disconnectedOwner)
    {
        if (disconnectedOwner == Owner)
            TransferOwnership(InputOwner.Host);
    }

    // This helper is only called while _sync is held.
    private ref long GetSequenceReference(InputOwner sender)
    {
        if (sender == InputOwner.Host)
            return ref _lastHostSequence;

        return ref _lastRemoteSequence;
    }
}
