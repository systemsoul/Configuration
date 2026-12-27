namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.Reports.Issuance;

/// <summary>
/// گزارش سرجمع صدور به تفکیک
/// </summary>
public static class CardIssuanceSummaryByCategoryReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "CardIssuanceSummaryByCategory",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateCategoryType(),
            },
            ColumnConfigs = Columns()
        };
    }

    // ----- Field Builders -----

    private static SearchBoxConfig CreateCategoryType() => new()
    {
        Key = "type",
        Label = "نوع گزارش بر اساس",
        ComponentType = "select",
        UseDirectiveValue = true,
        Operator = "eq",
        Placeholder = "نوع گزارش را انتخاب کنید",
        LookupItems = new LookupItem { SourceKey = "CATEGORY_TYPES" },
        Required = true,
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "groupTitle",
            DisplayName = "عنوان",
        },
        new ColumnConfig
        {
            Key = "groupId",
            DisplayName = "شناسه",
        },
        new ColumnConfig
        {
            Key = "totalIssue",
            DisplayName = "جمع تعداد صدور",
        },
    };
}
