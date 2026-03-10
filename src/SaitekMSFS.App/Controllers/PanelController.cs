using SaitekMSFS.Core.Devices;
using SaitekMSFS.Core.Enums;
using SaitekMSFS.Core.Mapping;
using SaitekMSFS.Core.Services;

namespace SaitekMSFS.App.Controllers;

/// <summary>
/// Main controller that bridges Saitek panel input events with simulator actions
/// via the active <see cref="MappingProfile"/>.
///
/// Usage:
///   1. Construct with a <see cref="DeviceManager"/>, <see cref="ProfileManager"/>,
///      and <see cref="IFlightSimService"/>.
///   2. Call <see cref="Start"/> to begin processing events.
///   3. Call <see cref="Stop"/> or <see cref="Dispose"/> to clean up.
/// </summary>
public sealed class PanelController : IDisposable
{
    private readonly DeviceManager _deviceManager;
    private readonly ProfileManager _profileManager;
    private readonly IFlightSimService _simService;
    private bool _disposed;

    public PanelController(
        DeviceManager deviceManager,
        ProfileManager profileManager,
        IFlightSimService simService)
    {
        _deviceManager = deviceManager ?? throw new ArgumentNullException(nameof(deviceManager));
        _profileManager = profileManager ?? throw new ArgumentNullException(nameof(profileManager));
        _simService = simService ?? throw new ArgumentNullException(nameof(simService));
    }

    /// <summary>Wire up event handlers and start processing panel input.</summary>
    public void Start()
    {
        _deviceManager.DeviceConnected += OnDeviceConnected;
        _deviceManager.DeviceDisconnected += OnDeviceDisconnected;

        foreach (var device in _deviceManager.Devices)
            WireDevice(device);

        _simService.Connected += OnSimConnected;
        _simService.Disconnected += OnSimDisconnected;
        _simService.SimDataReceived += OnSimDataReceived;

        _simService.Connect();
    }

    /// <summary>Unwire event handlers and stop processing.</summary>
    public void Stop()
    {
        _deviceManager.DeviceConnected -= OnDeviceConnected;
        _deviceManager.DeviceDisconnected -= OnDeviceDisconnected;

        foreach (var device in _deviceManager.Devices)
            UnwireDevice(device);

        _simService.Disconnect();
        _simService.Connected -= OnSimConnected;
        _simService.Disconnected -= OnSimDisconnected;
        _simService.SimDataReceived -= OnSimDataReceived;
    }

    // ------------------------------------------------------------------ //
    // Device event wiring                                                  //
    // ------------------------------------------------------------------ //

    private void OnDeviceConnected(object? sender, ISaitekDevice device) =>
        WireDevice(device);

    private void OnDeviceDisconnected(object? sender, ISaitekDevice device) =>
        UnwireDevice(device);

    private void WireDevice(ISaitekDevice device)
    {
        device.InputReceived += OnDeviceInput;
    }

    private void UnwireDevice(ISaitekDevice device)
    {
        device.InputReceived -= OnDeviceInput;
    }

    // ------------------------------------------------------------------ //
    // Raw input dispatch                                                   //
    // ------------------------------------------------------------------ //

    private void OnDeviceInput(object? sender, PanelInputEventArgs e)
    {
        if (sender is not ISaitekDevice device) return;

        switch (device.DeviceType)
        {
            case SaitekDeviceType.MultiPanel when device is MultiPanel mp:
                mp.ProcessInput(e.RawBytes);
                break;

            case SaitekDeviceType.SwitchPanel when device is SwitchPanel sp:
                sp.ProcessInput(e.RawBytes);
                break;

            case SaitekDeviceType.RadioPanel when device is RadioPanel rp:
                rp.ProcessInput(e.RawBytes);
                break;
        }
    }

    // ------------------------------------------------------------------ //
    // Typed panel event handlers → profile lookup → sim action            //
    // ------------------------------------------------------------------ //

    /// <summary>
    /// Execute all bindings from the active profile that match the given panel
    /// type, input name, and press direction.
    /// </summary>
    private void ExecuteBindings(string panelType, string inputName, bool onPress)
    {
        var profile = _profileManager.ActiveProfile;
        foreach (var binding in profile.GetBindings(panelType, inputName, onPress))
        {
            ExecuteBinding(binding);
        }
    }

    private void ExecuteBinding(PanelBinding binding)
    {
        switch (binding.ActionType)
        {
            case ActionType.SimEvent:
                if (!string.IsNullOrEmpty(binding.EventName))
                    _simService.SendEvent(binding.EventName, binding.EventData);
                break;

            case ActionType.SimVariable:
                if (!string.IsNullOrEmpty(binding.VariableName))
                    _simService.RequestVariable(binding.VariableName, "number");
                break;

            case ActionType.KeyStroke:
                // KeyStroke delivery is platform-specific.
                // On Windows, use SendKeys or SendInput via P/Invoke.
                if (!string.IsNullOrEmpty(binding.KeyStroke))
                    SendKeysToActiveWindow(binding.KeyStroke);
                break;
        }
    }

    // ------------------------------------------------------------------ //
    // Sim event handlers                                                   //
    // ------------------------------------------------------------------ //

    private void OnSimConnected(object? sender, EventArgs e)
    {
        // Subscribe to sim variables needed for display updates.
        SubscribeDisplayVariables();
    }

    private void OnSimDisconnected(object? sender, EventArgs e)
    {
        // Clear all panel displays to indicate disconnection.
        ClearPanelDisplays();
    }

    private void OnSimDataReceived(object? sender, SimDataReceivedEventArgs e)
    {
        UpdateDisplays(e.VariableName, e.Value);
    }

    // ------------------------------------------------------------------ //
    // Display management                                                   //
    // ------------------------------------------------------------------ //

    private void SubscribeDisplayVariables()
    {
        _simService.RequestVariable(SimVariables.Com1ActiveFrequency, "MHz");
        _simService.RequestVariable(SimVariables.Com1StandbyFrequency, "MHz");
        _simService.RequestVariable(SimVariables.Com2ActiveFrequency, "MHz");
        _simService.RequestVariable(SimVariables.Com2StandbyFrequency, "MHz");
        _simService.RequestVariable(SimVariables.Nav1ActiveFrequency, "MHz");
        _simService.RequestVariable(SimVariables.Nav1StandbyFrequency, "MHz");
        _simService.RequestVariable(SimVariables.ApHeadingLockDir, "degrees");
        _simService.RequestVariable(SimVariables.ApAltitudeLockVar, "feet");
        _simService.RequestVariable(SimVariables.GearHandlePosition, "bool");
        _simService.RequestVariable(SimVariables.GearNosePosition, "percent");
        _simService.RequestVariable(SimVariables.GearLeftPosition, "percent");
        _simService.RequestVariable(SimVariables.GearRightPosition, "percent");
    }

    private readonly Dictionary<string, double> _simValues = new(StringComparer.OrdinalIgnoreCase);

    private void UpdateDisplays(string variableName, double value)
    {
        _simValues[variableName] = value;

        // Update Radio Panel(s)
        foreach (var device in _deviceManager.Devices.OfType<RadioPanel>())
        {
            UpdateRadioPanelDisplay(device);
        }

        // Update Multi Panel
        foreach (var device in _deviceManager.Devices.OfType<MultiPanel>())
        {
            UpdateMultiPanelDisplay(device);
        }

        // Update Switch Panel LEDs
        foreach (var device in _deviceManager.Devices.OfType<SwitchPanel>())
        {
            UpdateSwitchPanelLeds(device);
        }
    }

    private void UpdateRadioPanelDisplay(RadioPanel panel)
    {
        string FormatFreq(string var, string fallback) =>
            _simValues.TryGetValue(var, out double v) ? FormatFrequency(v) : fallback;

        switch (panel.UpperMode)
        {
            case RadioPanelMode.Com1:
                panel.SetDisplay(
                    upperActive: FormatFreq(SimVariables.Com1ActiveFrequency, "-----"),
                    upperStandby: FormatFreq(SimVariables.Com1StandbyFrequency, "-----"),
                    lowerActive: FormatFreq(SimVariables.Com2ActiveFrequency, "-----"),
                    lowerStandby: FormatFreq(SimVariables.Com2StandbyFrequency, "-----"));
                break;

            case RadioPanelMode.Nav1:
            case RadioPanelMode.Nav2:
                panel.SetDisplay(
                    upperActive: FormatFreq(SimVariables.Nav1ActiveFrequency, "-----"),
                    upperStandby: FormatFreq(SimVariables.Nav1StandbyFrequency, "-----"),
                    lowerActive: FormatFreq(SimVariables.Nav2ActiveFrequency, "-----"),
                    lowerStandby: "     ");
                break;

            default:
                // For ADF, DME, XPDR show mode name as placeholder
                panel.SetDisplay(panel.UpperMode.ToString().PadLeft(5), "-----",
                                 panel.LowerMode.ToString().PadLeft(5), "-----");
                break;
        }
    }

    private void UpdateMultiPanelDisplay(MultiPanel panel)
    {
        if (_simValues.TryGetValue(SimVariables.ApHeadingLockDir, out double hdg))
            panel.SetDisplay($"{(int)hdg:D3}");
    }

    private void UpdateSwitchPanelLeds(SwitchPanel panel)
    {
        double nose = _simValues.GetValueOrDefault(SimVariables.GearNosePosition, -1);
        double left = _simValues.GetValueOrDefault(SimVariables.GearLeftPosition, -1);
        double right = _simValues.GetValueOrDefault(SimVariables.GearRightPosition, -1);

        panel.SetGearLed(SwitchPanelLed.GearNose, GearLedState(nose));
        panel.SetGearLed(SwitchPanelLed.GearLeft, GearLedState(left));
        panel.SetGearLed(SwitchPanelLed.GearRight, GearLedState(right));
    }

    private static SwitchPanelLedState GearLedState(double position)
    {
        if (position < 0) return SwitchPanelLedState.Off;          // unknown
        if (position >= 100.0) return SwitchPanelLedState.Green;   // down and locked
        if (position <= 0.0) return SwitchPanelLedState.Off;       // fully up
        return SwitchPanelLedState.Red;                             // in transit
    }

    private void ClearPanelDisplays()
    {
        foreach (var rp in _deviceManager.Devices.OfType<RadioPanel>())
            rp.SetDisplay("     ", "     ", "     ", "     ");

        foreach (var mp in _deviceManager.Devices.OfType<MultiPanel>())
            mp.SetDisplay("     ");

        foreach (var sp in _deviceManager.Devices.OfType<SwitchPanel>())
            sp.SetAllGearLeds(SwitchPanelLedState.Off, SwitchPanelLedState.Off, SwitchPanelLedState.Off);
    }

    // ------------------------------------------------------------------ //
    // Keyboard simulation (Windows-specific)                               //
    // ------------------------------------------------------------------ //

    private static void SendKeysToActiveWindow(string keys)
    {
        // SendKeys is only available on Windows (.NET Framework / net8.0-windows).
        // This is a no-op on unsupported platforms.
#if WINDOWS
        try { System.Windows.Forms.SendKeys.SendWait(keys); }
        catch { }
#else
        _ = keys; // suppress unused-variable warning on non-Windows
#endif
    }

    // ------------------------------------------------------------------ //

    /// <summary>
    /// Format a frequency value (in MHz as returned by SimConnect) to a 5-char display string.
    /// Uses integer BCD representation: 118.750 MHz → "11875".
    /// </summary>
    private static string FormatFrequency(double mhz)
    {
        if (mhz <= 0) return "-----";
        // Convert MHz to a 5-digit integer: 118.750 → 11875
        int bcd = (int)Math.Round(mhz * 100.0);
        return bcd.ToString("D5");
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;
        Stop();
        _disposed = true;
    }
}
