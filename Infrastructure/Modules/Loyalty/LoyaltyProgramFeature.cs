namespace Intek_BackofficeConfig.Infrastructure.Modules.Loyalty;

public static class LoyaltyProgramFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Loyalty:LoyaltyProgram",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateId(),
                CreatePartnerTitle(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "title", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "partnerId",  DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "isActive", DefaultValue = true, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "description", DefaultValue = null, Validators = null },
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

    private static SearchBoxConfig CreatePartnerTitle() => new()
    {
        Key = "partner.title",
        Label = "نام فروشگاه",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس نام فروشگاه"
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه باشگاه مشتریان",
        },
        new ColumnConfig
        {
            Key = "title",
            DisplayName = "نام باشگاه مشتریان",
        },
        new ColumnConfig
        {
            Key = "partner.title",
            DisplayName = "نام فروشگاه",
        },
        new ColumnConfig
        {
            Key = "partner.id",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        },
        new ColumnConfig
        {
            Key = "description",
            ExcludeFromTable = true,
        },
    };
}
