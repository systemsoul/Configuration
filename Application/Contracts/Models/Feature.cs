using Intek_BackofficeConfig.Contracts.Models.Form;
using Intek_BackofficeConfig.Contracts.Models.Searchbox;
using Intek_BackofficeConfig.Contracts.Models.Table;
using Newtonsoft.Json;

namespace Intek_BackofficeConfig.Contracts.Models;

public sealed class Feature
{
    public string FeatureName { get; init; }

    public bool Enabled { get; init; }

    public List<SearchBoxConfig>? SearchBoxConfigs { get; init; } = new List<SearchBoxConfig>();

    public FormConfig? FormConfig { get; init; }

    public IList<ColumnConfig>? ColumnConfigs { get; set; } = new List<ColumnConfig>();


    // برای اکشن‌ها (ContextMenu)
    public List<ContextMenuAction>? ContextMenuActions { get; init; } = new();

    // روابط بین فیچرها (وابستگی‌ها یا تأثیرات)

    [JsonIgnore]
    public List<FeatureAffect>? Affects { get; init; } = new();
    
   // public ExportValidationConfig? ExportValidation { get; set; }
}
