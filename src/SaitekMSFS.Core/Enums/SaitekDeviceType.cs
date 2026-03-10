namespace SaitekMSFS.Core.Enums;

/// <summary>
/// Identifies the type of Saitek panel device.
/// </summary>
public enum SaitekDeviceType
{
    Unknown = 0,

    /// <summary>Pro Flight Radio Panel (PZ69).</summary>
    RadioPanel,

    /// <summary>Pro Flight Multi Panel (PZ70).</summary>
    MultiPanel,

    /// <summary>Pro Flight Switch Panel (PZ55).</summary>
    SwitchPanel,
}
