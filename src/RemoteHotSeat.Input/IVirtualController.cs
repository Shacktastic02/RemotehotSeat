namespace RemoteHotSeat.Input;

/// <summary>
/// Adapter boundary for the one virtual gamepad exposed to the game.
///
/// Implementations will eventually call a selected virtual HID/Xbox driver.
/// Keep driver-specific types out of the rest of the application.
/// </summary>
public interface IVirtualController : IDisposable
{
    /// <summary>Create/attach the virtual controller device.</summary>
    Task InitializeAsync(CancellationToken cancellationToken = default);

    /// <summary>Write a complete normalized controller state to the device.</summary>
    void SetState(ControllerState state);

    /// <summary>Release all buttons and return every axis/trigger to neutral.</summary>
    void Reset();
}
