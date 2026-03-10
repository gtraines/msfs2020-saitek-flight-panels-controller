namespace SaitekMSFS.Core.Enums;

/// <summary>
/// LED positions on the Pro Flight Switch Panel (PZ55).
/// </summary>
public enum SwitchPanelLed
{
    /// <summary>Landing gear N (nose) LED.</summary>
    GearNose = 0,

    /// <summary>Landing gear L (left main) LED.</summary>
    GearLeft = 1,

    /// <summary>Landing gear R (right main) LED.</summary>
    GearRight = 2,
}

/// <summary>
/// State of a landing gear LED on the Switch Panel.
/// </summary>
public enum SwitchPanelLedState
{
    /// <summary>LED is off.</summary>
    Off = 0,

    /// <summary>LED is lit green (gear down and locked).</summary>
    Green = 1,

    /// <summary>LED is lit red (gear in transit or unsafe).</summary>
    Red = 2,
}
