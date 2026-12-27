namespace Intek_BackofficeConfig.Infrastructure.Modules.Loyalty;

public static class CampaignFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Loyalty:Campaign",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateId(),
                CreateTitle(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "title", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "startDate",  DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "endDate", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "minPoints", DefaultValue = null,Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "minPoints", DefaultValue = null,Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "maxPoints", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "discountPercentage", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "isActive", DefaultValue = true, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "description", DefaultValue = null, Validators = null },
                    new FormField { Key = "loyaltyProgramId", DefaultValue = null, Validators = new() { new RequiredValidator() }},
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
            DisplayName = "عنوان",
        },
        new ColumnConfig
        {
            Key = "startDate",
            DisplayName = "تاریخ شروع",
            Pipe = "date"
        },
        new ColumnConfig
        {
            Key = "endDate",
            DisplayName = "تاریخ پایان",
            Pipe = "date"
        },
        new ColumnConfig
        {
            Key = "minPoints",
            DisplayName = "حداقل امتیاز",
        },
        new ColumnConfig
        {
            Key = "maxPoints",
            DisplayName = "حداکثر امتیاز",
        },
        new ColumnConfig
        {
            Key = "discountPercentage",
            DisplayName = "درصد تخفیف",
        },
        new ColumnConfig
        {
            Key = "cashbackPercentage",
            DisplayName = "درصد بازگشت وجه",
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        },
        new ColumnConfig
        {
            Key = "loyaltyProgram.id",
            Visibility = false,
        },
        new ColumnConfig
        {
            Key = "loyaltyProgram.title",
            DisplayName = "باشگاه مشتریان",
        },
        new ColumnConfig
        {
            Key = "description",
            ExcludeFromTable = true,
        }
    };
}
