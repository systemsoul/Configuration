namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.BasicInfo;

public static class BankFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Bank",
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
                    new FormField { Key = "latinTitle", Validators = null },
                    new FormField { Key = "isActive", DefaultValue = true, Validators = new() { new RequiredValidator() } },
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "Update"},
                new(){ActionName = "AssignMessageToBank"},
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
    };

    private static SearchBoxConfig CreateName() => new()
    {
        Key = "persianTitle",
        Label = "نام بانک",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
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
            DisplayName = "عنوان - لاتین",
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        },
    };
}
