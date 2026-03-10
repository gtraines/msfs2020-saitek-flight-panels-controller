using HidSharp;
using SaitekMSFS.Core.Constants;
using SaitekMSFS.Core.Enums;

namespace SaitekMSFS.Core.Devices;

/// <summary>
/// Represents the Saitek Pro Flight Switch Panel (PZ55).
/// Reads toggle switches and can control the three landing-gear LEDs (N/L/R).
/// </summary>
public class SwitchPanel : SaitekDeviceBase
{
    private uint _previousState;

    // LED byte bit positions:
    //   Nose  green = bit 0, red = bit 1
    //   Left  green = bit 2, red = bit 3
    //   Right green = bit 4, red = bit 5
    private static readonly int[] GreenBits = { 0, 2, 4 };
    private static readonly int[] RedBits = { 1, 3, 5 };

    private byte _ledByte;

    public SwitchPanel(HidDevice hidDevice)
        : base(hidDevice, SaitekDeviceType.SwitchPanel)
    {
    }

    /// <summary>Constructor for testing with a null/mock HID adapter.</summary>
    internal SwitchPanel(IHidDeviceAdapter adapter)
        : base(adapter, SaitekDeviceType.SwitchPanel)
    {
    }

    /// <inheritdoc/>
    public override string DisplayName => "Pro Flight Switch Panel (PZ55)";

    /// <summary>
    /// Raised whenever a switch changes state.
    /// </summary>
    public event EventHandler<SwitchPanelSwitchEventArgs>? SwitchChanged;

    /// <summary>
    /// Parse the raw 3-byte input and fire <see cref="SwitchChanged"/> for changed bits.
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

        foreach (SwitchPanelSwitch sw in Enum.GetValues<SwitchPanelSwitch>())
        {
            if (sw == SwitchPanelSwitch.None) continue;
            if ((changed & (uint)sw) != 0)
            {
                bool isOn = (current & (uint)sw) != 0;
                SwitchChanged?.Invoke(this, new SwitchPanelSwitchEventArgs(sw, isOn));
            }
        }

        _previousState = current;
    }

    /// <summary>
    /// Set the state of one landing-gear LED.
    /// </summary>
    public void SetGearLed(SwitchPanelLed led, SwitchPanelLedState state)
    {
        int idx = (int)led;
        if (idx < 0 || idx > 2) return;

        // Clear both bits for this LED
        _ledByte &= (byte)~((1 << GreenBits[idx]) | (1 << RedBits[idx]));

        switch (state)
        {
            case SwitchPanelLedState.Green:
                _ledByte |= (byte)(1 << GreenBits[idx]);
                break;
            case SwitchPanelLedState.Red:
                _ledByte |= (byte)(1 << RedBits[idx]);
                break;
        }

        SendLeds();
    }

    /// <summary>
    /// Set all three landing-gear LEDs at once.
    /// </summary>
    public void SetAllGearLeds(SwitchPanelLedState nose, SwitchPanelLedState left, SwitchPanelLedState right)
    {
        SetGearLed(SwitchPanelLed.GearNose, nose);
        SetGearLed(SwitchPanelLed.GearLeft, left);
        SetGearLed(SwitchPanelLed.GearRight, right);
    }

    private void SendLeds()
    {
        var report = new byte[SaitekConstants.SwitchPanelLedReportSize];
        report[0] = 0x00;   // Report ID
        report[1] = _ledByte;
        WriteReport(report);
    }
}

/// <summary>
/// Event arguments for a Switch Panel toggle change.
/// </summary>
public class SwitchPanelSwitchEventArgs : EventArgs
{
    public SwitchPanelSwitchEventArgs(SwitchPanelSwitch sw, bool isOn)
    {
        Switch = sw;
        IsOn = isOn;
    }

    public SwitchPanelSwitch Switch { get; }
    public bool IsOn { get; }
}
