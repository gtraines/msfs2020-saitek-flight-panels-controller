using SaitekMSFS.Core.Devices;
using SaitekMSFS.Core.Enums;
using Xunit;

namespace SaitekMSFS.Tests;

/// <summary>
/// Tests for <see cref="SwitchPanel"/> input processing and LED output logic.
/// </summary>
public class SwitchPanelTests
{
    private static TestableSwitchPanel CreatePanel() => new();

    [Fact]
    public void ProcessInput_AllZeroes_NoEventRaised()
    {
        var panel = CreatePanel();
        var raised = new List<SwitchPanelSwitchEventArgs>();
        panel.SwitchChanged += (_, e) => raised.Add(e);

        panel.ProcessInput(new byte[] { 0, 0, 0 });

        Assert.Empty(raised);
    }

    [Fact]
    public void ProcessInput_BatMasterBit_RaisesCorrectSwitch()
    {
        var panel = CreatePanel();
        SwitchPanelSwitchEventArgs? raised = null;
        panel.SwitchChanged += (_, e) =>
        {
            if (e.Switch == SwitchPanelSwitch.BatMaster) raised = e;
        };

        // BatMaster = bit 0
        panel.ProcessInput(new byte[] { 0x01, 0, 0 });

        Assert.NotNull(raised);
        Assert.True(raised!.IsOn);
    }

    [Fact]
    public void ProcessInput_GearDown_RaisesGearDownEvent()
    {
        var panel = CreatePanel();
        SwitchPanelSwitchEventArgs? raised = null;
        panel.SwitchChanged += (_, e) =>
        {
            if (e.Switch == SwitchPanelSwitch.GearDown) raised = e;
        };

        // GearDown = bit 19, located in byte 2 bit 3 (19 - 16 = 3 => 0x08)
        panel.ProcessInput(new byte[] { 0, 0, 0x08 });

        Assert.NotNull(raised);
        Assert.True(raised!.IsOn);
    }

    [Fact]
    public void ProcessInput_ToggleOn_ThenOff_RaisesBothEvents()
    {
        var panel = CreatePanel();
        var events = new List<SwitchPanelSwitchEventArgs>();
        panel.SwitchChanged += (_, e) => events.Add(e);

        panel.ProcessInput(new byte[] { 0x04, 0, 0 }); // AvionicsMaster on
        panel.ProcessInput(new byte[] { 0x00, 0, 0 }); // off

        Assert.Equal(2, events.Count);
        Assert.True(events[0].IsOn);
        Assert.False(events[1].IsOn);
        Assert.Equal(SwitchPanelSwitch.AvionicsMaster, events[0].Switch);
    }

    [Fact]
    public void ProcessInput_NullOrTooShort_DoesNotThrow()
    {
        var panel = CreatePanel();
        Assert.Null(Record.Exception(() => panel.ProcessInput(null!)));
        Assert.Null(Record.Exception(() => panel.ProcessInput(new byte[1])));
    }

    [Fact]
    public void SetGearLed_DoesNotThrowForValidInputs()
    {
        var panel = CreatePanel();
        foreach (SwitchPanelLed led in Enum.GetValues<SwitchPanelLed>())
        {
            foreach (SwitchPanelLedState state in Enum.GetValues<SwitchPanelLedState>())
            {
                var ex = Record.Exception(() => panel.SetGearLed(led, state));
                // We expect no throw; write to device may fail silently since it's not open
                Assert.Null(ex);
            }
        }
    }

    [Fact]
    public void SetAllGearLeds_DoesNotThrow()
    {
        var panel = CreatePanel();
        var ex = Record.Exception(() =>
            panel.SetAllGearLeds(SwitchPanelLedState.Green, SwitchPanelLedState.Green, SwitchPanelLedState.Green));
        Assert.Null(ex);
    }

    [Fact]
    public void ProcessInput_AllLightSwitches_CanBeDetected()
    {
        var panel = CreatePanel();
        var detected = new HashSet<SwitchPanelSwitch>();
        panel.SwitchChanged += (_, e) => detected.Add(e.Switch);

        // Byte 1 encodes bits 8-15 (lights: BeaconLights, NavLights, StrobeLights, TaxiLights, LandingLights...)
        panel.ProcessInput(new byte[] { 0x00, 0xFF, 0x00 });

        Assert.Contains(SwitchPanelSwitch.BeaconLights, detected);
        Assert.Contains(SwitchPanelSwitch.NavLights, detected);
        Assert.Contains(SwitchPanelSwitch.StrobeLights, detected);
    }
}

internal class TestableSwitchPanel : SwitchPanel
{
    public TestableSwitchPanel() : base(NullHidDeviceAdapter.Instance) { }
}
