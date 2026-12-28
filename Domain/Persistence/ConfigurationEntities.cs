namespace Configuration.Domain.Persistence;

/// <summary>
/// A client/PSP whose configuration is stored in the configuration database.
/// </summary>
public sealed class PspEntity
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Logo { get; set; } = string.Empty;
    public ICollection<PspServiceEntity> PspServices { get; set; } = new List<PspServiceEntity>();
}

/// <summary>
/// Service metadata shared by one or more PSPs.
/// </summary>
public sealed class ServiceEntity
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public ICollection<PspServiceEntity> PspServices { get; set; } = new List<PspServiceEntity>();
}

/// <summary>
/// Associates a PSP with a service and preserves the catalog ordering.
/// </summary>
public sealed class PspServiceEntity
{
    public int Id { get; set; }
    public int PspId { get; set; }
    public PspEntity Psp { get; set; } = null!;
    public int ServiceId { get; set; }
    public ServiceEntity Service { get; set; } = null!;
    public int SortOrder { get; set; }
    public ICollection<ConfigurationModuleEntity> Modules { get; set; } = new List<ConfigurationModuleEntity>();
}

/// <summary>
/// A module in a PSP service composition.
/// </summary>
public sealed class ConfigurationModuleEntity
{
    public int Id { get; set; }
    public int PspServiceId { get; set; }
    public PspServiceEntity PspService { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public bool Enabled { get; set; }
    public int SortOrder { get; set; }
    public ICollection<PspFeatureEntity> Features { get; set; } = new List<PspFeatureEntity>();
}

/// <summary>
/// A feature definition, including definitions not assigned to a PSP.
/// ConfigurationJson contains the complete feature state, including the
/// polymorphic form, search-box, column, action, and extension data.
/// </summary>
public sealed class FeatureDefinitionEntity
{
    public string Id { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ServiceCode { get; set; } = string.Empty;
    public string ModuleName { get; set; } = string.Empty;
    public string ConfigurationJson { get; set; } = string.Empty;
    public ICollection<PspFeatureEntity> Assignments { get; set; } = new List<PspFeatureEntity>();
}

/// <summary>
/// A feature reference in a PSP module. A null JSON state inherits the shared
/// definition; a non-null state stores a PSP-specific customization.
/// </summary>
public sealed class PspFeatureEntity
{
    public int Id { get; set; }
    public int ModuleId { get; set; }
    public ConfigurationModuleEntity Module { get; set; } = null!;
    public string DefinitionId { get; set; } = string.Empty;
    public FeatureDefinitionEntity Definition { get; set; } = null!;
    public int SortOrder { get; set; }
    public string? ConfigurationJson { get; set; }
}

/// <summary>
/// The complete navigation tree for a client. NavigationJson is deliberately
/// stored as JSON because navigation elements are recursive.
/// </summary>
public sealed class NavigationEntity
{
    public int Id { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string NavigationJson { get; set; } = string.Empty;
}
