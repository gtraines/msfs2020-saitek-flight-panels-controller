using HidSharp;
using SaitekMSFS.Core.Constants;
using SaitekMSFS.Core.Enums;

namespace SaitekMSFS.Core.Devices;

/// <summary>
/// Represents a Saitek Pro Flight Radio Panel (PZ69).
/// Reads rotary knob and switch states; can update the dual 5-digit LCD displays.
/// Up to two Radio Panels can be used simultaneously (slot 1 and slot 2).
/// </summary>
public class RadioPanel : SaitekDeviceBase
{
    private uint _previousState;

    /// <summary>Which slot (1 or 2) this panel occupies when two panels are in use.</summary>
    public int Slot { get; }

    /// <summary>Current mode selected on the upper frequency selector dial.</summary>
    public RadioPanelMode UpperMode { get; private set; } = RadioPanelMode.Com1;

    /// <summary>Current mode selected on the lower frequency selector dial.</summary>
    public RadioPanelMode LowerMode { get; private set; } = RadioPanelMode.Com1;

    public RadioPanel(HidDevice hidDevice, int slot = 1)
        : base(hidDevice, SaitekDeviceType.RadioPanel)
    {
        Slot = slot;
    }

    /// <summary>Constructor for testing with a null/mock HID adapter.</summary>
    internal RadioPanel(IHidDeviceAdapter adapter, int slot = 1)
        : base(adapter, SaitekDeviceType.RadioPanel)
    {
        Slot = slot;
    }

    /// <inheritdoc/>
    public override string DisplayName => $"Pro Flight Radio Panel (PZ69) – Slot {Slot}";

    /// <summary>
    /// Raised whenever a knob or selector switch changes on this panel.
    /// </summary>
    public event EventHandler<RadioPanelKnobEventArgs>? KnobChanged;

    /// <summary>
    /// Parse the raw 3-byte input and fire <see cref="KnobChanged"/> for each changed input.
    /// Also updates <see cref="UpperMode"/> and <see cref="LowerMode"/> from mode-selector bits.
    /// </summary>
    public void ProcessInput(byte[] rawBytes)
    {
        if (rawBytes == null || rawBytes.Length < SaitekConstants.HidReportSize)
            return;

        uint current = (uint)(rawBytes[0] | (rawBytes[1] << 8) | (rawBytes[2] << 16));
        uint changed = current ^ _previousState;
        if (changed == 0)
        {
            _previousState = current;
            return;
        }

        // Update mode selectors first
        UpperMode = DetectMode(current,
            RadioPanelKnob.UpperModeSelectorCom1,
            RadioPanelKnob.UpperModeSelectorCom2,
            RadioPanelKnob.UpperModeSelectorNav1,
            RadioPanelKnob.UpperModeSelectorNav2,
            RadioPanelKnob.UpperModeSelectorAdf,
            RadioPanelKnob.UpperModeSelectorDme,
            RadioPanelKnob.UpperModeSelectorXpdr);

        LowerMode = DetectMode(current,
            RadioPanelKnob.LowerModeSelectorCom1,
            RadioPanelKnob.LowerModeSelectorCom2,
            RadioPanelKnob.LowerModeSelectorNav1,
            RadioPanelKnob.LowerModeSelectorNav2,
            RadioPanelKnob.LowerModeSelectorAdf,
            RadioPanelKnob.LowerModeSelectorDme,
            RadioPanelKnob.LowerModeSelectorXpdr);

        foreach (RadioPanelKnob knob in Enum.GetValues<RadioPanelKnob>())
        {
            if (knob == RadioPanelKnob.None) continue;
            if ((changed & (uint)knob) != 0)
            {
                bool isOn = (current & (uint)knob) != 0;
                KnobChanged?.Invoke(this, new RadioPanelKnobEventArgs(knob, isOn, UpperMode, LowerMode));
            }
        }

        _previousState = current;
    }

    // ------------------------------------------------------------------ //
    // Display                                                              //
    // ------------------------------------------------------------------ //

    /// <summary>
    /// Update the Radio Panel's two 5-digit LCD rows.
    /// The display has an upper-active, upper-standby, lower-active, lower-standby layout.
    /// Each field is 5 characters wide.
    /// </summary>
    public void SetDisplay(string upperActive, string upperStandby,
                           string lowerActive, string lowerStandby)
    {
        var report = new byte[SaitekConstants.RadioPanelLcdReportSize];
        report[0] = 0x00; // Report ID

        // Byte layout (per Saitek protocol):
        //   Byte 1:  0x0B  start marker
        //   Bytes 2-6:  upper-right (standby)  – displayed right to left
        //   Bytes 7-11: upper-left  (active)   – displayed right to left
        //   Bytes 12-16: lower-right (standby)
        //   Bytes 17-21: lower-left  (active)
        //   Byte 22: 0xFF  end marker
        report[1] = 0x0B;
        WriteFreqChars(report, 2, upperStandby);
        WriteFreqChars(report, 7, upperActive);
        WriteFreqChars(report, 12, lowerStandby);
        WriteFreqChars(report, 17, lowerActive);
        report[22] = 0xFF;

        WriteReport(report);
    }

    // ------------------------------------------------------------------ //
    // Helpers                                                              //
    // ------------------------------------------------------------------ //

    private static RadioPanelMode DetectMode(uint state,
        RadioPanelKnob com1, RadioPanelKnob com2,
        RadioPanelKnob nav1, RadioPanelKnob nav2,
        RadioPanelKnob adf, RadioPanelKnob dme, RadioPanelKnob xpdr)
    {
        if ((state & (uint)com1) != 0) return RadioPanelMode.Com1;
        if ((state & (uint)com2) != 0) return RadioPanelMode.Com2;
        if ((state & (uint)nav1) != 0) return RadioPanelMode.Nav1;
        if ((state & (uint)nav2) != 0) return RadioPanelMode.Nav2;
        if ((state & (uint)adf) != 0) return RadioPanelMode.Adf;
        if ((state & (uint)dme) != 0) return RadioPanelMode.Dme;
        if ((state & (uint)xpdr) != 0) return RadioPanelMode.Xpdr;
        return RadioPanelMode.Com1; // default
    }

    private static void WriteFreqChars(byte[] report, int offset, string text)
    {
        if (text == null) text = string.Empty;
        // Truncate to last 5 characters if longer, then left-pad with spaces to exactly 5.
        if (text.Length > 5) text = text.Substring(text.Length - 5);
        string padded = text.PadLeft(5);
        for (int i = 0; i < 5; i++)
        {
            report[offset + i] = (byte)padded[i];
        }
    }
}

/// <summary>
/// Event args for a Radio Panel knob or selector change.
/// </summary>
public class RadioPanelKnobEventArgs : EventArgs
{
    public RadioPanelKnobEventArgs(RadioPanelKnob knob, bool isOn,
        RadioPanelMode upperMode, RadioPanelMode lowerMode)
    {
        Knob = knob;
        IsOn = isOn;
        UpperMode = upperMode;
        LowerMode = lowerMode;
    }

    public RadioPanelKnob Knob { get; }
    public bool IsOn { get; }
    public RadioPanelMode UpperMode { get; }
    public RadioPanelMode LowerMode { get; }
}
