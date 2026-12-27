namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.GroupCardOperation;

public static class RequestDetailContextMenuFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "RequestDetailContextMenu",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateId()
            },
            ColumnConfigs = Columns()
        };
    }


    // ----- Field Builders -----
    private static SearchBoxConfig CreateId() => new()
    {
        Key = "id",
        Label = "شناسه درخواست",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "شناسه درخواست"
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه",
        },
        new ColumnConfig
        {
            Key = "card.cardNo",
            DisplayName = "شماره کارت",
        },
    };

}
