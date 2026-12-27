using Intek_BackofficeConfig.Contracts.Models.Form;
using Newtonsoft.Json;

namespace Intek_BackofficeConfig.Contracts.Models;

/// <summary>
/// قرارداد API فیچر. خواص پیکربندی در FeatureConfiguration تعریف شده‌اند
/// تا مفهوم پیکربندی فیچر از قرارداد حمل‌ونقل جدا بماند.
/// </summary>
public sealed class Feature : FeatureConfiguration
{
    /// <summary>
    /// سازگاری موقت با کدهای قدیمی. همه فیچرهای داخلی به Extensions مهاجرت کرده‌اند.
    /// </summary>
    [JsonIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    public List<FeatureAffect>? Affects { get; init; } = new();

    /// <summary>افزونه‌هایی که این فیچر روی فیچرهای دیگر اعمال می‌کند</summary>
    [JsonIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    public List<FeatureExtension>? Extensions { get; init; } = new();
}
