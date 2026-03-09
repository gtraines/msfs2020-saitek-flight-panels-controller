using SaitekMSFS.Core.Devices;
using SaitekMSFS.Core.Enums;
using Xunit;

namespace SaitekMSFS.Tests;

/// <summary>
/// Tests for <see cref="RadioPanel"/> input processing and display logic.
/// </summary>
public class RadioPanelTests
{
    private static TestableRadioPanel CreatePanel(int slot = 1) => new(slot);

    [Fact]
    public void ProcessInput_AllZeroes_NoKnobEventRaised()
    {
        var panel = CreatePanel();
        var events = new List<RadioPanelKnobEventArgs>();
        panel.KnobChanged += (_, e) => events.Add(e);

        panel.ProcessInput(new byte[] { 0, 0, 0 });

        Assert.Empty(events);
    }

    [Fact]
    public void ProcessInput_UpperFreqSwap_RaisesSwapKnob()
    {
        var panel = CreatePanel();
        RadioPanelKnobEventArgs? raised = null;
        panel.KnobChanged += (_, e) =>
        {
            if (e.Knob == RadioPanelKnob.UpperFreqActStby) raised = e;
        };

        // UpperFreqActStby = bit 0
        panel.ProcessInput(new byte[] { 0x01, 0, 0 });

        Assert.NotNull(raised);
        Assert.True(raised!.IsOn);
    }

    [Fact]
    public void ProcessInput_UpperLargeKnob_Increase()
    {
        var panel = CreatePanel();
        RadioPanelKnobEventArgs? raised = null;
        panel.KnobChanged += (_, e) =>
        {
            if (e.Knob == RadioPanelKnob.UpperLargeKnobIncrease) raised = e;
        };

        // UpperLargeKnobIncrease = bit 1
        panel.ProcessInput(new byte[] { 0x02, 0, 0 });

        Assert.NotNull(raised);
        Assert.True(raised!.IsOn);
    }

    [Fact]
    public void ProcessInput_ModeSelector_UpdatesUpperMode()
    {
        var panel = CreatePanel();

        // UpperModeSelectorNav1 = bit 12 → byte 1 bit 4 (0x10)
        panel.ProcessInput(new byte[] { 0, 0x10, 0 });

        Assert.Equal(RadioPanelMode.Nav1, panel.UpperMode);
    }

    [Fact]
    public void ProcessInput_LowerModeSelector_UpdatesLowerMode()
    {
        var panel = CreatePanel();

        // LowerModeSelectorCom2 = bit 18 → byte 2 bit 2 (0x04)
        panel.ProcessInput(new byte[] { 0, 0, 0x04 });

        Assert.Equal(RadioPanelMode.Com2, panel.LowerMode);
    }

    [Fact]
    public void ProcessInput_SameState_NoEventRaised()
    {
        var panel = CreatePanel();
        var events = new List<RadioPanelKnobEventArgs>();
        panel.KnobChanged += (_, e) => events.Add(e);

        panel.ProcessInput(new byte[] { 0x01, 0, 0 });
        events.Clear();
        panel.ProcessInput(new byte[] { 0x01, 0, 0 }); // no change

        Assert.Empty(events);
    }

    [Fact]
    public void Slot_IsPreserved()
    {
        var panel = CreatePanel(slot: 2);
        Assert.Equal(2, panel.Slot);
        Assert.Contains("2", panel.DisplayName);
    }

    [Fact]
    public void SetDisplay_DoesNotThrow_WhenDeviceClosed()
    {
        var panel = CreatePanel();
        // Device is not open, WriteReport should silently do nothing
        var ex = Record.Exception(() =>
            panel.SetDisplay("118.0", "118.5", "120.0", "120.5"));
        Assert.Null(ex);
    }

    [Fact]
    public void ProcessInput_NullOrTooShort_DoesNotThrow()
    {
        var panel = CreatePanel();
        Assert.Null(Record.Exception(() => panel.ProcessInput(null!)));
        Assert.Null(Record.Exception(() => panel.ProcessInput(new byte[1])));
    }

    [Fact]
    public void ProcessInput_KnobEventCarriesCurrentMode()
    {
        var panel = CreatePanel();
        RadioPanelKnobEventArgs? raised = null;
        panel.KnobChanged += (_, e) => raised = e;

        // First set upper mode to NAV1: bit 12 in byte 1 = 0x10
        panel.ProcessInput(new byte[] { 0, 0x10, 0 });
        raised = null;

        // Then press upper swap (bit 0)
        panel.ProcessInput(new byte[] { 0x01, 0x10, 0 });

        Assert.NotNull(raised);
        Assert.Equal(RadioPanelMode.Nav1, raised!.UpperMode);
    }
}

internal class TestableRadioPanel : RadioPanel
{
    public TestableRadioPanel(int slot) : base(NullHidDeviceAdapter.Instance, slot) { }
}
