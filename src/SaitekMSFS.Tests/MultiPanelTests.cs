using SaitekMSFS.Core.Devices;
using SaitekMSFS.Core.Enums;
using Xunit;

namespace SaitekMSFS.Tests;

/// <summary>
/// Tests for <see cref="MultiPanel"/> input processing logic.
/// These tests exercise the bit-parsing and event-dispatch logic without
/// requiring a physical USB device.
/// </summary>
public class MultiPanelTests
{
    /// <summary>
    /// Creates a minimal test wrapper. Because <see cref="MultiPanel"/> inherits from
    /// <see cref="SaitekDeviceBase"/> (which requires a real <see cref="HidSharp.HidDevice"/>),
    /// we test only the <see cref="MultiPanel.ProcessInput"/> logic by subclassing.
    /// </summary>
    private static TestableMultiPanel CreatePanel() => new();

    [Fact]
    public void ProcessInput_AllZeroes_NoEventRaised()
    {
        var panel = CreatePanel();
        var raised = new List<MultiPanelSwitchEventArgs>();
        panel.SwitchChanged += (_, e) => raised.Add(e);

        panel.ProcessInput(new byte[] { 0, 0, 0 });

        Assert.Empty(raised);
    }

    [Fact]
    public void ProcessInput_AltBit_RaisesAltEvent()
    {
        var panel = CreatePanel();
        MultiPanelSwitchEventArgs? raised = null;
        panel.SwitchChanged += (_, e) => raised = e;

        // Bit 0 = Alt (ALT mode selector button)
        panel.ProcessInput(new byte[] { 0x01, 0, 0 });

        Assert.NotNull(raised);
        Assert.Equal(MultiPanelSwitch.Alt, raised!.Switch);
        Assert.True(raised.IsOn);
    }

    [Fact]
    public void ProcessInput_ApMasterBit_RaisesApMasterEvent()
    {
        var panel = CreatePanel();
        MultiPanelSwitchEventArgs? raised = null;
        panel.SwitchChanged += (_, e) => raised = e;

        // ApMaster = bit 5 → byte 0 = 0x20
        panel.ProcessInput(new byte[] { 0x20, 0, 0 });

        Assert.NotNull(raised);
        Assert.Equal(MultiPanelSwitch.ApMaster, raised!.Switch);
        Assert.True(raised.IsOn);
    }

    [Fact]
    public void ProcessInput_ApMasterBit_ThenOff_RaisesOffEvent()
    {
        var panel = CreatePanel();
        var events = new List<MultiPanelSwitchEventArgs>();
        panel.SwitchChanged += (_, e) => events.Add(e);

        // ApMaster = bit 5 → byte 0 = 0x20
        panel.ProcessInput(new byte[] { 0x20, 0, 0 }); // press
        panel.ProcessInput(new byte[] { 0x00, 0, 0 }); // release

        Assert.Equal(2, events.Count);
        Assert.True(events[0].IsOn);
        Assert.False(events[1].IsOn);
    }

    [Fact]
    public void ProcessInput_SameState_NoEventRaised()
    {
        var panel = CreatePanel();
        var events = new List<MultiPanelSwitchEventArgs>();
        panel.SwitchChanged += (_, e) => events.Add(e);

        // ApMaster = bit 5 → byte 0 = 0x20
        panel.ProcessInput(new byte[] { 0x20, 0, 0 }); // initial state
        events.Clear();
        panel.ProcessInput(new byte[] { 0x20, 0, 0 }); // same state again

        Assert.Empty(events);
    }

    [Fact]
    public void ProcessInput_MultipleChangedBits_RaisesAllEvents()
    {
        var panel = CreatePanel();
        var events = new List<MultiPanelSwitchEventArgs>();
        panel.SwitchChanged += (_, e) => events.Add(e);

        // Set bits 0 (Alt) and 1 (Vs) simultaneously
        panel.ProcessInput(new byte[] { 0x03, 0, 0 });

        Assert.Equal(2, events.Count);
        Assert.Contains(events, e => e.Switch == MultiPanelSwitch.Alt);
        Assert.Contains(events, e => e.Switch == MultiPanelSwitch.Vs);
    }

    [Fact]
    public void ProcessInput_NullBytes_DoesNotThrow()
    {
        var panel = CreatePanel();
        var ex = Record.Exception(() => panel.ProcessInput(null!));
        Assert.Null(ex);
    }

    [Fact]
    public void ProcessInput_TooFewBytes_DoesNotThrow()
    {
        var panel = CreatePanel();
        var ex = Record.Exception(() => panel.ProcessInput(new byte[] { 0x01 }));
        Assert.Null(ex);
    }

    [Fact]
    public void ProcessInput_KnobPlus_MapsCorrectly()
    {
        var panel = CreatePanel();
        MultiPanelSwitchEventArgs? raised = null;
        panel.SwitchChanged += (_, e) =>
        {
            if (e.Switch == MultiPanelSwitch.KnobPlus) raised = e;
        };

        // KnobPlus = bit 14, so byte 1 bit 6 (0x40), byte 0 = 0x00
        panel.ProcessInput(new byte[] { 0x00, 0x40, 0 });

        Assert.NotNull(raised);
        Assert.True(raised!.IsOn);
    }
}

/// <summary>
/// Creates a panel using the null HID adapter so no physical device is required.
/// </summary>
internal class TestableMultiPanel : MultiPanel
{
    public TestableMultiPanel() : base(NullHidDeviceAdapter.Instance) { }
}
