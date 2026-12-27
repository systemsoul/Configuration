namespace Intek_BackofficeConfig.Infrastructure.Modules.Loyalty;

public static class LoyaltyRewardFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Loyalty:LoyaltyReward",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreatePersianFirstName(),
                CreatePersianLastName(),
            },
            ColumnConfigs = Columns(),
        };
    }

    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreatePersianFirstName() => new()
    {
        Key = "customer.persianFirstName",
        Label = "نام مشتری",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس نام مشتری"
    };

    private static SearchBoxConfig CreatePersianLastName() => new()
    {
        Key = "customer.persianLastName",
        Label = "نام مشتری",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس نام مشتری"
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "customer.persianFirstName",
            DisplayName = "نام مشتری",
        },
        new ColumnConfig
        {
            Key = "customer.persianLastName",
            DisplayName = "نام خانوادگی مشتری",
        },
        new ColumnConfig
        {
            Key = "loyaltyRule.title",
            DisplayName = "قوانین امتیازدهی",
        },
        new ColumnConfig
        {
            Key = "addRewardPoints",
            DisplayName = "امتیاز",
        },
    };
}