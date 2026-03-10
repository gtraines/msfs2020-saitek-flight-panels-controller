namespace SaitekMSFS.Core.Services;

/// <summary>
/// Event arguments carrying data received from the flight simulator.
/// </summary>
public class SimDataReceivedEventArgs : EventArgs
{
    public SimDataReceivedEventArgs(string variableName, double value)
    {
        VariableName = variableName;
        Value = value;
    }

    /// <summary>The SimConnect variable name (e.g. "COM ACTIVE FREQUENCY:1").</summary>
    public string VariableName { get; }

    /// <summary>The current value of the variable.</summary>
    public double Value { get; }
}

/// <summary>
/// Abstraction over the flight simulator connection (SimConnect for MSFS 2020).
/// Allows mocking in tests and graceful degradation when the sim is not running.
/// </summary>
public interface IFlightSimService : IDisposable
{
    /// <summary>Returns true when an active connection to the simulator exists.</summary>
    bool IsConnected { get; }

    /// <summary>
    /// Attempt to open a connection to the simulator.
    /// Raises <see cref="Connected"/> on success.
    /// </summary>
    void Connect();

    /// <summary>Close the connection to the simulator.</summary>
    void Disconnect();

    /// <summary>
    /// Transmit a named simulator event (e.g. "COM_STBY_RADIO_SET") with an optional data payload.
    /// </summary>
    /// <param name="eventName">SimConnect event name or MSFS key event name.</param>
    /// <param name="data">Optional unsigned 32-bit payload (frequency BCD, etc.).</param>
    void SendEvent(string eventName, uint data = 0);

    /// <summary>
    /// Request periodic updates for a simulator variable.
    /// Updates are delivered via <see cref="SimDataReceived"/>.
    /// </summary>
    /// <param name="variableName">SimConnect variable name (e.g. "COM ACTIVE FREQUENCY:1").</param>
    /// <param name="units">Unit string (e.g. "MHz", "feet", "bool").</param>
    void RequestVariable(string variableName, string units);

    /// <summary>Raised once when the connection to the simulator is established.</summary>
    event EventHandler Connected;

    /// <summary>Raised when the simulator disconnects or the session ends.</summary>
    event EventHandler Disconnected;

    /// <summary>Raised whenever a subscribed simulator variable changes value.</summary>
    event EventHandler<SimDataReceivedEventArgs> SimDataReceived;
}
