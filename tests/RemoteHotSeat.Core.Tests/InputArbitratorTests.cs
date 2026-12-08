using RemoteHotSeat.Input;
using Xunit;

namespace RemoteHotSeat.Core.Tests;

/// <summary>
/// Tests the ownership rules without requiring real controllers, a driver,
/// Windows device access, or a network connection.
/// </summary>
public sealed class InputArbitratorTests
{
    [Fact]
    public void HostOwnsInputAtStartup()
    {
        var arbitrator = new InputArbitrator();

        Assert.Equal(InputOwner.Host, arbitrator.Owner);
        Assert.Equal(1, arbitrator.OwnershipEpoch);
    }

    [Fact]
    public void CurrentOwnerCanApplyInput()
    {
        var arbitrator = new InputArbitrator();
        var state = ControllerState.Neutral with { ButtonFlags = 1 };

        var accepted = arbitrator.TryApplyInput(
            InputOwner.Host, arbitrator.OwnershipEpoch, 1, state);

        Assert.True(accepted);
        Assert.Equal((uint)1, arbitrator.CurrentState.ButtonFlags);
    }

    [Fact]
    public void NonOwnerInputIsRejected()
    {
        var arbitrator = new InputArbitrator();

        var accepted = arbitrator.TryApplyInput(
            InputOwner.Remote, arbitrator.OwnershipEpoch, 1,
            ControllerState.Neutral with { ButtonFlags = 1 });

        Assert.False(accepted);
        Assert.Equal(ControllerState.Neutral, arbitrator.CurrentState);
    }

    [Fact]
    public void HandoffNeutralizesStateAndIncrementsEpoch()
    {
        var arbitrator = new InputArbitrator();
        arbitrator.TryApplyInput(
            InputOwner.Host, arbitrator.OwnershipEpoch, 1,
            ControllerState.Neutral with { ButtonFlags = 1 });

        var previousEpoch = arbitrator.OwnershipEpoch;
        arbitrator.TransferOwnership(InputOwner.Remote);

        Assert.Equal(InputOwner.Remote, arbitrator.Owner);
        Assert.Equal(previousEpoch + 1, arbitrator.OwnershipEpoch);
        Assert.Equal(ControllerState.Neutral, arbitrator.CurrentState);
    }

    [Fact]
    public void OldEpochInputIsRejectedAfterHandoff()
    {
        var arbitrator = new InputArbitrator();
        var oldEpoch = arbitrator.OwnershipEpoch;

        arbitrator.TransferOwnership(InputOwner.Remote);

        var accepted = arbitrator.TryApplyInput(
            InputOwner.Remote, oldEpoch, 1, ControllerState.Neutral);

        Assert.False(accepted);
    }

    [Fact]
    public void DuplicateOrOutOfOrderSequenceIsRejected()
    {
        var arbitrator = new InputArbitrator();
        var epoch = arbitrator.OwnershipEpoch;

        Assert.True(arbitrator.TryApplyInput(
            InputOwner.Host, epoch, 5, ControllerState.Neutral));

        Assert.False(arbitrator.TryApplyInput(
            InputOwner.Host, epoch, 5, ControllerState.Neutral));

        Assert.False(arbitrator.TryApplyInput(
            InputOwner.Host, epoch, 4, ControllerState.Neutral));
    }

    [Fact]
    public void DisconnectingRemoteOwnerReturnsControlToHost()
    {
        var arbitrator = new InputArbitrator();
        arbitrator.TransferOwnership(InputOwner.Remote);

        arbitrator.HandleOwnerDisconnected(InputOwner.Remote);

        Assert.Equal(InputOwner.Host, arbitrator.Owner);
        Assert.Equal(ControllerState.Neutral, arbitrator.CurrentState);
    }

    [Fact]
    public void ControllerValuesAreClamped()
    {
        var arbitrator = new InputArbitrator();
        var invalid = ControllerState.Neutral with
        {
            LeftStickX = 3.0f,
            LeftStickY = float.NaN,
            LeftTrigger = -2.0f,
            RightTrigger = 5.0f
        };

        Assert.True(arbitrator.TryApplyInput(
            InputOwner.Host, arbitrator.OwnershipEpoch, 1, invalid));

        Assert.Equal(1.0f, arbitrator.CurrentState.LeftStickX);
        Assert.Equal(0.0f, arbitrator.CurrentState.LeftStickY);
        Assert.Equal(0.0f, arbitrator.CurrentState.LeftTrigger);
        Assert.Equal(1.0f, arbitrator.CurrentState.RightTrigger);
    }
}
