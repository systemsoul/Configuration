using System.Text.Json;

namespace Configuration.Infrastructure.Persistence;

/// <summary>
/// Versioned initial data used by the idempotent database seeder.
/// JsonElement properties keep the complete polymorphic configuration readable
/// in the embedded seed file while the database stores its raw JSON text.
/// </summary>
public sealed class ConfigurationSeedSnapshot
{
    public int Version { get; set; } = 1;
    public List<FeatureDefinitionSeed> FeatureDefinitions { get; set; } = new();
    public List<PspSeed> Psps { get; set; } = new();
    public List<NavigationSeed> Navigations { get; set; } = new();
}

public sealed class FeatureDefinitionSeed
{
    public string Id { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ServiceCode { get; set; } = string.Empty;
    public string ModuleName { get; set; } = string.Empty;
    public JsonElement Configuration { get; set; }
}

public sealed class PspSeed
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Logo { get; set; } = string.Empty;
    public List<ServiceSeed> Services { get; set; } = new();
}

public sealed class ServiceSeed
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public List<ModuleSeed> Modules { get; set; } = new();
}

public sealed class ModuleSeed
{
    public string Name { get; set; } = string.Empty;
    public bool Enabled { get; set; }
    public List<FeatureAssignmentSeed> Features { get; set; } = new();
}

public sealed class FeatureAssignmentSeed
{
    public string DefinitionId { get; set; } = string.Empty;

    /// <summary>Null means that the assignment uses the shared definition JSON.</summary>
    public JsonElement? Configuration { get; set; }
}

public sealed class NavigationSeed
{
    public string ClientName { get; set; } = string.Empty;
    public JsonElement Navigation { get; set; }
}
