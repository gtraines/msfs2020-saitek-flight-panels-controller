using System.Text.Json;
using System.Text.Json.Serialization;

namespace SaitekMSFS.Core.Mapping;

/// <summary>
/// A named collection of <see cref="PanelBinding"/> objects that form a complete
/// input-to-simulator mapping for a given aircraft or scenario.
/// </summary>
public class MappingProfile
{
    /// <summary>Profile display name (e.g. "Cessna 172").</summary>
    public string Name { get; set; } = "Default";

    /// <summary>Optional description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Profile format version for forward/backward compatibility.</summary>
    public int Version { get; set; } = 1;

    /// <summary>All panel-to-sim bindings in this profile.</summary>
    public List<PanelBinding> Bindings { get; set; } = new();

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
        PropertyNameCaseInsensitive = true,
    };

    /// <summary>
    /// Serialize this profile to a JSON string.
    /// </summary>
    public string ToJson() => JsonSerializer.Serialize(this, _jsonOptions);

    /// <summary>
    /// Deserialize a profile from a JSON string.
    /// Returns null if the string is invalid.
    /// </summary>
    public static MappingProfile? FromJson(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;

        return JsonSerializer.Deserialize<MappingProfile>(json, _jsonOptions);
    }

    /// <summary>
    /// Save this profile to a file on disk.
    /// </summary>
    public void SaveToFile(string path) =>
        File.WriteAllText(path, ToJson());

    /// <summary>
    /// Load a profile from a file on disk.
    /// Throws <see cref="InvalidOperationException"/> if deserialization fails.
    /// </summary>
    public static MappingProfile LoadFromFile(string path)
    {
        var json = File.ReadAllText(path);
        return FromJson(json)
               ?? throw new InvalidOperationException($"Failed to deserialize profile from '{path}'.");
    }

    /// <summary>
    /// Return all bindings that match the given panel type and input name.
    /// </summary>
    public IEnumerable<PanelBinding> GetBindings(string panelType, string inputName, bool onPress)
    {
        if (string.IsNullOrWhiteSpace(panelType) || string.IsNullOrWhiteSpace(inputName))
            yield break;

        foreach (var b in Bindings)
        {
            if (string.Equals(b.PanelType, panelType, StringComparison.OrdinalIgnoreCase)
                && string.Equals(b.InputName, inputName, StringComparison.OrdinalIgnoreCase)
                && b.OnPress == onPress)
            {
                yield return b;
            }
        }
    }
}
