namespace Intek_BackofficeConfig.Infrastructure.Modules.Loyalty;

public static class CustomerFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Loyalty:Customer",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateId(),
                CreatePersianFirstName(),
                CreatePersianLastName(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "customerType", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "persianFirstName",  DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "persianLastName", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "mobileNumber", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "nationalCode", DefaultValue = null, Validators = new() { new RequiredValidator() }},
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
        Label = "شناسه مشتری",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "شناسه مشتری"
    };

    private static SearchBoxConfig CreatePersianFirstName() => new()
    {
        Key = "persianFirstName",
        Label = "نام",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس نام"
    };

    private static SearchBoxConfig CreatePersianLastName() => new()
    {
        Key = "persianLastName",
        Label = "نام خانوادگی",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس نام خانوادگی"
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
            Key = "customerTypeTitle",
            DisplayName = "نوع مشتری",
        },
        new ColumnConfig
        {
            Key = "customerType",
            Visibility = false,
        },
        new ColumnConfig
        {
            Key = "persianFirstName",
            DisplayName = "نام",
        },
        new ColumnConfig
        {
            Key = "persianLastName",
            DisplayName = "نام خانوادگی",
        },
        new ColumnConfig
        {
            Key = "mobileNumber",
            DisplayName = "شماره مبایل",
        },
        new ColumnConfig
        {
            Key = "nationalCode",
            DisplayName = "کد ملی",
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
            DisplayName = "توضیحات",
        },
    };
}
