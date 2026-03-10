using SaitekMSFS.Core.Mapping;
using SaitekMSFS.Core.Services;
using Xunit;

namespace SaitekMSFS.Tests;

public class MappingProfileTests
{
    [Fact]
    public void NewProfile_HasEmptyBindings()
    {
        var profile = new MappingProfile();
        Assert.Empty(profile.Bindings);
    }

    [Fact]
    public void ToJson_ProducesValidJson()
    {
        var profile = new MappingProfile { Name = "TestProfile" };
        var json = profile.ToJson();
        Assert.Contains("TestProfile", json);
    }

    [Fact]
    public void FromJson_RoundTrips_Name()
    {
        var original = new MappingProfile { Name = "RoundTrip", Description = "desc" };
        var json = original.ToJson();
        var restored = MappingProfile.FromJson(json);

        Assert.NotNull(restored);
        Assert.Equal("RoundTrip", restored!.Name);
        Assert.Equal("desc", restored.Description);
    }

    [Fact]
    public void FromJson_RoundTrips_Bindings()
    {
        var profile = new MappingProfile { Name = "WithBindings" };
        profile.Bindings.Add(new PanelBinding
        {
            Name = "AP Toggle",
            PanelType = "MultiPanel",
            InputName = "ApMaster",
            OnPress = true,
            ActionType = ActionType.SimEvent,
            EventName = SimEvents.ApMasterToggle,
        });

        var json = profile.ToJson();
        var restored = MappingProfile.FromJson(json);

        Assert.NotNull(restored);
        Assert.Single(restored!.Bindings);
        Assert.Equal("AP Toggle", restored.Bindings[0].Name);
        Assert.Equal(ActionType.SimEvent, restored.Bindings[0].ActionType);
        Assert.Equal(SimEvents.ApMasterToggle, restored.Bindings[0].EventName);
    }

    [Fact]
    public void FromJson_ReturnsNull_ForEmptyString()
    {
        var result = MappingProfile.FromJson(string.Empty);
        Assert.Null(result);
    }

    [Fact]
    public void FromJson_ReturnsNull_ForNullOrWhitespace()
    {
        Assert.Null(MappingProfile.FromJson("   "));
    }

    [Fact]
    public void GetBindings_ReturnsMatchingBindings()
    {
        var profile = new MappingProfile();
        profile.Bindings.Add(new PanelBinding
        {
            PanelType = "MultiPanel",
            InputName = "ApMaster",
            OnPress = true,
            ActionType = ActionType.SimEvent,
            EventName = "AP_MASTER",
        });
        profile.Bindings.Add(new PanelBinding
        {
            PanelType = "SwitchPanel",
            InputName = "GearDown",
            OnPress = true,
            ActionType = ActionType.SimEvent,
            EventName = "GEAR_DOWN",
        });

        var results = profile.GetBindings("MultiPanel", "ApMaster", onPress: true).ToList();
        Assert.Single(results);
        Assert.Equal("AP_MASTER", results[0].EventName);
    }

    [Fact]
    public void GetBindings_IsCaseInsensitive()
    {
        var profile = new MappingProfile();
        profile.Bindings.Add(new PanelBinding
        {
            PanelType = "MultiPanel",
            InputName = "ApMaster",
            OnPress = true,
            ActionType = ActionType.SimEvent,
            EventName = "AP_MASTER",
        });

        var results = profile.GetBindings("multipanel", "apmaster", onPress: true).ToList();
        Assert.Single(results);
    }

    [Fact]
    public void GetBindings_RespectsOnPress()
    {
        var profile = new MappingProfile();
        profile.Bindings.Add(new PanelBinding
        {
            PanelType = "SwitchPanel",
            InputName = "BatMaster",
            OnPress = true,
            EventName = "MASTER_BATTERY_SET",
            ActionType = ActionType.SimEvent,
            EventData = 1,
        });
        profile.Bindings.Add(new PanelBinding
        {
            PanelType = "SwitchPanel",
            InputName = "BatMaster",
            OnPress = false,
            EventName = "MASTER_BATTERY_SET",
            ActionType = ActionType.SimEvent,
            EventData = 0,
        });

        var press = profile.GetBindings("SwitchPanel", "BatMaster", onPress: true).ToList();
        var release = profile.GetBindings("SwitchPanel", "BatMaster", onPress: false).ToList();

        Assert.Single(press);
        Assert.Equal(1u, press[0].EventData);

        Assert.Single(release);
        Assert.Equal(0u, release[0].EventData);
    }

    [Fact]
    public void GetBindings_EmptyProfile_ReturnsEmpty()
    {
        var profile = new MappingProfile();
        Assert.Empty(profile.GetBindings("MultiPanel", "ApMaster", onPress: true));
    }

    [Fact]
    public void SaveAndLoadFile_RoundTrips_Profile()
    {
        var dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, "test.json");

        try
        {
            var original = new MappingProfile { Name = "FileTest" };
            original.Bindings.Add(new PanelBinding
            {
                PanelType = "RadioPanel",
                InputName = "UpperFreqActStby",
                OnPress = true,
                ActionType = ActionType.SimEvent,
                EventName = SimEvents.Com1RadioSwap,
            });

            original.SaveToFile(path);
            var loaded = MappingProfile.LoadFromFile(path);

            Assert.Equal("FileTest", loaded.Name);
            Assert.Single(loaded.Bindings);
            Assert.Equal(SimEvents.Com1RadioSwap, loaded.Bindings[0].EventName);
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }
}
