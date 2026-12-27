namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.GroupCardOperation;

public static class TerminalAssignToMarketFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "TerminalAssignToMarket",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateId(),
                CreateIIN()
            },
            ColumnConfigs = Columns(),
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new() { ActionName = "Delete" },
            }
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

    private static SearchBoxConfig CreateIIN() => new()
    {
        Key = "iin",
        Label = "IIN",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "IIN"
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه درخواست",
        },
        new ColumnConfig
        {
            Key = "title",
            DisplayName = "مارکت",
        },
        new ColumnConfig
        {
            Key = "iin",
            DisplayName = "IIN",
        },
        new ColumnConfig
        {
            Key = "marketId",
            Visibility = false,
        },
    };
}