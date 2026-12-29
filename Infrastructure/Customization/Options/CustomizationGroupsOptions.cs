namespace Intek_BackofficeConfig.Infrastructure.Customization.Options;


public sealed class CustomizationGroupsOptions
{
    public List<CustomizationGroupOptions> Groups { get; set; } = new();
}

public sealed class CustomizationGroupOptions
{
    public string Name { get; set; } = string.Empty;

    public List<string> UserIds { get; set; } = new();

    public Dictionary<string, FeatureCustomizationOptions> Features
    { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

public sealed class FeatureCustomizationOptions
{
    public List<string> RequiredSearchBoxKeys { get; set; } = new();

    public List<string> HiddenSearchBoxKeys { get; set; } = new();

    public List<string> HiddenColumnKeys { get; set; } = new();
}
