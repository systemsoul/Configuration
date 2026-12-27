namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.GroupCardOperation;

public static class ShowErrorContextMenuFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "ShowErrorContextMenu",
            Enabled = true,
            ColumnConfigs = Columns()
        };
    }


    // ----- Field Builders -----

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه",
        },
        new ColumnConfig
        {
            Key = "lineContent",
            DisplayName = "سطر",
        },
        new ColumnConfig
        {
            Key = "error",
            DisplayName = "خطا",
        },
    };

}
