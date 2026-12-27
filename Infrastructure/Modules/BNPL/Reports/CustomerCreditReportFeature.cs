namespace Intek_BackofficeConfig.Infrastructure.Modules.BNPL.Reports;

public static class CustomerCreditReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "CustomerCreditReportFeature",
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
      //  FilterType = "",
    };

    // ----- Columns -----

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
            Key = "allocatedCreditAmount",
            DisplayName = "مبلغ اعتبار تخصیص‌یافته (ریال)",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "remainingCreditAmount",
            DisplayName = "مبلغ اعتبار فعلی (ریال)",
            Pipe = "price"
        },
    };
}