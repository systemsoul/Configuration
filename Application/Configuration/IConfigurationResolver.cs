using ApiConfig = Intek_BackofficeConfig.Contracts.Models.Config;
using ApiFeature = Intek_BackofficeConfig.Contracts.Models.Feature;
using ApiModule = Intek_BackofficeConfig.Contracts.Models.Module;

namespace Intek_BackofficeConfig.Application.Configuration;

/// <summary>
/// مفهوم ۳: Configuration Resolver.
/// پیکربندی‌های مرتبط را پیدا و ترکیب می‌کند و گراف دامنه PSP را می‌سازد.
/// </summary>
public interface IConfigurationResolver
{
    /// <summary>اعمال extensionها و ساخت گراف دامنه برای یک Config</summary>
    ResolvedConfiguration Resolve(ApiConfig config);

    /// <summary>اعمال extensionها در تمام ماژول‌های یک Config</summary>
    void ApplyExtensions(IEnumerable<ApiModule> modules);

    /// <summary>اعمال extensionها در یک مجموعه فیچر</summary>
    void ApplyExtensions(IEnumerable<ApiFeature> features);
}
