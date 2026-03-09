using SaitekMSFS.Core.Services;

namespace SaitekMSFS.App.Services;

/// <summary>
/// Implements <see cref="IFlightSimService"/> by wrapping the Microsoft SimConnect SDK.
/// SimConnect is bundled with Microsoft Flight Simulator 2020. The managed wrapper DLL
/// (Microsoft.FlightSimulator.SimConnect.dll) must be present alongside this executable
/// or in the MSFS SDK directory.
///
/// When the simulator is not running or SimConnect is not available, all operations are
/// silently ignored and <see cref="IsConnected"/> returns false.
/// </summary>
public sealed class SimConnectService : IFlightSimService
{
    // SimConnect is loaded at runtime via reflection so the project compiles
    // even when the SimConnect SDK is not installed.
    private static readonly Type? SimConnectType;

    static SimConnectService()
    {
        try
        {
            // The managed SimConnect assembly ships with MSFS or the MSFS SDK.
            // Common locations:
            //   <MSFS install>\SimConnect.dll  (native, NOT the managed one)
            //   <MSFS SDK>\SimConnect SDK\lib\managed\Microsoft.FlightSimulator.SimConnect.dll
            // Check the application directory first, then fall back to a known SDK path.
            var candidates = new[]
            {
                Path.Combine(AppContext.BaseDirectory, "Microsoft.FlightSimulator.SimConnect.dll"),
                @"C:\MSFS SDK\SimConnect SDK\lib\managed\Microsoft.FlightSimulator.SimConnect.dll",
                @"C:\Program Files (x86)\Microsoft Games\Microsoft Flight Simulator\SimConnect.dll",
            };

            foreach (var path in candidates)
            {
                if (!File.Exists(path)) continue;
                try
                {
                    var asm = System.Reflection.Assembly.LoadFrom(path);
                    SimConnectType = asm.GetType("Microsoft.FlightSimulator.SimConnect.SimConnect");
                    if (SimConnectType != null)
                        break;
                }
                catch { }
            }
        }
        catch { }
    }

    private object? _simConnect;
    private bool _disposed;

    /// <inheritdoc/>
    public bool IsConnected { get; private set; }

    /// <inheritdoc/>
    public event EventHandler? Connected;

    /// <inheritdoc/>
    public event EventHandler? Disconnected;

    /// <inheritdoc/>
    public event EventHandler<SimDataReceivedEventArgs>? SimDataReceived;

    /// <inheritdoc/>
    public void Connect()
    {
        if (SimConnectType == null)
        {
            // SimConnect SDK not found – run in demo mode
            return;
        }

        try
        {
            // new SimConnect("MSFS Saitek Controller", IntPtr.Zero, 0x0402, null, 0)
            _simConnect = Activator.CreateInstance(
                SimConnectType,
                "MSFS Saitek Controller",
                IntPtr.Zero,
                0x0402u,
                null,
                0);

            if (_simConnect != null)
            {
                // Wire up OnRecvOpen and OnRecvQuit
                var onRecvOpen = SimConnectType.GetEvent("OnRecvOpen");
                var onRecvQuit = SimConnectType.GetEvent("OnRecvQuit");

                if (onRecvOpen != null)
                {
                    var openDelegate = Delegate.CreateDelegate(
                        onRecvOpen.EventHandlerType!,
                        this,
                        nameof(OnSimConnectOpen));
                    onRecvOpen.AddEventHandler(_simConnect, openDelegate);
                }

                if (onRecvQuit != null)
                {
                    var quitDelegate = Delegate.CreateDelegate(
                        onRecvQuit.EventHandlerType!,
                        this,
                        nameof(OnSimConnectQuit));
                    onRecvQuit.AddEventHandler(_simConnect, quitDelegate);
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"SimConnect connect failed: {ex.Message}");
        }
    }

    /// <inheritdoc/>
    public void Disconnect()
    {
        if (_simConnect == null) return;
        try
        {
            SimConnectType?.GetMethod("Dispose")?.Invoke(_simConnect, null);
        }
        catch { }
        finally
        {
            _simConnect = null;
            IsConnected = false;
        }
    }

    /// <inheritdoc/>
    public void SendEvent(string eventName, uint data = 0)
    {
        if (!IsConnected || _simConnect == null) return;

        try
        {
            // NOTE: Full SimConnect integration requires event ID registration via
            // MapClientEventToSimEvent and TransmitClientEvent. The managed wrapper
            // does not support straightforward P/Invoke-style calls via reflection
            // because it relies on WndProc message dispatching.
            //
            // A complete production implementation should:
            //   1. Host a hidden message window (CreateWindowEx / DefWindowProc)
            //   2. Register event groups and map named events to client IDs
            //   3. Call TransmitClientEvent with the registered IDs
            //
            // For full integration, reference Microsoft.FlightSimulator.SimConnect.dll
            // from the MSFS SDK and use the managed API directly.  See README for details.
            System.Diagnostics.Debug.WriteLine($"SendEvent stub: {eventName} data={data}");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"SendEvent({eventName}) failed: {ex.Message}");
        }
    }

    /// <inheritdoc/>
    public void RequestVariable(string variableName, string units)
    {
        if (!IsConnected || _simConnect == null) return;

        try
        {
            // In a full implementation, AddToDataDefinition + RegisterDataDefineStruct
            // would be called here, followed by RequestDataOnSimObject.
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"RequestVariable({variableName}) failed: {ex.Message}");
        }
    }

    // ------------------------------------------------------------------ //
    // SimConnect callbacks (called via reflection delegate binding)        //
    // ------------------------------------------------------------------ //

    private void OnSimConnectOpen(object? sender, object? data)
    {
        IsConnected = true;
        Connected?.Invoke(this, EventArgs.Empty);
    }

    private void OnSimConnectQuit(object? sender, object? data)
    {
        IsConnected = false;
        Disconnected?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Raise a data-received event (called from SimConnect data callbacks).
    /// </summary>
    internal void RaiseSimDataReceived(string variableName, double value)
    {
        SimDataReceived?.Invoke(this, new SimDataReceivedEventArgs(variableName, value));
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;
        Disconnect();
        _disposed = true;
    }
}
