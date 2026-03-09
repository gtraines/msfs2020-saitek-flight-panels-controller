using SaitekMSFS.Core.Enums;
using SaitekMSFS.Core.Services;

namespace SaitekMSFS.Core.Mapping;

/// <summary>
/// Creates a sensible default mapping profile for generic MSFS 2020 aircraft.
/// Covers autopilot, radio, switch panel, and multi-panel controls.
/// </summary>
public static class DefaultProfileFactory
{
    /// <summary>Build and return the default profile.</summary>
    public static MappingProfile Create(string name = "Default")
    {
        var profile = new MappingProfile
        {
            Name = name,
            Description = "Default bindings for generic MSFS 2020 aircraft",
        };

        AddMultiPanelBindings(profile);
        AddSwitchPanelBindings(profile);
        AddRadioPanelBindings(profile);

        return profile;
    }

    // ------------------------------------------------------------------ //
    // Multi Panel                                                          //
    // ------------------------------------------------------------------ //
    private static void AddMultiPanelBindings(MappingProfile p)
    {
        // Autopilot Master toggle
        p.Bindings.Add(SimEventBinding("MultiPanel", nameof(MultiPanelSwitch.ApMaster), SimEvents.ApMasterToggle, "AP Master Toggle"));

        // Heading hold
        p.Bindings.Add(SimEventBinding("MultiPanel", nameof(MultiPanelSwitch.HdgHold), SimEvents.ApHeadingToggle, "AP Heading Hold"));

        // NAV1 hold
        p.Bindings.Add(SimEventBinding("MultiPanel", nameof(MultiPanelSwitch.Nav), SimEvents.ApNavToggle, "AP NAV Hold"));

        // Approach hold
        p.Bindings.Add(SimEventBinding("MultiPanel", nameof(MultiPanelSwitch.Apr), SimEvents.ApApproachToggle, "AP Approach Hold"));

        // Back course
        p.Bindings.Add(SimEventBinding("MultiPanel", nameof(MultiPanelSwitch.Rev), SimEvents.ApBackCourseToggle, "AP Back Course"));

        // Altitude hold
        p.Bindings.Add(SimEventBinding("MultiPanel", nameof(MultiPanelSwitch.AltHold), SimEvents.ApAltToggle, "AP Altitude Hold"));

        // IAS hold
        p.Bindings.Add(SimEventBinding("MultiPanel", nameof(MultiPanelSwitch.IasHold), SimEvents.ApAirspeedToggle, "AP IAS Hold"));

        // FLC
        p.Bindings.Add(SimEventBinding("MultiPanel", nameof(MultiPanelSwitch.Flc), SimEvents.ApFlcToggle, "AP Flight Level Change"));

        // Auto-throttle
        p.Bindings.Add(SimEventBinding("MultiPanel", nameof(MultiPanelSwitch.At), SimEvents.AutoThrottleArm, "Auto Throttle Arm"));

        // Knob increment – by default mapped to heading bug when HDG mode active
        p.Bindings.Add(SimEventBinding("MultiPanel", nameof(MultiPanelSwitch.KnobPlus), SimEvents.ApHeadingBugInc, "Heading Bug Increase"));
        p.Bindings.Add(SimEventBinding("MultiPanel", nameof(MultiPanelSwitch.KnobMinus), SimEvents.ApHeadingBugDec, "Heading Bug Decrease"));

        // Flaps
        p.Bindings.Add(SimEventBinding("MultiPanel", nameof(MultiPanelSwitch.FlapsUp), SimEvents.FlapsUp, "Flaps Up"));
        p.Bindings.Add(SimEventBinding("MultiPanel", nameof(MultiPanelSwitch.FlapsDown), SimEvents.FlapsDown, "Flaps Down"));
    }

    // ------------------------------------------------------------------ //
    // Switch Panel                                                         //
    // ------------------------------------------------------------------ //
    private static void AddSwitchPanelBindings(MappingProfile p)
    {
        // Landing gear
        p.Bindings.Add(SimEventBinding("SwitchPanel", nameof(SwitchPanelSwitch.GearUp), SimEvents.GearUp, "Gear Up", onPress: true));
        p.Bindings.Add(SimEventBinding("SwitchPanel", nameof(SwitchPanelSwitch.GearDown), SimEvents.GearDown, "Gear Down", onPress: true));

        // Lights
        // Lights – each is a toggle switch that needs both ON (press) and OFF (release) bindings
        p.Bindings.Add(new PanelBinding
        {
            Name = "Beacon Lights ON",
            PanelType = "SwitchPanel",
            InputName = nameof(SwitchPanelSwitch.BeaconLights),
            OnPress = true,
            ActionType = ActionType.SimEvent,
            EventName = SimEvents.BeaconLightsSet,
            EventData = 1,
        });
        p.Bindings.Add(new PanelBinding
        {
            Name = "Beacon Lights OFF",
            PanelType = "SwitchPanel",
            InputName = nameof(SwitchPanelSwitch.BeaconLights),
            OnPress = false,
            ActionType = ActionType.SimEvent,
            EventName = SimEvents.BeaconLightsSet,
            EventData = 0,
        });

        AddOnOffBindings(p, "SwitchPanel", nameof(SwitchPanelSwitch.NavLights), SimEvents.NavLightsSet, "Nav Lights");
        AddOnOffBindings(p, "SwitchPanel", nameof(SwitchPanelSwitch.StrobeLights), SimEvents.StrobeLightsSet, "Strobe Lights");
        AddOnOffBindings(p, "SwitchPanel", nameof(SwitchPanelSwitch.TaxiLights), SimEvents.TaxiLightsSet, "Taxi Lights");
        AddOnOffBindings(p, "SwitchPanel", nameof(SwitchPanelSwitch.LandingLights), SimEvents.LandingLightsSet, "Landing Lights");

        // Master switches
        AddOnOffBindings(p, "SwitchPanel", nameof(SwitchPanelSwitch.BatMaster), SimEvents.MasterBatterySet, "Battery Master");
        AddOnOffBindings(p, "SwitchPanel", nameof(SwitchPanelSwitch.AvionicsMaster), SimEvents.AvionicsMasterSet, "Avionics Master");
        p.Bindings.Add(SimEventBinding("SwitchPanel", nameof(SwitchPanelSwitch.FuelPump), SimEvents.FuelPump, "Fuel Pump Toggle"));

        // Magneto
        p.Bindings.Add(SimEventBinding("SwitchPanel", nameof(SwitchPanelSwitch.MagnetoOff), SimEvents.MagnetoOff, "Magneto Off"));
        p.Bindings.Add(SimEventBinding("SwitchPanel", nameof(SwitchPanelSwitch.MagnetoRight), SimEvents.MagnetoRight, "Magneto Right"));
        p.Bindings.Add(SimEventBinding("SwitchPanel", nameof(SwitchPanelSwitch.MagnetoLeft), SimEvents.MagnetoLeft, "Magneto Left"));
        p.Bindings.Add(SimEventBinding("SwitchPanel", nameof(SwitchPanelSwitch.MagnetoBoth), SimEvents.MagnetoBoth, "Magneto Both"));
        p.Bindings.Add(SimEventBinding("SwitchPanel", nameof(SwitchPanelSwitch.MagnetoStart), SimEvents.StarterSet, "Starter"));

        // Misc
        AddOnOffBindings(p, "SwitchPanel", nameof(SwitchPanelSwitch.PitotHeat), SimEvents.PitotHeatSet, "Pitot Heat");
        AddOnOffBindings(p, "SwitchPanel", nameof(SwitchPanelSwitch.DeIce), SimEvents.AntiIceSet, "De-Ice");
    }

    // ------------------------------------------------------------------ //
    // Radio Panel                                                          //
    // ------------------------------------------------------------------ //
    private static void AddRadioPanelBindings(MappingProfile p)
    {
        // Upper row: COM1 large/small knobs and swap
        p.Bindings.Add(SimEventBinding("RadioPanel", nameof(RadioPanelKnob.UpperLargeKnobIncrease), SimEvents.Com1RadioWholeInc, "COM1 Whole Inc"));
        p.Bindings.Add(SimEventBinding("RadioPanel", nameof(RadioPanelKnob.UpperLargeKnobDecrease), SimEvents.Com1RadioWholeDec, "COM1 Whole Dec"));
        p.Bindings.Add(SimEventBinding("RadioPanel", nameof(RadioPanelKnob.UpperSmallKnobIncrease), SimEvents.Com1RadioFractInc, "COM1 Fract Inc"));
        p.Bindings.Add(SimEventBinding("RadioPanel", nameof(RadioPanelKnob.UpperSmallKnobDecrease), SimEvents.Com1RadioFractDec, "COM1 Fract Dec"));
        p.Bindings.Add(SimEventBinding("RadioPanel", nameof(RadioPanelKnob.UpperFreqActStby), SimEvents.Com1RadioSwap, "COM1 Active/Stby Swap"));

        // Lower row: COM2 knobs and swap
        p.Bindings.Add(SimEventBinding("RadioPanel", nameof(RadioPanelKnob.LowerLargeKnobIncrease), SimEvents.Com2RadioWholeInc, "COM2 Whole Inc"));
        p.Bindings.Add(SimEventBinding("RadioPanel", nameof(RadioPanelKnob.LowerLargeKnobDecrease), SimEvents.Com2RadioWholeDec, "COM2 Whole Dec"));
        p.Bindings.Add(SimEventBinding("RadioPanel", nameof(RadioPanelKnob.LowerSmallKnobIncrease), SimEvents.Com2RadioFractInc, "COM2 Fract Inc"));
        p.Bindings.Add(SimEventBinding("RadioPanel", nameof(RadioPanelKnob.LowerSmallKnobDecrease), SimEvents.Com2RadioFractDec, "COM2 Fract Dec"));
        p.Bindings.Add(SimEventBinding("RadioPanel", nameof(RadioPanelKnob.LowerFreqActStby), SimEvents.Com2RadioSwap, "COM2 Active/Stby Swap"));
    }

    // ------------------------------------------------------------------ //
    // Helpers                                                              //
    // ------------------------------------------------------------------ //
    private static PanelBinding SimEventBinding(
        string panelType, string inputName, string eventName, string name,
        bool onPress = true, uint data = 0) =>
        new()
        {
            Name = name,
            PanelType = panelType,
            InputName = inputName,
            OnPress = onPress,
            ActionType = ActionType.SimEvent,
            EventName = eventName,
            EventData = data,
        };

    /// <summary>
    /// Add both ON (press, data=1) and OFF (release, data=0) bindings for a toggle switch
    /// that drives a SimConnect set event (e.g. BEACON_LIGHTS_SET).
    /// </summary>
    private static void AddOnOffBindings(MappingProfile p,
        string panelType, string inputName, string eventName, string name)
    {
        p.Bindings.Add(new PanelBinding
        {
            Name = $"{name} ON",
            PanelType = panelType,
            InputName = inputName,
            OnPress = true,
            ActionType = ActionType.SimEvent,
            EventName = eventName,
            EventData = 1,
        });
        p.Bindings.Add(new PanelBinding
        {
            Name = $"{name} OFF",
            PanelType = panelType,
            InputName = inputName,
            OnPress = false,
            ActionType = ActionType.SimEvent,
            EventName = eventName,
            EventData = 0,
        });
    }
}
