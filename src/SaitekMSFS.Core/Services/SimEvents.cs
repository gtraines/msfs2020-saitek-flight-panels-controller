namespace SaitekMSFS.Core.Services;

/// <summary>
/// Well-known SimConnect key events for MSFS 2020.
/// Event names match the K: variable / KEY_EVENT naming used by SimConnect.
/// </summary>
public static class SimEvents
{
    // --- COM radios ---
    public const string Com1RadioSetHz = "COM_RADIO_SET_HZ";
    public const string Com1StbyRadioSetHz = "COM_STBY_RADIO_SET_HZ";
    public const string Com1RadioSwap = "COM_STBY_RADIO_SWAP";
    public const string Com2RadioSetHz = "COM2_RADIO_SET_HZ";
    public const string Com2StbyRadioSetHz = "COM2_STBY_RADIO_SET_HZ";
    public const string Com2RadioSwap = "COM2_RADIO_SWAP";
    public const string Com1RadioFractInc = "COM_RADIO_FRACT_INC";
    public const string Com1RadioFractDec = "COM_RADIO_FRACT_DEC";
    public const string Com1RadioWholeInc = "COM_RADIO_WHOLE_INC";
    public const string Com1RadioWholeDec = "COM_RADIO_WHOLE_DEC";
    public const string Com2RadioFractInc = "COM2_RADIO_FRACT_INC";
    public const string Com2RadioFractDec = "COM2_RADIO_FRACT_DEC";
    public const string Com2RadioWholeInc = "COM2_RADIO_WHOLE_INC";
    public const string Com2RadioWholeDec = "COM2_RADIO_WHOLE_DEC";

    // --- NAV radios ---
    public const string Nav1RadioSet = "NAV1_RADIO_SET";
    public const string Nav1StbySet = "NAV1_STBY_SET";
    public const string Nav1RadioSwap = "NAV1_RADIO_SWAP";
    public const string Nav2RadioSet = "NAV2_RADIO_SET";
    public const string Nav2StbySet = "NAV2_STBY_SET";
    public const string Nav2RadioSwap = "NAV2_RADIO_SWAP";
    public const string Nav1RadioWholeInc = "NAV1_RADIO_WHOLE_INC";
    public const string Nav1RadioWholeDec = "NAV1_RADIO_WHOLE_DEC";
    public const string Nav1RadioFractInc = "NAV1_RADIO_FRACT_INC";
    public const string Nav1RadioFractDec = "NAV1_RADIO_FRACT_DEC";

    // --- ADF ---
    public const string AdfSet = "ADF_SET";
    public const string AdfStbySet = "ADF_STBY_SET";
    public const string AdfSwap = "ADF_CARD_SET";
    public const string AdfWholeInc = "ADF_100_INC";
    public const string AdfWholeDec = "ADF_100_DEC";
    public const string AdfFractInc = "ADF_1_INC";
    public const string AdfFractDec = "ADF_1_DEC";

    // --- Transponder ---
    public const string XpdrSet = "XPNDR_SET";
    public const string XpdrDigit1Inc = "XPNDR_1000_INC";
    public const string XpdrDigit1Dec = "XPNDR_1000_DEC";
    public const string XpdrDigit2Inc = "XPNDR_100_INC";
    public const string XpdrDigit2Dec = "XPNDR_100_DEC";
    public const string XpdrDigit3Inc = "XPNDR_10_INC";
    public const string XpdrDigit3Dec = "XPNDR_10_DEC";
    public const string XpdrDigit4Inc = "XPNDR_1_INC";
    public const string XpdrDigit4Dec = "XPNDR_1_DEC";

    // --- Autopilot ---
    public const string ApMasterSet = "AUTOPILOT_ON";
    public const string ApMasterOff = "AUTOPILOT_OFF";
    public const string ApMasterToggle = "AP_MASTER";
    public const string ApHeadingToggle = "AP_HDG_HOLD";
    public const string ApAltToggle = "AP_ALT_HOLD";
    public const string ApAirspeedToggle = "AP_AIRSPEED_HOLD";
    public const string ApNavToggle = "AP_NAV1_HOLD";
    public const string ApApproachToggle = "AP_APR_HOLD";
    public const string ApBackCourseToggle = "AP_BC_HOLD";
    public const string ApVerticalSpeedToggle = "AP_VS_HOLD";
    public const string ApFlcToggle = "FLIGHT_LEVEL_CHANGE";
    public const string ApHeadingBugInc = "HEADING_BUG_INC";
    public const string ApHeadingBugDec = "HEADING_BUG_DEC";
    public const string ApAltVarInc = "AP_ALT_VAR_INC";
    public const string ApAltVarDec = "AP_ALT_VAR_DEC";
    public const string ApVsVarInc = "AP_VS_VAR_INC";
    public const string ApVsVarDec = "AP_VS_VAR_DEC";
    public const string ApAirspeedVarInc = "AP_SPD_VAR_INC";
    public const string ApAirspeedVarDec = "AP_SPD_VAR_DEC";
    public const string ApCrsVarInc = "VOR1_OBI_INC";
    public const string ApCrsVarDec = "VOR1_OBI_DEC";
    public const string AutoThrottleArm = "AUTO_THROTTLE_ARM";

    // --- Engine / electrical ---
    public const string MasterBatterySet = "MASTER_BATTERY_SET";
    public const string AvionicsMasterSet = "AVIONICS_MASTER_SET";
    public const string FuelPump = "FUEL_PUMP";
    public const string AlternatorSet = "ALTERNATOR_SET";
    public const string MagnetoSet = "MAGNETO_SET";
    public const string MagnetoOff = "MAGNETO_OFF";
    public const string MagnetoRight = "MAGNETO_RIGHT";
    public const string MagnetoLeft = "MAGNETO_LEFT";
    public const string MagnetoBoth = "MAGNETO_BOTH";
    public const string StarterSet = "STARTER_SET";

    // --- Lights ---
    public const string BeaconLightsSet = "BEACON_LIGHTS_SET";
    public const string NavLightsSet = "NAV_LIGHTS_SET";
    public const string StrobeLightsSet = "STROBES_SET";
    public const string TaxiLightsSet = "TAXI_LIGHTS_SET";
    public const string LandingLightsSet = "LANDING_LIGHTS_SET";
    public const string PanelLightsSet = "PANEL_LIGHTS_SET";

    // --- Landing gear ---
    public const string GearUp = "GEAR_UP";
    public const string GearDown = "GEAR_DOWN";
    public const string GearSet = "GEAR_SET";
    public const string GearToggle = "GEAR_TOGGLE";

    // --- Flaps ---
    public const string FlapsInc = "FLAPS_INCR";
    public const string FlapsDec = "FLAPS_DECR";
    public const string FlapsUp = "FLAPS_UP";
    public const string FlapsDown = "FLAPS_DOWN";
    public const string FlapsSet = "FLAPS_SET";

    // --- Misc ---
    public const string PitotHeatSet = "PITOT_HEAT_SET";
    public const string AntiIceSet = "ANTI_ICE_SET";
}
