using SaitekMSFS.Core.Enums;

namespace SaitekMSFS.Core.Devices;

/// <summary>
/// Event arguments carrying the raw HID input bytes from a Saitek panel.
/// </summary>
public class PanelInputEventArgs : EventArgs
{
    public PanelInputEventArgs(byte[] rawBytes)
    {
        RawBytes = rawBytes ?? throw new ArgumentNullException(nameof(rawBytes));
    }

    /// <summary>Raw 3-byte HID input report (without the report ID byte).</summary>
    public byte[] RawBytes { get; }
}

/// <summary>
/// Common interface for all Saitek flight panel devices.
/// </summary>
public interface ISaitekDevice : IDisposable
{
    /// <summary>Unique identifier for this device instance (USB path).</summary>
    string DeviceId { get; }

    /// <summary>Type of this panel.</summary>
    SaitekDeviceType DeviceType { get; }

    /// <summary>Human-readable panel name.</summary>
    string DisplayName { get; }

    /// <summary>True when the underlying HID device is open and reading.</summary>
    bool IsOpen { get; }

    /// <summary>Open the HID device and start reading input.</summary>
    void Open();

    /// <summary>Stop reading and close the HID device.</summary>
    void Close();

    /// <summary>Raised whenever the panel reports new input data.</summary>
    event EventHandler<PanelInputEventArgs> InputReceived;
}
