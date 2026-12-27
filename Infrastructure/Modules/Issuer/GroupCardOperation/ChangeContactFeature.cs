namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.GroupCardOperation;

public static class ChangeContactFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "ChangeContact",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateId(),
                CreateIndicatorId(),
            },
            ColumnConfigs = Columns(),
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "ShowError"}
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

    private static SearchBoxConfig CreateIndicatorId() => new()
    {
        Key = "indicatorNumber",
        Label = "شماره اندیکاتور",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "شماره اندیکاتور"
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
            Key = "indicatorNumber",
            DisplayName = "شماره اندیکاتور",
        },
        // new ColumnConfig
        // {
        //     Key = "shahkarInquiry",
        //     DisplayName = "استعلام شاهکار",
        //     Pipe = "yes-no"
        // },
        new ColumnConfig
        {
            Key = "statusTitle",
            DisplayName = "وضعیت",
        },
        new ColumnConfig
        {
            Key = "createdOn",
            DisplayName = "تاریخ ایجاد",
            Pipe = "datetime"
        },
        new ColumnConfig
        {
            Key = "gid",
            Visibility = false,
        },
        new ColumnConfig
        {
            Key = "status",
            Visibility = false,
        },
    };
}