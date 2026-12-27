namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.Reports.Issuance;

/// <summary>
/// گزارش سرجمع موجودی به تفکیک
/// </summary>
public static class BalanceSummaryByCategoryReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "BalanceSummaryByCategory",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateCategoryType(),
                CreateCardGroup(),
                CreateSegment(),
                CreateCardNo()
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
        Required =  true,
        Placeholder = "نوع گزارش را انتخاب کنید",
        LookupItems = new LookupItem { SourceKey = "CATEGORY_TYPES" },
    };

    private static SearchBoxConfig CreateCardGroup() => new()
    {
        Key = "cardGroupId",
        Label = "گروه کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = true,
        Operator = "eq",
       PickerKey = "cardGroup"
    };

    private static SearchBoxConfig CreateSegment() => new()
    {
        Key = "segmentId",
        Label = "سگمنت",
        ComponentType = "select",
        UseDirectiveValue = true,
        Operator = "eq",
        DependsOn = "cardGroupId",
        Placeholder = "سگمنت",
        LookupItems = new LookupItem { SourceKey = "SEGMENTS" }
    };

    private static SearchBoxConfig CreateCardNo() => new()
    {
        Key = "cardNo",
        Label = "شماره کارت",
        ComponentType = "cardNo",
        UseDirectiveValue = true,
        Operator = "contains",
        Placeholder = "شماره کارت"
    };


    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "groupId",
            DisplayName = "شناسه",
        },
        new ColumnConfig
        {
            Key = "groupTitle",
            DisplayName = "عنوان",
        },
        new ColumnConfig
        {
            Key = "totalBalance",
            DisplayName = "جمع موجودی کارت",
        },
    };

}
