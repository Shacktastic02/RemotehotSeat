namespace RemoteHotSeat.Input;

/// <summary>
/// Future adapter around SDL3 (or another controller library).
///
/// Responsibilities:
/// - Discover connected gamepads.
/// - Read button/axis snapshots.
/// - Normalize different controller types into ControllerState.
/// - Raise state-change or polling events for the host/client application.
///
/// No SDL package is referenced yet so this scaffold builds without choosing
/// a specific binding/package version.
/// </summary>
public interface IPhysicalControllerReader : IDisposable
{
    IReadOnlyList<PhysicalControllerInfo> GetConnectedControllers();

    /// <summary>
    /// Read the latest state for a device. Return null if it disconnected.
    /// </summary>
    ControllerState? ReadState(string deviceId);
}

/// <summary>Stable application-level information about a physical gamepad.</summary>
public sealed record PhysicalControllerInfo(
    string DeviceId,
    string DisplayName,
    int PlayerIndex);
