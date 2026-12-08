namespace RemoteHotSeat.Input;

/// <summary>
/// Normalized snapshot of a gamepad at one point in time.
/// Values should be normalized to -1..1 for sticks and 0..1 for triggers.
/// ButtonFlags is intentionally generic; map SDL/XInput buttons into this
/// application's agreed bit layout in the physical-controller adapter.
/// </summary>
public sealed record ControllerState(
    uint ButtonFlags,
    float LeftStickX,
    float LeftStickY,
    float RightStickX,
    float RightStickY,
    float LeftTrigger,
    float RightTrigger)
{
    /// <summary>
    /// A neutral snapshot: no buttons pressed and all axes/triggers at rest.
    /// Use this when ownership changes or a player disconnects.
    /// </summary>
    public static ControllerState Neutral { get; } = new(
        ButtonFlags: 0,
        LeftStickX: 0,
        LeftStickY: 0,
        RightStickX: 0,
        RightStickY: 0,
        LeftTrigger: 0,
        RightTrigger: 0);

    /// <summary>
    /// Validates untrusted controller values before they reach the virtual pad.
    /// This clamps analog values and prevents NaN/infinity from propagating.
    /// </summary>
    public ControllerState Sanitized()
    {
        static float ClampFinite(float value, float min, float max)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
                return 0;

            return Math.Clamp(value, min, max);
        }

        return this with
        {
            LeftStickX = ClampFinite(LeftStickX, -1, 1),
            LeftStickY = ClampFinite(LeftStickY, -1, 1),
            RightStickX = ClampFinite(RightStickX, -1, 1),
            RightStickY = ClampFinite(RightStickY, -1, 1),
            LeftTrigger = ClampFinite(LeftTrigger, 0, 1),
            RightTrigger = ClampFinite(RightTrigger, 0, 1)
        };
    }
}
