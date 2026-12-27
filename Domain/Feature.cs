using Intek_BackofficeConfig.Contracts.Models;

namespace Intek_BackofficeConfig.Domain;

/// <summary>
/// فیچر؛ کوچک‌ترین واحد قابل پیکربندی که به یک Module تعلق دارد.
/// تنظیمات اختصاصی فیچر در FeatureConfiguration نگهداری می‌شود.
/// </summary>
public sealed class Feature
{
    public int Id { get; set; }

    /// <summary>کلید یکتای فیچر، مثلاً CardIssueRequest</summary>
    public string Key { get; set; } = default!;

    public string Name { get; set; } = default!;

    public bool IsEnabled { get; set; }

    public global::Intek_BackofficeConfig.Domain.Module Module { get; set; } = default!;

    /// <summary>پیکربندی اختصاصی این فیچر (مفهوم Feature Configuration)</summary>
    public FeatureConfiguration Configuration { get; set; } = new();
}
