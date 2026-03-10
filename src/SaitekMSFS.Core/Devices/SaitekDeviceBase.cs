using HidSharp;
using SaitekMSFS.Core.Constants;
using SaitekMSFS.Core.Enums;

namespace SaitekMSFS.Core.Devices;

/// <summary>
/// Base class for all Saitek panel HID devices.
/// Manages the HID device lifecycle and a background read loop.
/// Accepts an <see cref="IHidDeviceAdapter"/> so that it can be used in unit tests
/// without a physical USB device (pass <see cref="NullHidDeviceAdapter.Instance"/>).
/// </summary>
public abstract class SaitekDeviceBase : ISaitekDevice
{
    private readonly IHidDeviceAdapter _hidDevice;
    private IHidStreamAdapter? _stream;
    private Thread? _readThread;
    private volatile bool _running;
    private bool _disposed;

    /// <summary>Constructor accepting a real HidSharp device (production use).</summary>
    protected SaitekDeviceBase(HidDevice hidDevice, SaitekDeviceType deviceType)
        : this(new HidDeviceAdapter(hidDevice), deviceType) { }

    /// <summary>Constructor accepting an adapter (enables testing with a null/mock adapter).</summary>
    protected SaitekDeviceBase(IHidDeviceAdapter hidDevice, SaitekDeviceType deviceType)
    {
        _hidDevice = hidDevice ?? throw new ArgumentNullException(nameof(hidDevice));
        DeviceType = deviceType;
        DeviceId = hidDevice.DevicePath;
    }

    /// <inheritdoc/>
    public string DeviceId { get; }

    /// <inheritdoc/>
    public SaitekDeviceType DeviceType { get; }

    /// <inheritdoc/>
    public abstract string DisplayName { get; }

    /// <inheritdoc/>
    public bool IsOpen => _stream != null && _running;

    /// <inheritdoc/>
    public event EventHandler<PanelInputEventArgs>? InputReceived;

    /// <inheritdoc/>
    public void Open()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (IsOpen) return;

        if (!_hidDevice.TryOpen(out _stream))
            throw new InvalidOperationException($"Unable to open HID device: {DeviceId}");

        _stream!.ReadTimeout = Timeout.Infinite;
        _running = true;
        _readThread = new Thread(ReadLoop)
        {
            IsBackground = true,
            Name = $"HID-{DeviceType}-Reader",
        };
        _readThread.Start();
    }

    /// <inheritdoc/>
    public void Close()
    {
        _running = false;
        _stream?.Close();
        _stream = null;
    }

    /// <summary>
    /// Write an output report to the panel (e.g. LCD display or LED update).
    /// </summary>
    protected void WriteReport(byte[] data)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_stream == null) return;
        try
        {
            _stream.Write(data);
        }
        catch (Exception ex) when (ex is IOException or ObjectDisposedException)
        {
            // Device was disconnected – suppress and let the read loop detect it
        }
    }

    private void ReadLoop()
    {
        var buffer = new byte[SaitekConstants.HidReportSize + 1]; // +1 for report ID
        while (_running)
        {
            try
            {
                int bytesRead = _stream!.Read(buffer);
                if (bytesRead >= SaitekConstants.HidReportSize)
                {
                    // HidSharp may include or exclude the report-ID byte depending on the device.
                    // We normalize to exactly HidReportSize bytes of data.
                    int offset = (buffer[0] == 0x00) ? 1 : 0;
                    int available = bytesRead - offset;
                    if (available >= SaitekConstants.HidReportSize)
                    {
                        var data = new byte[SaitekConstants.HidReportSize];
                        Array.Copy(buffer, offset, data, 0, SaitekConstants.HidReportSize);
                        OnInputReceived(data);
                    }
                }
            }
            catch (Exception ex) when (ex is IOException or ObjectDisposedException or TimeoutException)
            {
                // Device disconnected or stream closed
                break;
            }
        }
    }

    private void OnInputReceived(byte[] data)
    {
        InputReceived?.Invoke(this, new PanelInputEventArgs(data));
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed) return;
        if (disposing)
        {
            Close();
            _stream?.Dispose();
        }
        _disposed = true;
    }
}
