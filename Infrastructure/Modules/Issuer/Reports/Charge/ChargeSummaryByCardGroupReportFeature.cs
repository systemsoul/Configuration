namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.Reports.Charge;

public static class ChargeSummaryByCardGroupReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "ChargeSummaryByCardGroup",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateFromDate(),
                CreateToDate(),
                CreateCardGroup()
            },
            ColumnConfigs = Columns()
        };
    }

    // ----- Field Builders -----

    private static SearchBoxConfig CreateFromDate() => new()
    {
        Key = "fromDate",
        Label = "از تاریخ",
        ComponentType = "date",
        UseDirectiveValue = true,
        Placeholder = "از تاریخ",
        RequireOneOfGroup = "DateRangeFilter",
        IsDateRange = true
    };

    private static SearchBoxConfig CreateToDate() => new()
    {
        Key = "toDate",
        Label = "تا تاریخ",
        ComponentType = "date",
        UseDirectiveValue = true,
        Placeholder = "تا تاریخ",
        RequireOneOfGroup = "DateRangeFilter",
        IsDateRange = true,
        DateRangeStartControlName = "fromDate",
    };

    private static SearchBoxConfig CreateCardGroup() => new()
    {
        Key = "cardGroupId",
        Label = "گروه کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = false,
        Operator = "eq",
        PickerKey =  "cardGroup",
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "sumAmount",
            DisplayName = "جمع مبلغ شارژ",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "sumBalanceAmount",
            DisplayName = "جمع موجودی",
        },
        new ColumnConfig
        {
            Key = "countCharge",
            DisplayName = "تعداد شارژ",
        },
        new ColumnConfig
        {
            Key = "cardGroupTitle",
            DisplayName = "گروه کارت",
        },
        new ColumnConfig
        {
            Key = "detailCode",
            DisplayName = "کد تفضیل",
            Type = "number"
        },
    };
}