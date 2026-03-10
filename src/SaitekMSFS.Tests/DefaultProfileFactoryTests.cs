using SaitekMSFS.Core.Mapping;
using SaitekMSFS.Core.Services;
using Xunit;

namespace SaitekMSFS.Tests;

public class DefaultProfileFactoryTests
{
    [Fact]
    public void Create_ReturnsNonEmptyProfile()
    {
        var profile = DefaultProfileFactory.Create("Test");
        Assert.NotNull(profile);
        Assert.Equal("Test", profile.Name);
        Assert.NotEmpty(profile.Bindings);
    }

    [Fact]
    public void Create_ContainsMultiPanelBindings()
    {
        var profile = DefaultProfileFactory.Create();
        var multi = profile.Bindings.Where(b => b.PanelType == "MultiPanel").ToList();
        Assert.NotEmpty(multi);
    }

    [Fact]
    public void Create_ContainsSwitchPanelBindings()
    {
        var profile = DefaultProfileFactory.Create();
        var sw = profile.Bindings.Where(b => b.PanelType == "SwitchPanel").ToList();
        Assert.NotEmpty(sw);
    }

    [Fact]
    public void Create_ContainsRadioPanelBindings()
    {
        var profile = DefaultProfileFactory.Create();
        var radio = profile.Bindings.Where(b => b.PanelType == "RadioPanel").ToList();
        Assert.NotEmpty(radio);
    }

    [Fact]
    public void Create_ApMasterBinding_HasCorrectEvent()
    {
        var profile = DefaultProfileFactory.Create();
        var apBinding = profile.Bindings.FirstOrDefault(
            b => b.PanelType == "MultiPanel" && b.InputName == "ApMaster");

        Assert.NotNull(apBinding);
        Assert.Equal(ActionType.SimEvent, apBinding!.ActionType);
        Assert.Equal(SimEvents.ApMasterToggle, apBinding.EventName);
    }

    [Fact]
    public void Create_GearUpBinding_HasCorrectEvent()
    {
        var profile = DefaultProfileFactory.Create();
        var gearBinding = profile.Bindings.FirstOrDefault(
            b => b.PanelType == "SwitchPanel" && b.InputName == "GearUp");

        Assert.NotNull(gearBinding);
        Assert.Equal(SimEvents.GearUp, gearBinding!.EventName);
    }

    [Fact]
    public void Create_RadioSwapBinding_HasCorrectEvent()
    {
        var profile = DefaultProfileFactory.Create();
        var swapBinding = profile.Bindings.FirstOrDefault(
            b => b.PanelType == "RadioPanel" && b.InputName == "UpperFreqActStby");

        Assert.NotNull(swapBinding);
        Assert.Equal(SimEvents.Com1RadioSwap, swapBinding!.EventName);
    }

    [Fact]
    public void Create_AllBindings_HaveNonEmptyInputName()
    {
        var profile = DefaultProfileFactory.Create();
        Assert.All(profile.Bindings, b => Assert.False(string.IsNullOrEmpty(b.InputName)));
    }
    [Fact]
    public void Create_LightSwitches_HaveBothOnAndOffBindings()
    {
        var profile = DefaultProfileFactory.Create();

        // All light switches should have both ON (press) and OFF (release) bindings
        var navLightsOn = profile.GetBindings("SwitchPanel", "NavLights", onPress: true).ToList();
        var navLightsOff = profile.GetBindings("SwitchPanel", "NavLights", onPress: false).ToList();

        Assert.Single(navLightsOn);
        Assert.Single(navLightsOff);
        Assert.Equal(1u, navLightsOn[0].EventData);
        Assert.Equal(0u, navLightsOff[0].EventData);
    }

    [Fact]
    public void Create_MasterSwitches_HaveBothOnAndOffBindings()
    {
        var profile = DefaultProfileFactory.Create();

        var batOn = profile.GetBindings("SwitchPanel", "BatMaster", onPress: true).ToList();
        var batOff = profile.GetBindings("SwitchPanel", "BatMaster", onPress: false).ToList();

        Assert.Single(batOn);
        Assert.Single(batOff);
    }

    [Fact]
    public void Create_SimEventBindings_HaveNonEmptyEventName()
    {
        var profile = DefaultProfileFactory.Create();
        var simEvents = profile.Bindings.Where(b => b.ActionType == ActionType.SimEvent);
        Assert.All(simEvents, b => Assert.False(string.IsNullOrEmpty(b.EventName)));
    }
}
