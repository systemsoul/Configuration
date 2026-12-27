namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.BasicInfo;

public static class MessageFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Message",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateId(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "line1", Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "line2", Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "line3", Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "line4", Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "line5", Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "isActive", DefaultValue = true, Validators = new() { new RequiredValidator() } },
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

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه",
        },
        new ColumnConfig
        {
            Key = "line1",
            DisplayName = "خط 1",
        },
        new ColumnConfig
        {
            Key = "line2",
            DisplayName = "خط 2",
        },
        new ColumnConfig
        {
            Key = "line3",
            DisplayName = "خط 3",
        },
        new ColumnConfig
        {
            Key = "line4",
            DisplayName = "خط 4",
        },
        new ColumnConfig
        {
            Key = "line5",
            DisplayName = "خط 5",
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        },
    };
}
