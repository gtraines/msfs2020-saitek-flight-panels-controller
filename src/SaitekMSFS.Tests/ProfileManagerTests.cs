using SaitekMSFS.Core.Mapping;
using Xunit;

namespace SaitekMSFS.Tests;

public class ProfileManagerTests
{
    private static string TempDir() =>
        Path.Combine(Path.GetTempPath(), "SaitekTests_" + Guid.NewGuid().ToString("N"));

    [Fact]
    public void Constructor_CreatesProfilesDirectory()
    {
        var dir = TempDir();
        try
        {
            var _ = new ProfileManager(dir);
            Assert.True(Directory.Exists(dir));
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }

    [Fact]
    public void Constructor_ThrowsForEmptyDirectory()
    {
        Assert.Throws<ArgumentException>(() => new ProfileManager(""));
        Assert.Throws<ArgumentException>(() => new ProfileManager("   "));
    }

    [Fact]
    public void ActiveProfile_DefaultIsEmpty()
    {
        var dir = TempDir();
        try
        {
            var manager = new ProfileManager(dir);
            Assert.Empty(manager.ActiveProfile.Bindings);
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }

    [Fact]
    public void SaveAndLoadProfile_RoundTrips()
    {
        var dir = TempDir();
        try
        {
            var manager = new ProfileManager(dir);
            var profile = DefaultProfileFactory.Create("MyProfile");
            manager.SetActiveProfile(profile);
            manager.SaveProfile("MyProfile");

            // New manager instance reads from disk
            var manager2 = new ProfileManager(dir);
            var loaded = manager2.LoadProfile("MyProfile");

            Assert.Equal("MyProfile", loaded.Name);
            Assert.NotEmpty(loaded.Bindings);
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }

    [Fact]
    public void ListProfiles_ReturnsAlphabetically()
    {
        var dir = TempDir();
        try
        {
            var manager = new ProfileManager(dir);
            manager.SetActiveProfile(new MappingProfile { Name = "Zulu" });
            manager.SaveProfile("Zulu");
            manager.SetActiveProfile(new MappingProfile { Name = "Alpha" });
            manager.SaveProfile("Alpha");

            var list = manager.ListProfiles();
            Assert.Equal(2, list.Count);
            Assert.Equal("Alpha", list[0]);
            Assert.Equal("Zulu", list[1]);
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }

    [Fact]
    public void DeleteProfile_RemovesFile()
    {
        var dir = TempDir();
        try
        {
            var manager = new ProfileManager(dir);
            manager.SetActiveProfile(new MappingProfile { Name = "ToDelete" });
            manager.SaveProfile("ToDelete");

            Assert.Contains("ToDelete", manager.ListProfiles());

            manager.DeleteProfile("ToDelete");

            Assert.DoesNotContain("ToDelete", manager.ListProfiles());
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }

    [Fact]
    public void ProfileChanged_RaisedOnSetActiveProfile()
    {
        var dir = TempDir();
        try
        {
            var manager = new ProfileManager(dir);
            MappingProfile? raised = null;
            manager.ProfileChanged += (_, p) => raised = p;

            var profile = new MappingProfile { Name = "Changed" };
            manager.SetActiveProfile(profile);

            Assert.NotNull(raised);
            Assert.Equal("Changed", raised!.Name);
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }

    [Fact]
    public void SetActiveProfile_ThrowsForNull()
    {
        var dir = TempDir();
        try
        {
            var manager = new ProfileManager(dir);
            Assert.Throws<ArgumentNullException>(() => manager.SetActiveProfile(null!));
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }

    [Fact]
    public void CreateDefaultProfile_SetsActiveProfile()
    {
        var dir = TempDir();
        try
        {
            var manager = new ProfileManager(dir);
            manager.CreateDefaultProfile("TestDefault");

            Assert.Equal("TestDefault", manager.ActiveProfile.Name);
            Assert.NotEmpty(manager.ActiveProfile.Bindings);
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }
}
