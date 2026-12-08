namespace RemoteHotSeat.Input;

/// <summary>
/// The current participant allowed to drive the single virtual gamepad.
/// None means nobody is authorized to send active input.
/// </summary>
public enum InputOwner
{
    None,
    Host,
    Remote
}
