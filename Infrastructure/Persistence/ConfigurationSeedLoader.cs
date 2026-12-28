using System.Text.Json;

namespace Configuration.Infrastructure.Persistence;

/// <summary>
/// Loads the versioned initial data embedded in the Infrastructure assembly.
/// </summary>
public static class ConfigurationSeedLoader
{
    private const string ResourceName =
        "Configuration.Infrastructure.Persistence.Seed.configuration-seed.json";

    private static readonly Lazy<ConfigurationSeedSnapshot> Snapshot = new(LoadSnapshot);

    public static ConfigurationSeedSnapshot Current => Snapshot.Value;

    private static ConfigurationSeedSnapshot LoadSnapshot()
    {
        var assembly = typeof(ConfigurationSeedLoader).Assembly;
        using var stream = assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException(
                $"The embedded configuration seed resource '{ResourceName}' was not found.");

        var snapshot = JsonSerializer.Deserialize<ConfigurationSeedSnapshot>(stream, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        }) ?? throw new InvalidOperationException("The configuration seed is empty.");

        if (snapshot.Version != 1)
        {
            throw new InvalidOperationException(
                $"Unsupported configuration seed version '{snapshot.Version}'.");
        }

        return snapshot;
    }
}
