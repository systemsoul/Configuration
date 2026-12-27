namespace Intek_BackofficeConfig.Infrastructure.Modules.BNPL.Reports;

public static class CustomerPurchaseReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "CustomerPurchaseReportFeature",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateCustomerId(),
                CreateNationalCode(),
            },
            ColumnConfigs = Columns()
        };
    }

    // ----- Search Box Builders -----

    private static SearchBoxConfig CreateCustomerId() => new()
    {
        Key = "customerId",
        Label = "شناسه مشتری",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        FilterType = "number",
    };

    private static SearchBoxConfig CreateNationalCode() => new()
    {
        Key = "nationalCode",
        Label = "کد ملی",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "eq",
        FilterType = "string",
    };

    // ----- Columns -----

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "customerId",
            DisplayName = "شناسه مشتری",
        },
        new ColumnConfig
        {
            Key = "nationalCode",
            DisplayName = "کد ملی",
        },
        new ColumnConfig
        {
            Key = "firstName",
            DisplayName = "نام",
        },
        new ColumnConfig
        {
            Key = "lastName",
            DisplayName = "نام خانوادگی",
        },
        new ColumnConfig
        {
            Key = "purchaseDate",
            DisplayName = "تاریخ خرید (تراکنش)",
            Pipe = "date"
        },
        new ColumnConfig
        {
            Key = "amount",
            DisplayName = "مبلغ (ریال)",
            Pipe = "price"
        },
    };
}