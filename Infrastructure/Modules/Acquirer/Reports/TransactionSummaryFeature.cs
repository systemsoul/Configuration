namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Reports;

public static class TransactionSummaryFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:TransactionSummary",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateDate(),
            },
            ColumnConfigs = Columns(),
        };
    }

    private static SearchBoxConfig CreateDate() => new()
    {
        Key = "date",
        ControlName = "fromCreateOnDate",
        Label = "تاریخ",
        ComponentType = "date",
        FilterType = "date",
        Operator = "eq",
        Required = true,
        UseDirectiveValue = true,
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "details.posConditionTitle",
            DisplayName = "نوع پایانه",
        },
        new ColumnConfig
        {
            Key = "details.prCodeTitle",
            DisplayName = "نوع تراکنش",
        },
        new ColumnConfig
        {
            Key = "details.amount",
            DisplayName = "مبلغ",
            Type = "number",
        },
        new ColumnConfig
        {
            Key = "details.count",
            DisplayName = "تعداد",
            Type = "number",
        },
        new ColumnConfig
        {
            Key = "summary.amount",
            DisplayName = "مبلغ کل",
            Type = "number",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "summary.count",
            DisplayName = "تعداد کل تراکنش‌ها",
            Type = "number",
            ExcludeFromTable = true,
        },
    };
}
