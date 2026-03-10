using HidSharp;
using SaitekMSFS.Core.Constants;
using SaitekMSFS.Core.Enums;

namespace SaitekMSFS.Core.Devices;

/// <summary>
/// Discovers connected Saitek flight panels via USB HID and creates the appropriate
/// device objects. Handles panel hot-plug and removal events.
/// </summary>
public sealed class DeviceManager : IDisposable
{
    private readonly List<ISaitekDevice> _devices = new();
    private readonly object _lock = new();
    private bool _disposed;

    public DeviceManager() { }

    /// <summary>Raised when a new Saitek panel is connected.</summary>
    public event EventHandler<ISaitekDevice>? DeviceConnected;

    /// <summary>Raised when a Saitek panel is disconnected.</summary>
    public event EventHandler<ISaitekDevice>? DeviceDisconnected;

    /// <summary>All currently connected panels.</summary>
    public IReadOnlyList<ISaitekDevice> Devices
    {
        get
        {
            lock (_lock)
                return _devices.ToList().AsReadOnly();
        }
    }

    /// <summary>
    /// Scan for connected Saitek panels and open them.
    /// Call this once at startup.
    /// </summary>
    public void Initialize()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        var found = EnumerateDevices();
        lock (_lock)
        {
            foreach (var device in found)
            {
                _devices.Add(device);
                try { device.Open(); } catch { /* log and continue */ }
                DeviceConnected?.Invoke(this, device);
            }
        }

        // Subscribe to HidSharp device change notifications
        DeviceList.Local.Changed += OnHidDeviceListChanged;
    }

    /// <summary>
    /// Stop monitoring and close all open devices.
    /// </summary>
    public void Shutdown()
    {
        DeviceList.Local.Changed -= OnHidDeviceListChanged;
        lock (_lock)
        {
            foreach (var device in _devices)
            {
                device.Close();
                device.Dispose();
            }
            _devices.Clear();
        }
    }

    // ------------------------------------------------------------------ //
    // Private helpers                                                      //
    // ------------------------------------------------------------------ //

    private static IEnumerable<ISaitekDevice> EnumerateDevices()
    {
        var devices = new List<ISaitekDevice>();
        var hidDeviceList = DeviceList.Local;

        int radioPanelSlot = 1;

        foreach (var hid in hidDeviceList.GetHidDevices(SaitekConstants.VendorId))
        {
            ISaitekDevice? device = hid.ProductID switch
            {
                SaitekConstants.RadioPanelProductId =>
                    new RadioPanel(hid, radioPanelSlot),

                SaitekConstants.MultiPanelProductId =>
                    new MultiPanel(hid),

                SaitekConstants.SwitchPanelProductId =>
                    new SwitchPanel(hid),

                _ => null,
            };

            if (device != null)
            {
                if (device is RadioPanel)
                    radioPanelSlot++;
                devices.Add(device);
            }
        }

        return devices;
    }

    private void OnHidDeviceListChanged(object? sender, DeviceListChangedEventArgs e)
    {
        // Re-enumerate and add any newly connected Saitek devices
        var current = EnumerateDevices();

        lock (_lock)
        {
            var existingIds = _devices.Select(d => d.DeviceId).ToHashSet();

            foreach (var newDevice in current)
            {
                if (!existingIds.Contains(newDevice.DeviceId))
                {
                    _devices.Add(newDevice);
                    try { newDevice.Open(); } catch { /* log */ }
                    DeviceConnected?.Invoke(this, newDevice);
                }
            }

            var currentIds = current.Select(d => d.DeviceId).ToHashSet();
            var removed = _devices.Where(d => !currentIds.Contains(d.DeviceId)).ToList();
            foreach (var gone in removed)
            {
                _devices.Remove(gone);
                gone.Close();
                gone.Dispose();
                DeviceDisconnected?.Invoke(this, gone);
            }
        }
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;
        Shutdown();
        _disposed = true;
    }
}
