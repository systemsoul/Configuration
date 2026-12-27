namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.BasicInfo;

public static class TerminalGroupFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:TerminalGroup",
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
                    new FormField { Key = "persianTitle", Validators = new() { new RequiredValidator() }  },
                    new FormField { Key = "description", Validators = null },
                    new FormField { Key = "isActive", DefaultValue = true, Validators = null },
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "Update"},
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
        Label = "عنوان",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس عنوان"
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
