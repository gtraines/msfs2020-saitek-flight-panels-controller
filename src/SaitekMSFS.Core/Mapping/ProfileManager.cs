namespace SaitekMSFS.Core.Mapping;

/// <summary>
/// Manages loading, saving, and switching between multiple <see cref="MappingProfile"/> instances.
/// </summary>
public class ProfileManager
{
    private MappingProfile _activeProfile = new();
    private readonly string _profilesDirectory;

    /// <summary>
    /// Initialise with a directory path where profiles are persisted.
    /// The directory is created if it does not exist.
    /// </summary>
    public ProfileManager(string profilesDirectory)
    {
        if (string.IsNullOrWhiteSpace(profilesDirectory))
            throw new ArgumentException("Profiles directory must not be empty.", nameof(profilesDirectory));

        _profilesDirectory = profilesDirectory;
        Directory.CreateDirectory(_profilesDirectory);
    }

    /// <summary>The currently active profile.</summary>
    public MappingProfile ActiveProfile => _activeProfile;

    /// <summary>Raised whenever the active profile is changed.</summary>
    public event EventHandler<MappingProfile>? ProfileChanged;

    /// <summary>
    /// Load all profiles from <see cref="_profilesDirectory"/> and return their names.
    /// </summary>
    public IReadOnlyList<string> ListProfiles()
    {
        return Directory.GetFiles(_profilesDirectory, "*.json")
                        .Select(Path.GetFileNameWithoutExtension)
                        .Where(n => n is not null)
                        .Cast<string>()
                        .OrderBy(n => n)
                        .ToList();
    }

    /// <summary>
    /// Load the profile with the given name and make it active.
    /// </summary>
    /// <param name="profileName">File name without extension.</param>
    /// <returns>The loaded profile.</returns>
    public MappingProfile LoadProfile(string profileName)
    {
        var path = GetProfilePath(profileName);
        var profile = MappingProfile.LoadFromFile(path);
        SetActiveProfile(profile);
        return profile;
    }

    /// <summary>
    /// Save the currently active profile under the given name.
    /// </summary>
    public void SaveProfile(string profileName)
    {
        var path = GetProfilePath(profileName);
        _activeProfile.SaveToFile(path);
    }

    /// <summary>
    /// Replace the active profile without persisting it.
    /// </summary>
    public void SetActiveProfile(MappingProfile profile)
    {
        _activeProfile = profile ?? throw new ArgumentNullException(nameof(profile));
        ProfileChanged?.Invoke(this, _activeProfile);
    }

    /// <summary>
    /// Delete a saved profile file.
    /// </summary>
    public void DeleteProfile(string profileName)
    {
        var path = GetProfilePath(profileName);
        if (File.Exists(path))
            File.Delete(path);
    }

    /// <summary>
    /// Create a default profile with common MSFS 2020 autopilot and radio bindings,
    /// set it as active, and optionally save it.
    /// </summary>
    public MappingProfile CreateDefaultProfile(string name = "Default")
    {
        var profile = DefaultProfileFactory.Create(name);
        SetActiveProfile(profile);
        return profile;
    }

    private string GetProfilePath(string profileName) =>
        Path.Combine(_profilesDirectory, $"{profileName}.json");
}
