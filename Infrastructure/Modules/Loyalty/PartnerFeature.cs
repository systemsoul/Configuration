namespace Intek_BackofficeConfig.Infrastructure.Modules.Loyalty;

public static class PartnerFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Loyalty:Partner",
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

    private static SearchBoxConfig CreateTitle() => new()
    {
        Key = "title",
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
            DisplayName = "شناسه",
        },
        new ColumnConfig
        {
            Key = "title",
            DisplayName = "نام فروشگاه",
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