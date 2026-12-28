namespace Intek_BackofficeConfig.Contracts.Models.Customization;


public sealed class CustomizationGroup
{
    public required string Name { get; init; }

    public required IReadOnlyCollection<string> UserIds { get; init; }

    public IReadOnlyDictionary<string, FeatureCustomization> Features { get; init; }
        = new Dictionary<string, FeatureCustomization>(
            StringComparer.OrdinalIgnoreCase);
}

public sealed class FeatureCustomization
{
    public IReadOnlyCollection<string> RequiredSearchBoxKeys { get; init; }
        = Array.Empty<string>();

    public IReadOnlyCollection<string> HiddenSearchBoxKeys { get; init; }
        = Array.Empty<string>();

    public IReadOnlyCollection<string> HiddenColumnKeys { get; init; }
        = Array.Empty<string>();
}
