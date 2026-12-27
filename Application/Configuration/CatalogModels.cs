using ApiFeature = Intek_BackofficeConfig.Contracts.Models.Feature;

namespace Intek_BackofficeConfig.Application.Configuration;

/// <summary>
/// تعریف یک فیچر و factory سازنده پیکربندی آن.
/// این تعریف مستقل از PSP است؛ ترکیب فیچرها در PspConfigurationCatalog انجام می‌شود.
/// </summary>
public sealed record FeatureDefinition(
    string Id,
    string Key,
    string Name,
    string ServiceCode,
    string ModuleName,
    Func<ApiFeature> Factory);

/// <summary>
/// ارجاع یک فیچر به ترکیب یک PSP، همراه با customization مختص همان PSP.
/// </summary>
public sealed record FeatureReference(
    string FeatureId,
    Action<ApiFeature>? Customize = null);

public sealed record ModuleDefinition(
    string ServiceCode,
    string Name,
    bool IsEnabled,
    IReadOnlyList<FeatureReference> Features);

public sealed record ServiceDefinition(
    string Code,
    IReadOnlyList<ModuleDefinition> Modules);

public sealed record PspDefinition(
    string Code,
    IReadOnlyList<ServiceDefinition> Services);
