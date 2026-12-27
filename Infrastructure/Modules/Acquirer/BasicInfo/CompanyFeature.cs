namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.BasicInfo;

public static class CompanyFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Company",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateId(),
                CreateName(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "persianTitle", Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "latinTitle", Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "shortTitle", Validators = new() { new RequiredValidator(), new MaxLengthValidator { Value = 2 } } },
                    new FormField { Key = "identifier", Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "isActive", DefaultValue = true, Validators = null },
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "Update"},
                new(){ActionName = "AssignSubCompany"},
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
        Placeholder = "جستجو براساس شناسه"
    };

    private static SearchBoxConfig CreateName() => new()
    {
        Key = "persianTitle",
        Label = "نام شرکت",
        ComponentType = "text",
        FilterType = "string",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "جستجو براساس نام شرکت"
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
            Key = "persianTitle",
            DisplayName = "عنوان",
        },
        new ColumnConfig
        {
            Key = "latinTitle",
            DisplayName = "عنوان لاتین",
        },
        new ColumnConfig
        {
            Key = "shortTitle",
            DisplayName = "عنوان اختصاری",
        },
        new ColumnConfig
        {
            Key = "identifier",
            DisplayName = "مشخصه",
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        },
    };
}
