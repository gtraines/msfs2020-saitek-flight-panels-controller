using HidSharp;

namespace SaitekMSFS.Core.Devices;

/// <summary>
/// Abstraction over a USB HID device. Allows mocking in tests without requiring
/// a physical USB device.
/// </summary>
public interface IHidDeviceAdapter
{
    /// <summary>Unique device path / identifier.</summary>
    string DevicePath { get; }

    /// <summary>Open the device for reading and writing. Returns false on failure.</summary>
    bool TryOpen(out IHidStreamAdapter? stream);
}

/// <summary>
/// Abstraction over an open HID device stream.
/// </summary>
public interface IHidStreamAdapter : IDisposable
{
    int ReadTimeout { get; set; }

    /// <summary>
    /// Read bytes from the device into <paramref name="buffer"/>.
    /// Returns the number of bytes read.
    /// </summary>
    int Read(byte[] buffer);

    /// <summary>Write bytes to the device.</summary>
    void Write(byte[] data);

    /// <summary>Close the stream.</summary>
    void Close();
}

/// <summary>
/// Production wrapper around <see cref="HidDevice"/> and <see cref="HidStream"/>.
/// </summary>
internal sealed class HidDeviceAdapter : IHidDeviceAdapter
{
    private readonly HidDevice _device;

    public HidDeviceAdapter(HidDevice device) =>
        _device = device ?? throw new ArgumentNullException(nameof(device));

    public string DevicePath => _device.DevicePath;

    public bool TryOpen(out IHidStreamAdapter? stream)
    {
        if (_device.TryOpen(out HidStream? s))
        {
            stream = new HidStreamAdapter(s);
            return true;
        }
        stream = null;
        return false;
    }
}

/// <summary>
/// Production wrapper around <see cref="HidStream"/>.
/// </summary>
internal sealed class HidStreamAdapter : IHidStreamAdapter
{
    private readonly HidStream _stream;

    public HidStreamAdapter(HidStream stream) =>
        _stream = stream ?? throw new ArgumentNullException(nameof(stream));

    public int ReadTimeout
    {
        get => _stream.ReadTimeout;
        set => _stream.ReadTimeout = value;
    }

    public int Read(byte[] buffer) => _stream.Read(buffer);
    public void Write(byte[] data) => _stream.Write(data);
    public void Close() => _stream.Close();
    public void Dispose() => _stream.Dispose();
}

/// <summary>
/// Null-object adapter that silently ignores all reads and writes.
/// Used in unit tests when no physical HID device is present.
/// </summary>
public sealed class NullHidDeviceAdapter : IHidDeviceAdapter
{
    public static readonly NullHidDeviceAdapter Instance = new();

    public string DevicePath => "NULL_DEVICE";

    public bool TryOpen(out IHidStreamAdapter? stream)
    {
        stream = NullHidStreamAdapter.Instance;
        return true;
    }
}

/// <summary>
/// Null-object stream that blocks reads (returns 0 bytes) and discards writes.
/// Used in unit tests.
/// </summary>
public sealed class NullHidStreamAdapter : IHidStreamAdapter
{
    public static readonly NullHidStreamAdapter Instance = new();

    private readonly CancellationTokenSource _cts = new();

    public int ReadTimeout { get; set; } = Timeout.Infinite;

    public int Read(byte[] buffer)
    {
        // Block until Close() is called to simulate an idle device.
        try { _cts.Token.WaitHandle.WaitOne(); }
        catch (ObjectDisposedException) { }
        return 0;
    }

    public void Write(byte[] data) { /* discard */ }

    public void Close() => _cts.Cancel();

    public void Dispose() => _cts.Dispose();
}
