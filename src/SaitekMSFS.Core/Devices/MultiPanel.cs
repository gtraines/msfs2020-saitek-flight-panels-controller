using HidSharp;
using SaitekMSFS.Core.Constants;
using SaitekMSFS.Core.Enums;

namespace SaitekMSFS.Core.Devices;

/// <summary>
/// Represents the Saitek Pro Flight Multi Panel (PZ70).
/// Reads autopilot and flap switches; can update the 5-character LCD display.
/// </summary>
public class MultiPanel : SaitekDeviceBase
{
    /// <summary>Previous input state – used to detect changed bits.</summary>
    private uint _previousState;

    public MultiPanel(HidDevice hidDevice)
        : base(hidDevice, SaitekDeviceType.MultiPanel)
    {
    }

    /// <summary>Constructor for testing with a null/mock HID adapter.</summary>
    internal MultiPanel(IHidDeviceAdapter adapter)
        : base(adapter, SaitekDeviceType.MultiPanel)
    {
    }

    /// <inheritdoc/>
    public override string DisplayName => "Pro Flight Multi Panel (PZ70)";

    /// <summary>
    /// Raised whenever a button or switch changes state on the Multi Panel.
    /// </summary>
    public event EventHandler<MultiPanelSwitchEventArgs>? SwitchChanged;

    /// <summary>
    /// Parse the 3-byte raw input and fire <see cref="SwitchChanged"/> for each changed bit.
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

        foreach (MultiPanelSwitch sw in Enum.GetValues<MultiPanelSwitch>())
        {
            if (sw == MultiPanelSwitch.None) continue;
            if ((changed & (uint)sw) != 0)
            {
                bool isOn = (current & (uint)sw) != 0;
                SwitchChanged?.Invoke(this, new MultiPanelSwitchEventArgs(sw, isOn));
            }
        }

        _previousState = current;
    }

    /// <summary>
    /// Write a value to the Multi Panel LCD display.
    /// The display shows 5 characters.
    /// </summary>
    /// <param name="text">Up to 5 characters. Padded with spaces if shorter.</param>
    public void SetDisplay(string text)
    {
        if (text == null) text = string.Empty;
        text = text.Length > 5 ? text.Substring(text.Length - 5) : text.PadLeft(5);

        var report = new byte[SaitekConstants.MultiPanelLcdReportSize];
        report[0] = 0x00; // Report ID
        report[1] = 0x0C; // Report start byte

        for (int i = 0; i < 5; i++)
        {
            report[2 + i] = (byte)(i < text.Length ? text[i] : ' ');
        }

        WriteReport(report);
    }
}

/// <summary>
/// Event arguments for a Multi Panel switch state change.
/// </summary>
public class MultiPanelSwitchEventArgs : EventArgs
{
    public MultiPanelSwitchEventArgs(MultiPanelSwitch sw, bool isOn)
    {
        Switch = sw;
        IsOn = isOn;
    }

    /// <summary>Which switch changed.</summary>
    public MultiPanelSwitch Switch { get; }

    /// <summary>True = switch moved to ON; false = switch moved to OFF.</summary>
    public bool IsOn { get; }
}
