namespace SaitekMSFS.Core.Services;

/// <summary>
/// Well-known SimConnect variable names used with MSFS 2020.
/// These are the standard SimConnect variable names as documented in the MSFS SDK.
/// </summary>
public static class SimVariables
{
    // --- COM radios ---
    public const string Com1ActiveFrequency = "COM ACTIVE FREQUENCY:1";
    public const string Com1StandbyFrequency = "COM STANDBY FREQUENCY:1";
    public const string Com2ActiveFrequency = "COM ACTIVE FREQUENCY:2";
    public const string Com2StandbyFrequency = "COM STANDBY FREQUENCY:2";

    // --- NAV radios ---
    public const string Nav1ActiveFrequency = "NAV ACTIVE FREQUENCY:1";
    public const string Nav1StandbyFrequency = "NAV STANDBY FREQUENCY:1";
    public const string Nav2ActiveFrequency = "NAV ACTIVE FREQUENCY:2";
    public const string Nav2StandbyFrequency = "NAV STANDBY FREQUENCY:2";

    // --- ADF ---
    public const string Adf1ActiveFrequency = "ADF ACTIVE FREQUENCY:1";
    public const string Adf1StandbyFrequency = "ADF STANDBY FREQUENCY:1";

    // --- Transponder ---
    public const string TransponderCode = "TRANSPONDER CODE:1";
    public const string TransponderState = "TRANSPONDER STATE:1";

    // --- Autopilot ---
    public const string ApMaster = "AUTOPILOT MASTER";
    public const string ApHeadingLock = "AUTOPILOT HEADING LOCK";
    public const string ApHeadingLockDir = "AUTOPILOT HEADING LOCK DIR";
    public const string ApAltitudeLock = "AUTOPILOT ALTITUDE LOCK";
    public const string ApAltitudeLockVar = "AUTOPILOT ALTITUDE LOCK VAR";
    public const string ApVerticalSpeed = "AUTOPILOT VERTICAL HOLD VAR";
    public const string ApAirspeedHold = "AUTOPILOT AIRSPEED HOLD";
    public const string ApAirspeedHoldVar = "AUTOPILOT AIRSPEED HOLD VAR";
    public const string ApNavLock = "AUTOPILOT NAV1 LOCK";
    public const string ApApproachHold = "AUTOPILOT APPROACH HOLD";
    public const string ApFlightDirectorActive = "AUTOPILOT FLIGHT DIRECTOR ACTIVE";
    public const string ApBackCourseHold = "AUTOPILOT BACKCOURSE HOLD";
    public const string ApFlcOn = "AUTOPILOT FLIGHT LEVEL CHANGE";
    public const string ApAutoThrottleArm = "AUTOPILOT THROTTLE ARM";
    public const string ApVerticalHold = "AUTOPILOT VERTICAL HOLD";

    // --- Electrical / engine ---
    public const string MasterBattery = "ELECTRICAL MASTER BATTERY";
    public const string AvionicsMasterSwitch = "AVIONICS MASTER SWITCH";
    public const string FuelPumpSwitch = "GENERAL ENG FUEL PUMP SWITCH:1";
    public const string AlternatorSwitch = "GENERAL ENG MASTER ALTERNATOR:1";

    // --- Lights ---
    public const string LightBeacon = "LIGHT BEACON";
    public const string LightNav = "LIGHT NAV";
    public const string LightStrobe = "LIGHT STROBE";
    public const string LightTaxi = "LIGHT TAXI";
    public const string LightLanding = "LIGHT LANDING";
    public const string LightPanel = "LIGHT PANEL";

    // --- Landing gear ---
    public const string GearHandlePosition = "GEAR HANDLE POSITION";
    public const string GearNosePosition = "GEAR CENTER POSITION";
    public const string GearLeftPosition = "GEAR LEFT POSITION";
    public const string GearRightPosition = "GEAR RIGHT POSITION";

    // --- Flaps ---
    public const string FlapsHandleIndex = "FLAPS HANDLE INDEX";
    public const string FlapsHandlePercent = "FLAPS HANDLE PERCENT";

    // --- Misc ---
    public const string PitotHeat = "PITOT HEAT";
    public const string AntiIcingOnOff = "STRUCTURAL DEICE SWITCH";
}
