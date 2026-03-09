using System.Text.Json.Serialization;

namespace SaitekMSFS.Core.Mapping;

/// <summary>
/// Maps a single panel input (button press, switch flip, or knob turn)
/// to one or more simulator actions.
/// </summary>
public class PanelBinding
{
    /// <summary>
    /// Human-readable name for this binding (e.g. "AP Master Toggle").
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The panel type this binding applies to.
    /// Accepted values: "MultiPanel", "SwitchPanel", "RadioPanel".
    /// </summary>
    public string PanelType { get; set; } = string.Empty;

    /// <summary>
    /// For RadioPanel: 1 or 2 (upper or lower radio slot).
    /// Ignored for other panel types.
    /// </summary>
    public int RadioSlot { get; set; } = 1;

    /// <summary>
    /// The name of the input that triggers this binding.
    /// For MultiPanel: name of a <see cref="Enums.MultiPanelSwitch"/> member.
    /// For SwitchPanel: name of a <see cref="Enums.SwitchPanelSwitch"/> member.
    /// For RadioPanel: name of a <see cref="Enums.RadioPanelKnob"/> member.
    /// </summary>
    public string InputName { get; set; } = string.Empty;

    /// <summary>
    /// Whether the binding fires on the rising edge (switch ON / button pressed)
    /// or the falling edge (switch OFF / button released).
    /// </summary>
    public bool OnPress { get; set; } = true;

    /// <summary>Type of action to execute when triggered.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ActionType ActionType { get; set; } = ActionType.SimEvent;

    /// <summary>
    /// SimConnect event name when <see cref="ActionType"/> is <see cref="ActionType.SimEvent"/>.
    /// </summary>
    public string? EventName { get; set; }

    /// <summary>
    /// Optional data payload for the SimConnect event (e.g. frequency in BCD).
    /// </summary>
    public uint EventData { get; set; }

    /// <summary>
    /// SimConnect variable name when <see cref="ActionType"/> is <see cref="ActionType.SimVariable"/>.
    /// </summary>
    public string? VariableName { get; set; }

    /// <summary>
    /// Value to write when <see cref="ActionType"/> is <see cref="ActionType.SimVariable"/>.
    /// </summary>
    public double VariableValue { get; set; }

    /// <summary>
    /// Key combination string when <see cref="ActionType"/> is <see cref="ActionType.KeyStroke"/>.
    /// Uses standard .NET SendKeys syntax (e.g. "^a" for Ctrl+A).
    /// </summary>
    public string? KeyStroke { get; set; }
}
