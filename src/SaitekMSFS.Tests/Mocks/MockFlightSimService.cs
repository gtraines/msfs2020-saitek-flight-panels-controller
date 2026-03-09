using SaitekMSFS.Core.Services;

namespace SaitekMSFS.Tests.Mocks;

/// <summary>
/// In-memory mock implementation of <see cref="IFlightSimService"/> for unit tests.
/// </summary>
public class MockFlightSimService : IFlightSimService
{
    public bool IsConnected { get; private set; }

    public List<(string EventName, uint Data)> SentEvents { get; } = new();
    public List<(string VariableName, string Units)> RequestedVariables { get; } = new();

    public event EventHandler? Connected;
    public event EventHandler? Disconnected;
    public event EventHandler<SimDataReceivedEventArgs>? SimDataReceived;

    public void Connect()
    {
        IsConnected = true;
        Connected?.Invoke(this, EventArgs.Empty);
    }

    public void Disconnect()
    {
        IsConnected = false;
        Disconnected?.Invoke(this, EventArgs.Empty);
    }

    public void SendEvent(string eventName, uint data = 0)
    {
        SentEvents.Add((eventName, data));
    }

    public void RequestVariable(string variableName, string units)
    {
        RequestedVariables.Add((variableName, units));
    }

    /// <summary>Simulate the simulator pushing a variable update.</summary>
    public void RaiseSimDataReceived(string variableName, double value)
    {
        SimDataReceived?.Invoke(this, new SimDataReceivedEventArgs(variableName, value));
    }

    public void Dispose() { }
}
