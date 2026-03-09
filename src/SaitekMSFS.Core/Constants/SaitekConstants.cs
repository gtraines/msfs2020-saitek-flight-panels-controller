namespace SaitekMSFS.Core.Constants;

/// <summary>
/// USB hardware constants for Saitek flight panels.
/// </summary>
public static class SaitekConstants
{
    /// <summary>USB Vendor ID for Saitek / Logitech flight panels.</summary>
    public const int VendorId = 0x06A3;

    /// <summary>USB Product ID for the Pro Flight Radio Panel (PZ69).</summary>
    public const int RadioPanelProductId = 0x0D05;

    /// <summary>USB Product ID for the Pro Flight Multi Panel (PZ70).</summary>
    public const int MultiPanelProductId = 0x0D06;

    /// <summary>USB Product ID for the Pro Flight Switch Panel (PZ55).</summary>
    public const int SwitchPanelProductId = 0x0D67;

    /// <summary>HID report size for panel input.</summary>
    public const int HidReportSize = 3;

    /// <summary>Number of bytes in a radio panel LCD report (1 report byte + 13 data bytes).</summary>
    public const int RadioPanelLcdReportSize = 23;

    /// <summary>Number of bytes in the switch panel LED output report.</summary>
    public const int SwitchPanelLedReportSize = 2;

    /// <summary>Number of bytes in the multi panel LCD output report.</summary>
    public const int MultiPanelLcdReportSize = 13;
}
