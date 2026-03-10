namespace SaitekMSFS.Core.Enums;

/// <summary>
/// Identifies the active radio mode selected on the Radio Panel (PZ69).
/// The upper and lower dials can each be independently set.
/// </summary>
public enum RadioPanelMode
{
    Com1 = 0,
    Com2,
    Nav1,
    Nav2,
    Adf,
    Dme,
    Xpdr,
}

/// <summary>
/// Represents each knob and switch on the Pro Flight Radio Panel (PZ69).
/// Bit positions in the 3-byte HID input report.
/// </summary>
[Flags]
public enum RadioPanelKnob : uint
{
    None = 0,

    // Upper frequency dial (active/standby swap)
    /// <summary>Upper ACT/STBY frequency swap button.</summary>
    UpperFreqActStby = 1u << 0,

    // Upper frequency knobs (inner / outer encoders)
    /// <summary>Upper large (outer) knob, increment (clockwise).</summary>
    UpperLargeKnobIncrease = 1u << 1,

    /// <summary>Upper large (outer) knob, decrement (counter-clockwise).</summary>
    UpperLargeKnobDecrease = 1u << 2,

    /// <summary>Upper small (inner) knob, increment (clockwise).</summary>
    UpperSmallKnobIncrease = 1u << 3,

    /// <summary>Upper small (inner) knob, decrement (counter-clockwise).</summary>
    UpperSmallKnobDecrease = 1u << 4,

    // Lower frequency dial
    /// <summary>Lower ACT/STBY frequency swap button.</summary>
    LowerFreqActStby = 1u << 5,

    // Lower frequency knobs
    /// <summary>Lower large (outer) knob, increment.</summary>
    LowerLargeKnobIncrease = 1u << 6,

    /// <summary>Lower large (outer) knob, decrement.</summary>
    LowerLargeKnobDecrease = 1u << 7,

    /// <summary>Lower small (inner) knob, increment.</summary>
    LowerSmallKnobIncrease = 1u << 8,

    /// <summary>Lower small (inner) knob, decrement.</summary>
    LowerSmallKnobDecrease = 1u << 9,

    // Mode selector (upper)
    /// <summary>Upper mode selector: COM1.</summary>
    UpperModeSelectorCom1 = 1u << 10,

    /// <summary>Upper mode selector: COM2.</summary>
    UpperModeSelectorCom2 = 1u << 11,

    /// <summary>Upper mode selector: NAV1.</summary>
    UpperModeSelectorNav1 = 1u << 12,

    /// <summary>Upper mode selector: NAV2.</summary>
    UpperModeSelectorNav2 = 1u << 13,

    /// <summary>Upper mode selector: ADF.</summary>
    UpperModeSelectorAdf = 1u << 14,

    /// <summary>Upper mode selector: DME.</summary>
    UpperModeSelectorDme = 1u << 15,

    /// <summary>Upper mode selector: XPDR (Transponder).</summary>
    UpperModeSelectorXpdr = 1u << 16,

    // Mode selector (lower)
    /// <summary>Lower mode selector: COM1.</summary>
    LowerModeSelectorCom1 = 1u << 17,

    /// <summary>Lower mode selector: COM2.</summary>
    LowerModeSelectorCom2 = 1u << 18,

    /// <summary>Lower mode selector: NAV1.</summary>
    LowerModeSelectorNav1 = 1u << 19,

    /// <summary>Lower mode selector: NAV2.</summary>
    LowerModeSelectorNav2 = 1u << 20,

    /// <summary>Lower mode selector: ADF.</summary>
    LowerModeSelectorAdf = 1u << 21,

    /// <summary>Lower mode selector: DME.</summary>
    LowerModeSelectorDme = 1u << 22,

    /// <summary>Lower mode selector: XPDR (Transponder).</summary>
    LowerModeSelectorXpdr = 1u << 23,
}
