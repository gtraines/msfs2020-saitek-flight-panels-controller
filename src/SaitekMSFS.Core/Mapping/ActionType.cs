namespace SaitekMSFS.Core.Mapping;

/// <summary>
/// Describes what action type a panel binding triggers.
/// </summary>
public enum ActionType
{
    /// <summary>Transmit a SimConnect key event.</summary>
    SimEvent,

    /// <summary>Set a SimConnect simulation variable directly.</summary>
    SimVariable,

    /// <summary>Emit keyboard key strokes to the active window.</summary>
    KeyStroke,
}
