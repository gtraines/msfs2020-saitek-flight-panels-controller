namespace SaitekMSFS.Core.Enums;

/// <summary>
/// Represents each switch and knob on the Pro Flight Multi Panel (PZ70).
/// Bit positions in the 3-byte HID report.
/// </summary>
[Flags]
public enum MultiPanelSwitch : uint
{
    None = 0,

    // Row 1: Mode selector (ALT, VS, IAS, HDG, CRS)
    /// <summary>ALT mode button.</summary>
    Alt = 1u << 0,

    /// <summary>VS (Vertical Speed) mode button.</summary>
    Vs = 1u << 1,

    /// <summary>IAS (Indicated Air Speed) mode button.</summary>
    Ias = 1u << 2,

    /// <summary>HDG (Heading) mode button.</summary>
    Hdg = 1u << 3,

    /// <summary>CRS (Course) mode button.</summary>
    Crs = 1u << 4,

    // Autopilot engagement buttons
    /// <summary>AP (Autopilot Master) button.</summary>
    ApMaster = 1u << 5,

    /// <summary>HDG HOLD button.</summary>
    HdgHold = 1u << 6,

    /// <summary>NAV mode button.</summary>
    Nav = 1u << 7,

    /// <summary>IAS HOLD button.</summary>
    IasHold = 1u << 8,

    /// <summary>ALT HOLD button.</summary>
    AltHold = 1u << 9,

    /// <summary>REV (Back Course) button.</summary>
    Rev = 1u << 10,

    /// <summary>APR (Approach) button.</summary>
    Apr = 1u << 11,

    /// <summary>A/T (Auto Throttle) button.</summary>
    At = 1u << 12,

    /// <summary>FLC (Flight Level Change) button.</summary>
    Flc = 1u << 13,

    // Main knob encoder (increment/decrement)
    /// <summary>Main encoder knob, increment (turn right).</summary>
    KnobPlus = 1u << 14,

    /// <summary>Main encoder knob, decrement (turn left).</summary>
    KnobMinus = 1u << 15,

    // Flap lever
    /// <summary>Flap lever UP position.</summary>
    FlapsUp = 1u << 16,

    /// <summary>Flap lever DOWN position.</summary>
    FlapsDown = 1u << 17,

    // Trim wheel (not available on all models)
    /// <summary>Trim wheel, increment (nose down).</summary>
    TrimWheelPlus = 1u << 18,

    /// <summary>Trim wheel, decrement (nose up).</summary>
    TrimWheelMinus = 1u << 19,

    // Auto throttle disconnect
    /// <summary>AUTO THROTTLE DISC button.</summary>
    AutoThrottleDisc = 1u << 20,
}
