namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.GroupCardOperation;

public static class ParentChildCardCapabilitiesFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "ParentChildCardCapabilities",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateCardNo()
            },
            ColumnConfigs = Columns(),
            ContextMenuActions = new List<ContextMenuAction>(){
                new(){ActionName = "Update"},
                new(){ActionName = "ShowError"},
                new(){ActionName = "Delete"},
            }
        };
    }


    // ----- Field Builders -----

    private static SearchBoxConfig CreateCardNo() => new()
    {
        Key = "parentCardNo",
        Label = "شماره کارت",
        ComponentType = "cardNo",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "شماره کارت"
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "parentCardNo",
            DisplayName = "شماره کارت مادر",
        },
        new ColumnConfig
        {
            Key = "childCount",
            DisplayName = "تعداد فرزند",
        },
    };
}
