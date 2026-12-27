namespace Intek_BackofficeConfig.Infrastructure.Modules.BNPL.BasicInfo;

public class BNPLLoyaltyRuleFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "BNPL:LoyaltyRule",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateId(),
                CreateTitle(),
                CreateInterval()
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "title", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "startDate",  DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "endDate",  DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "minTotalAmount",  DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "minTransactionCount",  DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "rewardPoints",  DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "isActive", DefaultValue = true, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "interval", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                }
            }
        };
    }

    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateId() => new()
    {
        Key = "id",
        Label = "شناسه",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "شناسه"
    };

    private static SearchBoxConfig CreateTitle() => new()
    {
        Key = "title",
        Label = "نام",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس نام"
    };

    private static SearchBoxConfig CreateInterval() => new()
    {
        Key = "interval",
        Label = "دوره امتیازدهی",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "دوره امتیازدهی",
        LookupItems = new LookupItem { SourceKey = "INTERVALS" }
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
            Key = "title",
            DisplayName = "نام",
        },
        new ColumnConfig
        {
            Key = "startDate",
            DisplayName = "تاریخ شروع",
            Pipe = "datetime"
        },
        new ColumnConfig
        {
            Key = "endDate",
            DisplayName = "تاریخ پایان",
            Pipe = "datetime"
        },
        new ColumnConfig
        {
            Key = "interval",
            Visibility = false,
        },
        new ColumnConfig
        {
            Key = "intervalTitle",
            DisplayName = "دوره امتیازدهی",
        },
        new ColumnConfig
        {
            Key = "minTotalAmount",
            DisplayName = "حداقل مجموع مقدار تراکنش",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "minTransactionCount",
            DisplayName = "حداقل مجموع تعداد تراکنش",
        },
        new ColumnConfig
        {
            Key = "rewardPoints",
            DisplayName = "امتیاز دریافتی",
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        },
    };
}
