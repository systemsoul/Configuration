using Intek_BackofficeConfig.Contracts.Models.Searchbox;
using Intek_BackofficeConfig.Contracts.Models.Table;
using Intek_BackofficeConfig.Contracts.Models.Form;

namespace Intek_BackofficeConfig.Contracts.Models;

/// <summary>
/// مفهوم ۱: Feature Configuration.
/// این کلاس فقط تنظیمات اختصاصی یک فیچر را نگه می‌دارد؛ سلسله‌مراتب
/// PSP/Service/Module و روابط افزونه‌ای در کلاس‌های جدا قرار دارند.
/// </summary>
public class FeatureConfiguration
{
    /// <summary>کلید نمایشی فیچر در قرارداد API فعلی</summary>
    public string FeatureName { get; init; } = default!;

    public bool Enabled { get; init; }

    public List<SearchBoxConfig>? SearchBoxConfigs { get; set; } = new();

    public FormConfig? FormConfig { get; set; }

    public IList<ColumnConfig>? ColumnConfigs { get; set; } = new List<ColumnConfig>();

    public List<ContextMenuAction>? ContextMenuActions { get; set; } = new();
}
