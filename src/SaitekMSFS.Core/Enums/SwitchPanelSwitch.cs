namespace SaitekMSFS.Core.Enums;

/// <summary>
/// Represents each switch and toggle on the Pro Flight Switch Panel (PZ55).
/// Bit positions in the 3-byte HID input report.
/// </summary>
[Flags]
public enum SwitchPanelSwitch : uint
{
    None = 0,

    // Master switches
    /// <summary>Battery Master switch.</summary>
    BatMaster = 1u << 0,

    /// <summary>Alternator Master switch.</summary>
    AltMaster = 1u << 1,

    /// <summary>Avionics Master switch.</summary>
    AvionicsMaster = 1u << 2,

    /// <summary>Fuel Pump switch.</summary>
    FuelPump = 1u << 3,

    /// <summary>De-Ice switch.</summary>
    DeIce = 1u << 4,

    /// <summary>Pitot Heat switch.</summary>
    PitotHeat = 1u << 5,

    // Lights
    /// <summary>Cowl Flaps switch.</summary>
    CowlFlaps = 1u << 6,

    /// <summary>Panel Lights switch.</summary>
    PanelLights = 1u << 7,

    /// <summary>Beacon Lights switch.</summary>
    BeaconLights = 1u << 8,

    /// <summary>Nav (Navigation) Lights switch.</summary>
    NavLights = 1u << 9,

    /// <summary>Strobe Lights switch.</summary>
    StrobeLights = 1u << 10,

    /// <summary>Taxi Lights switch.</summary>
    TaxiLights = 1u << 11,

    /// <summary>Landing Lights switch.</summary>
    LandingLights = 1u << 12,

    // Magneto / Engine
    /// <summary>Magneto switch: Right position.</summary>
    MagnetoRight = 1u << 13,

    /// <summary>Magneto switch: Left position.</summary>
    MagnetoLeft = 1u << 14,

    /// <summary>Magneto switch: Both position.</summary>
    MagnetoBoth = 1u << 15,

    /// <summary>Magneto switch: Start position.</summary>
    MagnetoStart = 1u << 16,

    /// <summary>Magneto switch: Off position.</summary>
    MagnetoOff = 1u << 17,

    // Landing gear
    /// <summary>Landing Gear lever: UP position.</summary>
    GearUp = 1u << 18,

    /// <summary>Landing Gear lever: DOWN position.</summary>
    GearDown = 1u << 19,
}
